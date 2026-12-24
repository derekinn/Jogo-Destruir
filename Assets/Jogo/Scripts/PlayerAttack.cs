using System;
using UnityEngine;
using UnityEngine.InputSystem;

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
    public event Action TriggerPulled;   // clicou com o revólver na mão
    public bool Frozen { get; set; }     // desmaiado: não bate
    public bool HandsFull { get; set; }  // carregando um objeto: não bate, arremessa
    public bool GunOut { get; set; }     // com o revólver na mão: não bate, atira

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

    // O que acontece com o que foi acertado, por um golpe, um tiro ou um objeto arremessado
    public void Strike(RaycastHit hit, Tool tool, int damage, Vector3 direction)
    {
        bool worked = false;

        Breakable target = hit.collider.GetComponentInParent<Breakable>();
        if (target != null)
        {
            worked = target.TakeHit(tool, damage, hit.point, direction);
            if (target.Locked) HitShield?.Invoke();
            else if (!worked && target.MinTool > tool) Blocked?.Invoke(target.MinTool);
        }

        BossHealth boss = hit.collider.GetComponentInParent<BossHealth>();
        if (boss != null) worked = boss.TakeHit(damage);

        if (shake != null) shake.Shake(worked ? 0.035f : 0.015f);
        if (!worked && noEffectSound != null) AudioSource.PlayClipAtPoint(noEffectSound, hit.point, 0.6f);
    }
}
