using System;
using UnityEngine;
using UnityEngine.InputSystem;

// A pistola do chefe, uma Desert Eagle prateada. Q puxa e guarda; com ela na mão, cada clique é um tiro e R recarrega.
// As balas são contadas: quando acabam, o jogador volta para a ferramenta.
public class PlayerGun : MonoBehaviour
{
    const Tool Strength = Tool.Extinguisher;   // quebra vidro, mas não a grade nem a porta de aço

    [SerializeField] Transform cam;
    [SerializeField] PlayerAttack attack;
    [SerializeField] CameraShake shake;
    [SerializeField] PlayerController controller;
    [SerializeField] int damage = 5;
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
    public float ReloadProgress => Reloading ? Mathf.Clamp(1f - (reloadEnds - Time.time) / reloadSeconds, 0f, 1f) : 0f;

    public event Action Taken, Fired, RanOut;
    public event Action<int> FoundBullets;
    public event Action<RaycastHit> Hit;

    InputAction swap, reload;
    float nextShot, reloadEnds;

    void Awake()
    {
        swap = new InputAction("Trocar", InputActionType.Button, "<Keyboard>/q");
        reload = new InputAction("Recarregar", InputActionType.Button, "<Keyboard>/r");
    }

    void OnEnable()
    {
        swap.Enable();
        reload.Enable();
        attack.TriggerPulled += Fire;
    }

    void OnDisable()
    {
        swap.Disable();
        reload.Disable();
        attack.TriggerPulled -= Fire;
    }

    void OnDestroy()
    {
        swap.Dispose();
        reload.Dispose();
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
        if (!Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, range, GameLayers.HittableMask, QueryTriggerInteraction.Ignore)) return;
        Hit?.Invoke(hit);
        attack.Strike(hit, Strength, damage, cam.forward);
    }

    void Play(AudioClip sound)
    {
        if (sound != null) AudioSource.PlayClipAtPoint(sound, cam.position);
    }
}
