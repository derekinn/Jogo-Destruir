using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Quebrar coisas, bater no chefe e apanhar enchem a raiva. Com ela cheia, o Espaço dá uma investida:
// uma corrida curta que atravessa portas e móveis e derruba o chefe. Parede e ponto vital seguram.
public class PlayerRage : MonoBehaviour
{
    const Tool Strength = Tool.Sledgehammer;   // passa até pela grade e pela porta de aço
    const float Full = 100f;
    const float RoomToStart = 1f;              // de cara para a parede, não gasta a raiva à toa

    [SerializeField] GameManager game;
    [SerializeField] BossHealth boss;
    [SerializeField] PlayerHealth health;
    [SerializeField] PlayerController controller;
    [SerializeField] PlayerAttack attack;
    [SerializeField] CharacterController body;
    [SerializeField] CameraShake view;

    [Header("Encher (a barra tem 100)")]
    [SerializeField] float perItem = 8f;
    [SerializeField] float perBossHit = 6f;
    [SerializeField] float perHurt = 20f;

    [Header("Investida")]
    [SerializeField] float speed = 11f;        // o jogador anda a 4
    [SerializeField] float seconds = 1f;
    [SerializeField] int damage = 12;          // o que a porta de aço aguenta

    [Header("Som")]
    [SerializeField] AudioClip fullSound, chargeSound, crashSound;

    public float Level => amount / Full;       // 0 vazia, 1 cheia
    public bool Ready => amount >= Full && !Charging;
    public bool Charging { get; private set; }

    public event Action Filled, Started, NotYet, NoRoom;

    readonly HashSet<Breakable> struck = new HashSet<Breakable>();   // cada coisa só leva uma pancada
    InputAction charge;
    float amount, left, stuck;

    void Awake() => charge = new InputAction("Investida", InputActionType.Button, "<Keyboard>/space");

    void OnEnable()
    {
        charge.Enable();
        game.ItemBroken += OnItemBroken;
        boss.Hurt += OnBossHurt;
        health.Hurt += OnHurt;
    }

    void OnDisable()
    {
        charge.Disable();
        game.ItemBroken -= OnItemBroken;
        boss.Hurt -= OnBossHurt;
        health.Hurt -= OnHurt;
    }

    void OnDestroy() => charge.Dispose();

    void OnItemBroken(Breakable item) => Add(perItem);
    void OnBossHurt() => Add(perBossHit);
    void OnHurt() => Add(perHurt);

    void Add(float value)
    {
        if (Charging || amount >= Full) return;   // o que a investida quebra não conta
        amount = Mathf.Min(Full, amount + value);
        if (amount < Full) return;
        Play(fullSound);
        Filled?.Invoke();
    }

    void Update()
    {
        if (Charging) Charge();
        else if (charge.WasPressedThisFrame() && !attack.Frozen && Cursor.lockState == CursorLockMode.Locked) TryToCharge();
    }

    void TryToCharge()
    {
        if (!Ready) NotYet?.Invoke();
        else if (WallAhead(RoomToStart)) NoRoom?.Invoke();
        else
        {
            attack.ThrowHeld();   // com um objeto nas mãos, arremessa e vai atrás
            if (attack.HandsFull) return;

            Charging = attack.Charging = true;
            left = seconds;
            stuck = 0f;
            struck.Clear();
            Play(chargeSound);
            Started?.Invoke();
        }
    }

    void Charge()
    {
        left -= Time.deltaTime;
        if (left <= 0f || attack.Frozen)
        {
            Stop();
            return;
        }

        amount = Full * left / seconds;                               // a barra esvazia durante a corrida
        controller.Rush = speed * Mathf.Min(1f, 4f * left / seconds);  // e a corrida perde força no fim
        view.Rush = 1f;

        // Algo que não quebra segurou o corpo
        bool slow = new Vector2(body.velocity.x, body.velocity.z).magnitude < 0.3f * controller.Rush;
        stuck = slow ? stuck + Time.deltaTime : 0f;
        if (!Ram() || stuck > 0.12f || WallAhead(body.radius + 0.1f)) Crash();
    }

    // Quebra o que está logo à frente, antes de o corpo encostar. Devolve false quando algo aguenta a pancada.
    bool Ram()
    {
        Vector3 forward = transform.forward;
        Vector3 front = transform.position + forward * (0.3f + 2f * controller.Rush * Time.deltaTime);
        Vector3 chest = transform.position + Vector3.up;
        foreach (Collider part in Physics.OverlapCapsule(front + Vector3.up * 0.55f, front + Vector3.up * 1.4f, body.radius + 0.1f,
                                                         GameLayers.HittableMask, QueryTriggerInteraction.Ignore))
        {
            if (part.GetComponentInParent<BossHealth>() != null)
            {
                attack.Strike(part, chest, Strength, damage, forward, Blow.Ram);
                return false;
            }

            Breakable item = part.GetComponentInParent<Breakable>();
            if (item == null || item.IsBroken || !struck.Add(item)) continue;
            attack.Strike(part, chest, Strength, damage, forward, Blow.Ram);
            view.Shake(0.06f);
            if (!item.IsBroken) return false;
        }
        return true;
    }

    // De raspão ele escorrega pela parede; só conta a que está de frente
    bool WallAhead(float distance) =>
        Physics.SphereCast(transform.position + Vector3.up, 0.2f, transform.forward, out RaycastHit hit, distance, 1, QueryTriggerInteraction.Ignore)
        && hit.collider.GetComponentInParent<BossHealth>() == null
        && Vector3.Dot(hit.normal, transform.forward) < -0.7f;

    void Crash()
    {
        Play(crashSound);
        view.Shake(0.13f);
        Stop();
    }

    void Stop()
    {
        amount = controller.Rush = view.Rush = 0f;
        Charging = attack.Charging = false;
        attack.Wait(0.25f);
    }

    void Play(AudioClip sound)
    {
        if (sound != null) AudioSource.PlayClipAtPoint(sound, view.transform.position);
    }
}
