using System;
using UnityEngine;

// O que faz parte da sala e reage a um tiro: a luminária do teto e o extintor de parede.
// Quebra como o resto, mas não entra na conta dos objetos do andar.
public abstract class Trap : MonoBehaviour
{
    [SerializeField] protected Breakable item;
    [SerializeField] protected BossHealth boss;
    [SerializeField] protected PlayerHealth player;
    [SerializeField] protected int bossDamage = 18;     // na luta; na defesa ele cai de uma vez
    [SerializeField] protected int playerDamage = 10;   // fique longe

    public static event Action CaughtBoss;    // pegou o chefe

    public abstract string Hint { get; }      // o que a mira ensina

    protected void HitBoss()
    {
        if (boss.TakeRam(bossDamage)) CaughtBoss?.Invoke();
    }
}
