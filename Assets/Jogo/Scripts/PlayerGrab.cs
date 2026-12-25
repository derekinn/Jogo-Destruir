using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Botão direito: pega o objeto leve que está na mira. Com ele nas mãos, qualquer botão arremessa.
// Serve para quebrar de longe, e o que foi arremessado se quebra junto. Com a pistola na mão, o botão direito é a mira dela.
public class PlayerGrab : MonoBehaviour
{
    const Tool Strength = Tool.Extinguisher;   // quebra vidro, mas não a grade nem a porta de aço
    const float GrabSeconds = 0.15f;           // do lugar até as mãos
    const float Rest = 0.35f;                  // do arremesso até o próximo golpe
    const float FarAim = 12f;                  // mais longe que isso, o objeto cai antes

    [SerializeField] Transform cam;
    [SerializeField] PlayerAttack attack;
    [SerializeField] HandsView hands;
    [SerializeField] float reach = 2.3f;       // um pouco mais que o golpe
    [SerializeField] float radius = 0.2f;
    [SerializeField] float throwSpeed = 14f;   // metros por segundo
    [SerializeField] int throwDamage = 6;
    [SerializeField] AudioClip grabSound, throwSound;

    public bool Holding => held != null;
    public bool CanGrab { get; private set; }  // tem algo leve na mira
    public event Action Thrown;
    public event Action TooHeavy;              // tentou pegar algo que não dá para levantar

    InputAction grab;
    ThrownItem held;
    float heldSeconds;

    void Awake() => grab = new InputAction("Pegar", InputActionType.Button, "<Mouse>/rightButton");

    void OnEnable()
    {
        grab.Enable();
        attack.ThrowPressed += TryToThrow;
    }

    void OnDisable()
    {
        grab.Disable();
        attack.ThrowPressed -= TryToThrow;
    }

    void OnDestroy() => grab.Dispose();

    void Update()
    {
        CanGrab = false;
        if (attack.Frozen)
        {
            if (held != null) LetGo().Smash(cam.forward);   // desmaiou: cai e quebra
            return;
        }
        if (Cursor.lockState != CursorLockMode.Locked || attack.Charging) return;

        if (held != null)
        {
            heldSeconds += Time.deltaTime;
            held.Hold(Mathf.SmoothStep(0f, 1f, heldSeconds / GrabSeconds));
            if (grab.WasPressedThisFrame()) TryToThrow();
            return;
        }

        if (attack.GunOut) return;

        Breakable target = null;
        if (Physics.SphereCast(cam.position, radius, cam.forward, out RaycastHit hit, reach,
                               GameLayers.HittableMask, QueryTriggerInteraction.Ignore))
            target = hit.collider.GetComponentInParent<Breakable>();
        if (target == null) return;

        CanGrab = target.IsLight && target.CanBePickedUp;
        if (!grab.WasPressedThisFrame()) return;
        if (CanGrab) Take(target);
        else if (!target.IsLight) TooHeavy?.Invoke();
    }

    void Take(Breakable item)
    {
        CanGrab = false;
        heldSeconds = 0f;
        held = ThrownItem.Take(item);
        attack.HandsFull = true;
        hands.Carry(held.AttachTo(hands.transform));
        if (grabSound != null) AudioSource.PlayClipAtPoint(grabSound, cam.position, 0.6f);
    }

    void TryToThrow()
    {
        if (held == null || heldSeconds < GrabSeconds) return;

        // Vai para o que está no meio da tela
        Vector3 aim = Physics.Raycast(cam.position, cam.forward, out RaycastHit seen, FarAim, GameLayers.HittableMask, QueryTriggerInteraction.Ignore)
            ? seen.point : cam.position + cam.forward * FarAim;
        LetGo().Throw(cam.position, aim, throwSpeed,
                      (hit, direction) => attack.Strike(hit, Strength, throwDamage, direction));
        attack.Wait(Rest);
        if (throwSound != null) AudioSource.PlayClipAtPoint(throwSound, cam.position);
        Thrown?.Invoke();
    }

    ThrownItem LetGo()
    {
        ThrownItem item = held;
        held = null;
        item.transform.SetParent(null, true);
        attack.HandsFull = false;
        hands.Release();
        return item;
    }
}
