using System;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] int hitsToStun = 3;
    [SerializeField] float stunSeconds = 4f;
    [SerializeField] int maxHealth = 60;

    public bool Ready { get; set; }              // em pé e fora do elevador: dá para acertar
    public bool IsStunned { get; private set; }  // caído, com a blindagem aberta
    public int Health { get; private set; }
    public int HitsTaken { get; private set; }
    public int HitsToStun => hitsToStun;
    public float StunLeft => IsStunned ? Mathf.Clamp((stunEnds - Time.time) / stunSeconds, 0f, 1f) : 0f;

    public event Action Hurt;                // apanhou e continua em pé
    public event Action<bool> StunChanged;   // caiu (true) ou vai levantar (false)

    float stunEnds;

    void Awake() => Health = maxHealth;

    // Devolve false quando o golpe não faz efeito
    public bool TakeHit(int damage)
    {
        if (!Ready) return false;

        if (game.State == GameState.Defending)
        {
            // Defesa: ele não perde vida, só cai
            HitsTaken++;
            if (HitsTaken >= hitsToStun) SetStunned(true);
            else Hurt?.Invoke();
            return true;
        }
        if (game.State == GameState.Fighting)
        {
            // Luta: agora vale a barra de vida
            Health = Mathf.Max(0, Health - damage);
            if (Health == 0) game.BossDefeated();
            else Hurt?.Invoke();
            return true;
        }
        return false;
    }

    // O jogador desmaiou: a contagem recomeça
    public void ForgetHits() => HitsTaken = 0;

    void Update()
    {
        if (IsStunned && Time.time >= stunEnds && game.State == GameState.Defending) SetStunned(false);
    }

    void SetStunned(bool value)
    {
        IsStunned = value;
        HitsTaken = 0;
        if (value)
        {
            Ready = false;   // volta a valer quando ele fica em pé
            stunEnds = Time.time + stunSeconds;
        }
        game.SetBossStunned(value);
        StunChanged?.Invoke(value);
    }
}
