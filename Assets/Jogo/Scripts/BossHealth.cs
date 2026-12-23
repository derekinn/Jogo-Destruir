using System;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] int hitsToStun = 3;
    [SerializeField] float stunSeconds = 4f;
    [SerializeField] int maxHealth = 60;

    public bool IsStunned { get; private set; }
    public int Health { get; private set; }

    int hitsTaken;
    float stunEnds;

    void Awake() => Health = maxHealth;

    public void TakeHit(int damage)
    {
        if (game.State == GameState.Defending && !IsStunned)
        {
            // Defesa: ele não perde vida, só cai
            hitsTaken++;
            if (hitsTaken >= hitsToStun) SetStunned(true);
        }
        else if (game.State == GameState.Fighting)
        {
            // Luta: agora vale a barra de vida
            Health = Mathf.Max(0, Health - damage);
            if (Health == 0) game.BossDefeated();
        }
    }

    void Update()
    {
        if (IsStunned && Time.time >= stunEnds) SetStunned(false);
    }

    void SetStunned(bool value)
    {
        IsStunned = value;
        hitsTaken = 0;
        if (value) stunEnds = Time.time + stunSeconds;
        game.SetBossStunned(value);
    }
}
