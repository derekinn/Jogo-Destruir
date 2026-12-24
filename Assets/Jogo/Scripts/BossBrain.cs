using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Cabeça do chefe. Ele espera no elevador e desce quando sobra um ponto vital:
// vai até a sala, arromba a porta se ela ainda estiver inteira e fica de guarda.
public class BossBrain : MonoBehaviour
{
    // Estados do Chefe.controller, que têm os nomes das animações do modelo
    const string Idle = "Parado", Walk = "Andar", Punch = "Socar", Fall = "Cair";
    const float StepSpeed = 1.9f;       // velocidade em que o passo do "Andar" não escorrega, em metros por segundo
    const float PunchHit = 11f / 30f;   // o punho chega no quadro 11 do "Socar"
    const float PunchEnd = 24f / 30f;

    [SerializeField] GameManager game;
    [SerializeField] Elevator elevator;
    [SerializeField] BossVoice voice;
    [SerializeField] Transform player;
    [SerializeField] GuardPost[] posts = new GuardPost[0];   // um para cada ponto vital

    [Header("Corpo")]
    [SerializeField] Animator animator;
    [SerializeField] Collider body;
    [SerializeField] NavMeshAgent agent;      // começa desligado: dentro do elevador não tem chão marcado
    [SerializeField] NavMeshData floor;       // por onde ele pode andar, criado pelo montador
    [SerializeField] float turnSpeed = 300f;  // graus por segundo
    [SerializeField] int doorDamage = 4;      // o mesmo da marreta
    [SerializeField] float arrivalDelay = 2f; // o elevador só chega depois que a luz volta

    public bool Arrived { get; private set; }   // já está no andar

    NavMeshDataInstance floorInstance;
    string playing;
    bool leaving;     // saindo do elevador, ainda sem o agente
    bool punching;

    void Awake() => floorInstance = NavMesh.AddNavMeshData(floor);
    void OnEnable() => game.StateChanged += OnStateChanged;
    void OnDisable() => game.StateChanged -= OnStateChanged;
    void OnDestroy() => floorInstance.Remove();
    void Start() => Play(Idle);

    void OnStateChanged(GameState state)
    {
        if (state == GameState.Defending) StartCoroutine(ComeDown());
        if (state == GameState.Won) GiveUp();
    }

    void Update()
    {
        if (playing == Fall) return;
        if (agent.enabled) agent.isStopped = PlayerInTheWay();   // não atravessa o jogador: espera
        if (punching) return;

        float speed = leaving ? agent.speed : agent.enabled ? agent.velocity.magnitude : 0f;
        bool walking = speed > 0.15f;
        Play(walking ? Walk : Idle);
        animator.speed = walking ? speed / StepSpeed : 1f;       // o passo acompanha a velocidade
    }

    // ------------------------------------------------------------------ o que ele faz

    IEnumerator ComeDown()
    {
        yield return new WaitForSeconds(arrivalDelay);
        Arrived = true;
        yield return elevator.Open();

        voice.Plead();
        leaving = true;
        while (transform.position != elevator.Exit)
        {
            if (!PlayerInTheWay())
                transform.position = Vector3.MoveTowards(transform.position, elevator.Exit, agent.speed * Time.deltaTime);
            yield return null;
        }
        leaving = false;
        agent.enabled = true;
        agent.velocity = transform.forward * agent.speed;   // continua no embalo, sem dar um tranco
        StartCoroutine(elevator.Close());

        GuardPost post = Array.Find(posts, p => p.Vital == game.LastVital);
        if (post.Door != null)
        {
            yield return WalkTo(post.DoorSpot);
            while (post.Door != null) yield return PunchDown(post.Door);
        }
        yield return WalkTo(post.transform.position);

        while (true)
        {
            TurnTo(player.position);
            yield return null;
        }
    }

    IEnumerator WalkTo(Vector3 target)
    {
        agent.SetDestination(target);
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance) yield return null;
    }

    IEnumerator PunchDown(Breakable door)
    {
        while (door != null && !TurnTo(door.transform.position)) yield return null;

        punching = true;
        Play(Punch);
        yield return new WaitForSeconds(PunchHit);
        if (door != null)
            door.TakeHit(Tool.Sledgehammer, doorDamage, door.transform.position + Vector3.up * 1.36f, transform.forward);
        yield return new WaitForSeconds(PunchEnd - PunchHit);
        punching = false;
        playing = null;   // o próximo soco começa do início
    }

    void GiveUp()
    {
        StopAllCoroutines();
        if (agent.enabled) agent.ResetPath();
        body.enabled = false;   // deitado, a cápsula em pé viraria uma parede invisível
        Play(Fall);
    }

    // ------------------------------------------------------------------ corpo

    void Play(string state)
    {
        if (playing == state) return;
        playing = state;
        animator.speed = 1f;
        animator.CrossFadeInFixedTime(state, 0.15f);
    }

    // Vira para o ponto aos poucos. Devolve true quando já está de frente para ele.
    bool TurnTo(Vector3 point)
    {
        Vector3 direction = point - transform.position;
        direction.y = 0f;
        if (direction.magnitude < 0.05f) return true;

        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        return Quaternion.Angle(transform.rotation, target) < 2f;
    }

    bool PlayerInTheWay()
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        Vector3 heading = agent.enabled && agent.desiredVelocity.magnitude > 0.1f ? agent.desiredVelocity : transform.forward;
        return toPlayer.magnitude < 1.1f && Vector3.Dot(toPlayer.normalized, heading.normalized) > 0.5f;
    }
}
