using System;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] int hitsToStun = 3;
    [SerializeField] float stunSeconds = 4f;
    [SerializeField] int maxHealth = 100;

    public bool Ready { get; set; }              // em pé e fora do elevador: dá para acertar
    public bool IsStunned => stunned && game.State == GameState.Defending;   // caído, com a blindagem aberta
    public int Health { get; private set; }
    public int MaxHealth => maxHealth;
    public int HitsTaken { get; private set; }
    public int HitsToStun => hitsToStun;
    public float StunLeft => IsStunned ? Mathf.Clamp((stunEnds - Time.time) / stunSeconds, 0f, 1f) : 0f;

    public event Action Hurt;                // apanhou e continua em pé
    public event Action<bool> StunChanged;   // caiu (true) ou vai levantar (false)
    public event Action KnockedDown;         // na luta, a investida derrubou

    bool stunned;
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

    // A investida vale por todos os golpes que faltam na defesa e, na luta, também derruba
    public bool TakeRam(int damage)
    {
        if (Ready && game.State == GameState.Defending) HitsTaken = hitsToStun - 1;
        if (!TakeHit(damage)) return false;
        if (game.State != GameState.Fighting) return true;

        Ready = false;
        KnockedDown?.Invoke();
        return true;
    }

    // O jogador desmaiou: esta parte recomeça
    public void StartOver()
    {
        HitsTaken = 0;
        Health = maxHealth;
    }

    void Update()
    {
        if (IsStunned && Time.time >= stunEnds) SetStunned(false);
    }

    void SetStunned(bool value)
    {
        stunned = value;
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
