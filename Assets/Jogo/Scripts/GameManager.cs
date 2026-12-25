using System;
using UnityEngine;

public enum GameState { Exploring, Defending, Fighting, Won }

// Dono das regras: soma o prejuízo, conta os pontos vitais e troca de etapa.
public class GameManager : MonoBehaviour
{
    [SerializeField] Transform breakablesRoot;                    // pai de tudo que quebra
    [SerializeField] Breakable[] vitalPoints = new Breakable[0];  // servidor, gerador e cofre
    [SerializeField] Transform extrasRoot;                        // luminárias e extintores: dão prejuízo, mas não contam como objeto
    [SerializeField] BossHealth boss;                             // vazio: sem blindagem e sem luta

    public GameState State { get; private set; } = GameState.Exploring;
    public int Damage { get; private set; }      // prejuízo em R$
    public int Total { get; private set; }       // quantos objetos existiam
    public int Remaining { get; private set; }   // quantos ainda estão inteiros
    public int VitalsDown { get; private set; }
    public int VitalsTotal => vitalPoints.Length;
    public float IntactRatio => Total == 0 ? 0f : (float)Remaining / Total;

    public event Action<Breakable> ItemBroken;
    public event Action<GameState> StateChanged;
    public event Action<int> VitalFell;

    public Breakable LastVital => Array.Find(vitalPoints, v => v != null && !v.IsBroken);

    void Awake()
    {
        // Os cacos não atrapalham o jogador a andar
        Physics.IgnoreLayerCollision(GameLayers.Debris, GameLayers.Player);

        foreach (Breakable item in breakablesRoot.GetComponentsInChildren<Breakable>())
        {
            Total++;
            item.Broken += OnBroken;
        }
        Remaining = Total;
        foreach (Breakable item in extrasRoot.GetComponentsInChildren<Breakable>()) item.Broken += Charge;
    }

    void Charge(Breakable item)
    {
        Damage += item.Price;
        ItemBroken?.Invoke(item);
    }

    void OnBroken(Breakable item)
    {
        Remaining--;
        Charge(item);
        if (Array.IndexOf(vitalPoints, item) < 0) return;

        VitalsDown++;
        VitalFell?.Invoke(VitalsDown);

        if (VitalsDown == vitalPoints.Length - 1)
        {
            LastVital.Locked = boss != null;     // a blindagem fecha
            SetState(GameState.Defending);       // e o chefe desce
        }
        else if (VitalsDown == vitalPoints.Length)
        {
            SetState(boss != null ? GameState.Fighting : GameState.Won);   // acabou a defesa, começa a luta
        }
    }

    // O chefe avisa quando cai e quando levanta
    public void SetBossStunned(bool stunned)
    {
        if (State == GameState.Defending) LastVital.Locked = !stunned;
    }

    public void BossDefeated()
    {
        if (State == GameState.Fighting) SetState(GameState.Won);
    }

    void SetState(GameState next)
    {
        State = next;
        StateChanged?.Invoke(next);
    }
}
