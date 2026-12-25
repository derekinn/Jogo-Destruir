using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Um tiro que valeu: no corpo do chefe, na cabeça dele, no que ele arremessou, ou no que explode e cai
public enum GoodShot { Body, Head, MidAir, Trap }

// A pistola do chefe, uma Desert Eagle prateada. Q puxa e guarda; com ela na mão, cada clique é um tiro, R recarrega
// e o botão direito mira pela alça. As balas são contadas: quando acabam, o jogador volta para a ferramenta.
public class PlayerGun : MonoBehaviour
{
    const Tool Strength = Tool.Extinguisher;   // quebra vidro, mas não a grade nem a porta de aço

    [SerializeField] Transform cam;
    [SerializeField] PlayerAttack attack;
    [SerializeField] CameraShake shake;
    [SerializeField] PlayerController controller;
    [SerializeField] BossHealth boss;
    [SerializeField] int damage = 5;
    [SerializeField] int headDamage = 10;
    [SerializeField] float range = 40f;
    [SerializeField] float shotPause = 0.5f;    // de um tiro ao outro, em segundos
    [SerializeField] int magazine = 7;          // balas no pente
    [SerializeField] float reloadSeconds = 1.6f;
    [SerializeField] float kickBack = 3.5f;     // graus que a mira sobe no tiro, e logo volta
    [SerializeField] AudioClip shotSound, emptySound, reloadSound, drawSound;

    public bool Owned { get; private set; }
    public bool IsOut => attack.GunOut;
    public int Loaded { get; private set; }     // no pente
    public int Spare { get; private set; }      // no bolso
    public bool Reloading { get; private set; }
    public bool Aiming { get; private set; }    // olhando pela alça
    public Trap Ahead { get; private set; }     // o que está na mira e reage a um tiro
    public float ReloadProgress => Reloading ? Mathf.Clamp(1f - (reloadEnds - Time.time) / reloadSeconds, 0f, 1f) : 0f;

    public event Action Taken, Fired, RanOut;
    public event Action<int> FoundBullets;
    public event Action<RaycastHit> Hit;        // parede, porta ou objeto
    public event Action<GoodShot> Scored;

    InputAction swap, reload, aim;
    float nextShot, reloadEnds;

    void Awake()
    {
        swap = new InputAction("Trocar", InputActionType.Button, "<Keyboard>/q");
        reload = new InputAction("Recarregar", InputActionType.Button, "<Keyboard>/r");
        aim = new InputAction("Mirar", InputActionType.Button, "<Mouse>/rightButton");
    }

    void OnEnable()
    {
        swap.Enable();
        reload.Enable();
        aim.Enable();
        attack.TriggerPulled += Fire;
    }

    void OnDisable()
    {
        swap.Disable();
        reload.Disable();
        aim.Disable();
        attack.TriggerPulled -= Fire;
    }

    void OnDestroy()
    {
        swap.Dispose();
        reload.Dispose();
        aim.Dispose();
    }

    // Tirou da parede: vem carregado. No meio dos golpes, a ferramenta continua na mão.
    public void Take()
    {
        Owned = true;
        Loaded = magazine;
        if (!attack.ButtonHeld) Draw(true);
        Taken?.Invoke();
    }

    public void AddBullets(int amount)
    {
        Spare += amount;
        FoundBullets?.Invoke(amount);
    }

    void Update()
    {
        Handle();
        bool steady = Owned && IsOut && !attack.Frozen && !attack.HandsFull && !attack.Charging && Cursor.lockState == CursorLockMode.Locked;
        Aiming = steady && !Reloading && aim.IsPressed();
        controller.Aiming = shake.Aiming = Aiming;

        Ahead = steady && Physics.Raycast(cam.position, cam.forward, out RaycastHit seen, range, GameLayers.HittableMask, QueryTriggerInteraction.Ignore)
            ? seen.collider.GetComponentInParent<Trap>() : null;
    }

    void Handle()
    {
        // Desmaiado, na investida ou carregando um objeto, não mexe na arma
        if (attack.Frozen || attack.HandsFull || attack.Charging)
        {
            Reloading = false;
            return;
        }
        if (!Owned || Cursor.lockState != CursorLockMode.Locked) return;

        if (swap.WasPressedThisFrame()) Draw(!IsOut);
        if (!IsOut) return;

        if (Reloading)
        {
            if (Time.time < reloadEnds) return;
            Reloading = false;
            int amount = Mathf.Min(magazine - Loaded, Spare);
            Loaded += amount;
            Spare -= amount;
        }
        else if (Time.time >= nextShot && (Loaded == 0 || reload.WasPressedThisFrame())) Reload();
    }

    void Draw(bool value)
    {
        attack.GunOut = value;
        attack.Wait(0.3f);
        Reloading = false;
        Play(drawSound);
    }

    void Reload()
    {
        if (Loaded == magazine || Spare == 0) return;
        Reloading = true;
        reloadEnds = Time.time + reloadSeconds;
        Play(reloadSound);
    }

    void Fire()
    {
        if (Reloading || Time.time < nextShot) return;
        if (Loaded == 0)
        {
            if (Spare > 0) return;   // já vai recarregar
            Play(emptySound);
            Draw(false);
            RanOut?.Invoke();
            return;
        }

        Loaded--;
        nextShot = Time.time + shotPause;
        shake.Shake(0.07f);
        Play(shotSound);
        Fired?.Invoke();
        controller.Kick(kickBack);   // só mexe na mira no próximo quadro
        Shoot(cam.position, cam.forward);
    }

    // O que a bala acha primeiro: o que o chefe arremessou, a cabeça dele, ou qualquer outra coisa
    void Shoot(Vector3 from, Vector3 way)
    {
        bool blocked = Physics.Raycast(from, way, out RaycastHit hit, range, GameLayers.HittableMask, QueryTriggerInteraction.Ignore);
        float far = blocked ? hit.distance : range;
        bool onBoss = blocked && hit.collider.GetComponentInParent<BossHealth>() != null;

        ThrownItem thrown = ThrownItem.InTheWay(from, way, far);
        if (thrown != null)
        {
            thrown.Smash(way);
            Scored?.Invoke(GoodShot.MidAir);
        }
        else if (boss.HeadInTheWay(from, way, onBoss ? far + 1f : far, out Vector3 head))   // a cabeça fica dentro da cápsula do corpo
        {
            if (attack.Strike(boss.Body, head, Strength, headDamage, way, Blow.Head)) Scored?.Invoke(GoodShot.Head);
        }
        else if (blocked)
        {
            Trap trap = hit.collider.GetComponentInParent<Trap>();
            Hit?.Invoke(hit);
            bool worked = attack.Strike(hit, Strength, damage, way);
            if (worked && onBoss) Scored?.Invoke(GoodShot.Body);
            else if (worked && trap != null) Scored?.Invoke(GoodShot.Trap);
        }
    }

    void Play(AudioClip sound)
    {
        if (sound != null) AudioSource.PlayClipAtPoint(sound, cam.position);
    }
}
