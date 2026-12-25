using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Um golpe comum, a investida, que derruba, ou um tiro na cabeça
public enum Blow { Normal, Ram, Head }

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] Transform cam;
    [SerializeField] CameraShake shake;
    [SerializeField] float reach = 2f;
    [SerializeField] float radius = 0.2f;

    [Header("Som")]
    [SerializeField] AudioClip[] swingSounds = new AudioClip[0];
    [SerializeField] AudioClip noEffectSound;

    // Na ordem: mãos, extintor, marreta
    static readonly int[] Damage = { 1, 2, 4 };
    static readonly float[] Cooldown = { 0.45f, 0.6f, 0.8f };

    public Tool Current { get; private set; } = Tool.Hands;
    public event Action<Tool> Swung;
    public event Action<Tool> ToolChanged;
    public event Action<Tool> Blocked;   // bateu em algo que pede uma ferramenta melhor
    public event Action HitShield;       // bateu no ponto vital com a blindagem fechada
    public event Action ThrowPressed;    // clicou com um objeto nas mãos
    public event Action TriggerPulled;   // clicou com a pistola na mão
    public bool Frozen { get; set; }     // desmaiado: não bate
    public bool HandsFull { get; set; }  // carregando um objeto: não bate, arremessa
    public bool GunOut { get; set; }     // com a pistola na mão: não bate, atira
    public bool Charging { get; set; }   // no meio da investida: não bate nem atira
    public bool ButtonHeld => attack.IsPressed();

    InputAction attack;
    float nextHit;

    void Awake() => attack = new InputAction("Bater", InputActionType.Button, "<Mouse>/leftButton");
    void OnEnable() => attack.Enable();
    void OnDisable() => attack.Disable();
    void OnDestroy() => attack.Dispose();

    // Só troca se a ferramenta nova for melhor
    public void PickUp(Tool tool)
    {
        if (tool <= Current) return;
        Current = tool;
        ToolChanged?.Invoke(tool);
    }

    void Update()
    {
        if (Frozen) return;

        // Depois do Esc, o primeiro clique só prende o mouse de novo
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (attack.WasPressedThisFrame())
            {
                Cursor.lockState = CursorLockMode.Locked;
                nextHit = Time.time + 0.2f;
            }
            return;
        }

        if (Charging) return;
        if (HandsFull)
        {
            if (attack.WasPressedThisFrame()) ThrowPressed?.Invoke();
            return;
        }
        if (GunOut)
        {
            if (Time.time >= nextHit && attack.WasPressedThisFrame()) TriggerPulled?.Invoke();
            return;
        }

        // Segurar o botão continua batendo
        if (Time.time < nextHit || !attack.IsPressed()) return;
        nextHit = Time.time + Cooldown[(int)Current];
        Swung?.Invoke(Current);
        if (swingSounds.Length > 0)
            AudioSource.PlayClipAtPoint(swingSounds[UnityEngine.Random.Range(0, swingSounds.Length)], cam.position);

        // Ignora os gatilhos, senão a área de pegar o extintor seguraria o golpe
        if (!Physics.SphereCast(cam.position, radius, cam.forward, out RaycastHit hit, reach,
                                GameLayers.HittableMask, QueryTriggerInteraction.Ignore)) return;
        Strike(hit, Current, Damage[(int)Current], cam.forward);
    }

    // Fica um tempo sem bater
    public void Wait(float seconds) => nextHit = Mathf.Max(nextHit, Time.time + seconds);

    // Arremessa o que estiver nas mãos
    public void ThrowHeld() => ThrowPressed?.Invoke();

    // O que acontece com o que foi acertado, por um golpe, um tiro ou um objeto arremessado.
    // Devolve false quando não fez efeito.
    public bool Strike(RaycastHit hit, Tool tool, int damage, Vector3 direction) =>
        Strike(hit.collider, hit.point, tool, damage, direction, Blow.Normal);

    public bool Strike(Collider part, Vector3 point, Tool tool, int damage, Vector3 direction, Blow blow)
    {
        bool worked = false;

        Breakable target = part.GetComponentInParent<Breakable>();
        if (target != null)
        {
            worked = target.TakeHit(tool, damage, point, direction, blow == Blow.Ram ? 3f : 1f);
            if (target.Locked) HitShield?.Invoke();
            else if (!worked && target.MinTool > tool) Blocked?.Invoke(target.MinTool);
        }

        BossHealth boss = part.GetComponentInParent<BossHealth>();
        if (boss != null)
            worked = blow == Blow.Ram ? boss.TakeRam(damage) : blow == Blow.Head ? boss.TakeHeadshot(damage) : boss.TakeHit(damage);

        if (shake != null) shake.Shake(worked ? 0.035f : 0.015f);
        if (!worked && noEffectSound != null) AudioSource.PlayClipAtPoint(noEffectSound, point, 0.6f);
        return worked;
    }
}
