using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Cabeça do chefe. Ele espera no elevador e desce quando sobra um ponto vital: vai até a sala,
// arromba a porta se ela ainda estiver inteira e defende o lugar. De perto dá soco; de longe
// arremessa o que o jogador deixou inteiro. Três golpes derrubam, e a blindagem abre enquanto ele está no chão.
// Quando o último ponto vital cai, ele larga a guarda e persegue o jogador pela empresa.
public class BossBrain : MonoBehaviour
{
    // Estados do Chefe.controller, que têm os nomes das animações do modelo
    const string Idle = "Parado", Walk = "Andar", Punch = "Socar", Throw = "Arremessar", Fall = "Cair", GetUp = "Levantar";
    const float StepSpeed = 1.9f;       // velocidade em que o passo do "Andar" não escorrega, em metros por segundo

    // Tempos das animações, que têm 30 quadros por segundo
    const float PunchHit = 11f / 30f, PunchEnd = 24f / 30f;                             // o punho chega; volta à guarda
    const float ThrowGrab = 9f / 30f, ThrowRelease = 21f / 30f, ThrowEnd = 36f / 30f;   // agacha e pega; solta; termina
    const float GetUpEnd = 40f / 30f;
    const float KnockedSeconds = 2.2f;   // derrubado na luta, até começar a levantar

    const float CloseEnough = 2f;        // de tão perto ele percebe o jogador mesmo na fumaça
    const float DarkSight = 5f;          // até onde ele enxerga alguém numa sala apagada

    [SerializeField] GameManager game;
    [SerializeField] Elevator elevator;
    [SerializeField] BossVoice voice;
    [SerializeField] BossHealth health;
    [SerializeField] PlayerHealth player;
    [SerializeField] GuardPost[] posts = new GuardPost[0];   // um para cada ponto vital
    [SerializeField] OfficeAlarm lights;

    [Header("Corpo")]
    [SerializeField] Animator animator;
    [SerializeField] Collider body;
    [SerializeField] Transform leftHand, rightHand;
    [SerializeField] NavMeshAgent agent;      // começa desligado: dentro do elevador não tem chão marcado
    [SerializeField] NavMeshData floor;       // por onde ele pode andar, criado pelo montador
    [SerializeField] float turnSpeed = 300f;  // graus por segundo
    [SerializeField] int doorDamage = 4;      // o mesmo da marreta
    [SerializeField] float arrivalDelay = 2f; // o elevador só chega depois que a luz volta

    [Header("Defesa")]
    [SerializeField] float guardRadius = 4f;     // quem chega mais perto que isso do ponto vital apanha
    [SerializeField] int punchDamage = 25;
    [SerializeField] float punchReach = 1.45f;   // do meio dele ao meio do jogador
    [SerializeField] float punchPause = 1.5f;    // de um soco ao outro, em segundos
    [SerializeField] int throwDamage = 15;
    [SerializeField] Breakable[] throwables = new Breakable[0];   // o que cabe na mão dele
    [SerializeField] AudioClip throwSound;

    [Header("Luta final")]
    [SerializeField] float chaseSpeed = 3.2f;    // o jogador anda a 4
    [SerializeField] float angryDelay = 2f;      // no chão, enquanto a luz falha
    [SerializeField] float chargeDistance = 4f;  // mais perto que isso ele não para para arremessar: vem dar soco

    public bool Arrived { get; private set; }   // já está no andar
    public bool OnGuard { get; private set; }   // já chegou ao ponto vital

    NavMeshDataInstance floorInstance;
    string playing;
    bool leaving;     // saindo do elevador, ainda sem o agente
    bool acting;      // no meio de um soco ou de um arremesso
    GuardPost post;   // o do último ponto vital
    ThrownItem held;
    Vector3 aim;      // onde o jogador estava quando ele olhou pela última vez
    Vector3 lastSeen; // na fumaça, ele vai até onde viu o jogador por último
    Vector3? destination;
    float nextPunch, nextThrow;

    void Awake() => floorInstance = NavMesh.AddNavMeshData(floor);

    void OnEnable()
    {
        game.StateChanged += OnStateChanged;
        health.StunChanged += OnStunChanged;
        health.KnockedDown += OnKnockedDown;
        player.Fell += health.StartOver;
        player.Returned += OnPlayerReturned;
    }

    void OnDisable()
    {
        game.StateChanged -= OnStateChanged;
        health.StunChanged -= OnStunChanged;
        health.KnockedDown -= OnKnockedDown;
        player.Fell -= health.StartOver;
        player.Returned -= OnPlayerReturned;
    }

    void OnDestroy() => floorInstance.Remove();
    void Start() => Play(Idle);

    void OnStateChanged(GameState state)
    {
        if (state == GameState.Defending) StartCoroutine(ComeDown());
        if (state == GameState.Fighting)
        {
            Interrupt();
            StartCoroutine(GetAngry());
        }
        if (state == GameState.Won) GiveUp();
    }

    // Na luta, o desmaio recomeça a briga: o jogador na recepção e ele onde ficava de guarda.
    // A tela ainda está preta, então ninguém vê a mudança.
    void OnPlayerReturned()
    {
        if (game.State != GameState.Fighting) return;
        Interrupt();
        agent.Warp(post.transform.position);
        transform.rotation = post.transform.rotation;
        body.enabled = health.Ready = true;   // podia estar no chão
        EndAction();
        StartCoroutine(Fight());
    }

    void OnStunChanged(bool down)
    {
        Interrupt();
        StartCoroutine(down ? FallDown() : StandUp());
    }

    void OnKnockedDown()
    {
        Interrupt();
        StartCoroutine(FallAndGetUp());
    }

    void Update()
    {
        if (playing == Fall || playing == GetUp) return;
        if (agent.enabled) agent.isStopped = acting || PlayerInTheWay();   // não atravessa o jogador: espera
        if (acting) return;

        float speed = leaving ? agent.speed : agent.enabled ? agent.velocity.magnitude : 0f;
        bool walking = speed > 0.15f;
        Play(walking ? Walk : Idle);
        animator.speed = walking ? speed / StepSpeed : 1f;       // o passo acompanha a velocidade
    }

    // Depois da animação, quando as mãos já estão no lugar deste quadro
    void LateUpdate()
    {
        if (held != null) held.HoldIn((leftHand.position + rightHand.position) / 2f, transform.rotation);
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
        elevator.StartCoroutine(elevator.Close());          // no elevador, para a porta fechar mesmo se ele cair
        health.Ready = true;
        yield return Defend();
    }

    // A cada quadro ele escolhe: brigar, abrir a porta, voltar para o posto ou arremessar
    IEnumerator Defend()
    {
        post = Array.Find(posts, p => p.Vital == game.LastVital);
        while (true)
        {
            if (WantsToPunch())
            {
                if (Flat(player.transform.position - transform.position) > punchReach - 0.15f) GoTo(player.transform.position);
                else
                {
                    Stop();
                    if (TurnTo(player.transform.position) && Time.time >= nextPunch) yield return PunchPlayer();
                }
            }
            else if (post.Door != null)
            {
                if (GoTo(post.DoorSpot)) yield return PunchDown(post.Door);
            }
            else if (GoTo(post.transform.position))
            {
                if (!OnGuard) nextThrow = Time.time + 2f;   // dá tempo de ler o aviso
                OnGuard = true;
                TurnTo(player.transform.position);
                if (Time.time >= nextThrow && CanThrow()) yield return ThrowSomething();
            }
            yield return null;
        }
    }

    // Persegue sem parar. De perto, soco; de longe, arremesso.
    // Não há onde se esconder: ele tem a largura do jogador e passa onde o jogador passa.
    IEnumerator Fight()
    {
        agent.speed = chaseSpeed;
        lastSeen = player.transform.position;
        while (true)
        {
            if (!LostInSmoke()) lastSeen = player.transform.position;
            Vector3 target = lastSeen;
            float distance = Flat(target - transform.position);
            if (player.IsDown) Stop();
            else if (distance < punchReach - 0.15f && Sees(1))
            {
                Stop();
                if (TurnTo(target) && Time.time >= nextPunch) yield return PunchPlayer();
            }
            else if (distance > chargeDistance && Time.time >= nextThrow && CanThrow() && FindThrowable() != null)
            {
                Stop();
                if (TurnTo(target)) yield return ThrowSomething();
            }
            else GoTo(target);
            yield return null;
        }
    }

    // O último ponto vital caiu com ele no chão. Ele levanta, e agora é pessoal.
    IEnumerator GetAngry()
    {
        health.Ready = false;
        yield return new WaitForSeconds(angryDelay);
        voice.Dismiss();
        yield return StandUp();
    }

    bool WantsToPunch()
    {
        if (player.IsDown) return false;
        Vector3 target = player.transform.position;
        if (Flat(target - transform.position) < 2f && Sees(GameLayers.HittableMask)) return true;

        // Dentro da sala não adianta se esconder atrás do ponto vital: só parede atrapalha
        return post.Door == null && !LostInSmoke() && Flat(target - post.transform.position) < guardRadius && Sees(1);
    }

    bool CanThrow() => !player.IsDown && Flat(player.transform.position - transform.position) is > 2f and < 12f
                       && Sees(GameLayers.HittableMask) && !LostInSmoke() && !LostInTheDark();

    bool LostInSmoke() => Flat(player.transform.position - transform.position) > CloseEnough
                          && SmokeCloud.Hides(transform.position + Vector3.up * 1.7f, player.Chest);

    bool LostInTheDark() => Flat(player.transform.position - transform.position) > DarkSight && lights.DarknessAt(player.transform.position) > 0.6f;

    // Nada no caminho entre a cabeça dele e o jogador
    bool Sees(int layers) =>
        !Physics.Linecast(Overhead, player.transform.position + Vector3.up * 1.5f, layers, QueryTriggerInteraction.Ignore);

    Vector3 Overhead => transform.position + Vector3.up * 2.1f;

    IEnumerator PunchPlayer()
    {
        nextPunch = Time.time + punchPause;
        acting = true;
        Play(Punch);
        yield return new WaitForSeconds(PunchHit);

        // Dá para escapar: basta sair do alcance ou da frente antes de o punho chegar
        Vector3 toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.magnitude < punchReach && Vector3.Angle(transform.forward, toPlayer) < 50f && Sees(1))
            player.TakeHit(punchDamage);
        yield return new WaitForSeconds(PunchEnd - PunchHit);
        EndAction();
    }

    IEnumerator PunchDown(Breakable door)
    {
        while (door != null && !TurnTo(door.transform.position)) yield return null;

        acting = true;
        Play(Punch);
        yield return new WaitForSeconds(PunchHit);
        if (door != null)
            door.TakeHit(Tool.Sledgehammer, doorDamage, door.transform.position + Vector3.up * 1.36f, transform.forward);
        yield return new WaitForSeconds(PunchEnd - PunchHit);
        EndAction();
    }

    IEnumerator ThrowSomething()
    {
        if (FindThrowable() == null) yield break;   // o jogador quebrou tudo: só resta o soco

        // Quanto mais coisa inteira na empresa, mais ele arremessa
        nextThrow = Time.time + (game.IntactRatio > 0.6f ? 2f : game.IntactRatio >= 0.3f ? 3f : 5f);
        acting = true;
        Play(Throw);
        yield return FacePlayer(ThrowGrab);
        Breakable item = FindThrowable();
        if (item != null) held = ThrownItem.TakeForBoss(item);
        yield return FacePlayer(ThrowRelease - ThrowGrab);

        if (held != null)
        {
            if (throwSound != null) AudioSource.PlayClipAtPoint(throwSound, Overhead);
            held.Throw(player, aim, throwDamage, body);
            held = null;
        }
        yield return new WaitForSeconds(ThrowEnd - ThrowRelease);
        EndAction();
    }

    // O mais longe do jogador, para ele não ver a coisa sumir do lugar
    Breakable FindThrowable()
    {
        Breakable best = null;
        float farthest = 0f;
        foreach (Breakable item in throwables)
        {
            if (item == null || !item.CanBePickedUp) continue;
            float distance = Flat(item.transform.position - player.transform.position);
            if (best != null && distance <= farthest) continue;
            best = item;
            farthest = distance;
        }
        return best;
    }

    IEnumerator FacePlayer(float seconds)
    {
        for (float left = seconds; left > 0f; left -= Time.deltaTime)
        {
            if (!player.IsDown) aim = player.Chest;
            TurnTo(aim);
            yield return null;
        }
    }

    void EndAction()
    {
        acting = false;
        playing = null;   // a mesma animação pode começar de novo
    }

    // ------------------------------------------------------------------ tombo

    IEnumerator FallDown()
    {
        body.enabled = false;   // deitado, a cápsula em pé viraria uma parede invisível
        Play(Fall);
        Quaternion landing = FindRoomToFall();
        while (Quaternion.Angle(transform.rotation, landing) > 0.5f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, landing, 540f * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator FallAndGetUp()
    {
        float up = Time.time + KnockedSeconds;
        yield return FallDown();
        yield return new WaitForSeconds(up - Time.time);
        yield return StandUp();
    }

    IEnumerator StandUp()
    {
        Play(GetUp);
        yield return new WaitForSeconds(GetUpEnd);
        body.enabled = true;
        health.Ready = true;
        EndAction();
        nextThrow = Mathf.Max(nextThrow, Time.time + 1f);
        yield return game.State == GameState.Fighting ? Fight() : Defend();
    }

    // Ele cai de costas: procura, a partir de onde está virado, o primeiro lado em que o corpo cabe no chão
    Quaternion FindRoomToFall()
    {
        Quaternion best = transform.rotation;
        float longest = 0f;
        for (int turn = 0; turn <= 180; turn += 30)
            for (int side = -1; side <= 1; side += 2)
            {
                Quaternion option = transform.rotation * Quaternion.Euler(0f, turn * side, 0f);
                float room = Mathf.Min(RoomTowards(option * new Vector3(0f, 0f, -1.2f)),
                                       RoomTowards(option * new Vector3(-0.45f, 0f, -0.9f)),    // braços abertos
                                       RoomTowards(option * new Vector3(0.45f, 0f, -0.9f)));
                if (room >= 1f) return option;
                if (room <= longest) continue;
                longest = room;
                best = option;
            }
        return best;
    }

    // Quanto do caminho até lá é chão livre: 1 é tudo. O chão marcado já guarda 40 cm até as paredes e os móveis.
    float RoomTowards(Vector3 way) =>
        NavMesh.Raycast(transform.position, transform.position + way, out NavMeshHit hit, NavMesh.AllAreas) ? hit.distance / way.magnitude : 1f;

    void GiveUp()
    {
        Interrupt();
        health.Ready = false;
        StartCoroutine(FallDown());
    }

    // Para o que estiver fazendo. O que estava na mão se quebra ali mesmo.
    void Interrupt()
    {
        StopAllCoroutines();
        acting = leaving = false;
        if (agent.enabled)
        {
            Stop();
            agent.velocity = Vector3.zero;
        }
        if (held == null) return;
        ThrownItem dropped = held;
        held = null;
        dropped.Smash(transform.forward);
    }

    // ------------------------------------------------------------------ corpo

    void Play(string state)
    {
        if (playing == state) return;
        playing = state;
        animator.speed = 1f;
        animator.CrossFadeInFixedTime(state, 0.15f);
    }

    // Anda até lá. Devolve true quando já chegou.
    bool GoTo(Vector3 target)
    {
        if (destination == null || Flat(target - destination.Value) > 0.3f)
        {
            destination = target;
            agent.SetDestination(target);
            return false;
        }
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    }

    void Stop()
    {
        if (destination == null) return;
        destination = null;
        agent.ResetPath();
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
        Vector3 toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0f;
        Vector3 heading = agent.enabled && agent.desiredVelocity.magnitude > 0.1f ? agent.desiredVelocity : transform.forward;
        return toPlayer.magnitude < 1.1f && Vector3.Dot(toPlayer.normalized, heading.normalized) > 0.5f
               && Sees(1);   // atrás de uma parede não atrapalha
    }

    static float Flat(Vector3 way) => new Vector2(way.x, way.z).magnitude;
}
