using System;
using UnityEngine;

// A pasta de provas: esconde uma em cada sala, solta quando o móvel quebra e conta quantas o jogador achou.
public class EvidenceCase : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] Transform player;
    [SerializeField] Evidence[] evidence = new Evidence[0];

    public int Total => evidence.Length;
    public int Found { get; private set; }
    public bool IsComplete => Total > 0 && Found == Total;
    public Evidence this[int index] => evidence[index];

    public event Action<Evidence> Dropped;
    public event Action<Evidence> Collected;

    void Awake()
    {
        foreach (Evidence proof in evidence)
        {
            proof.Hide();
            proof.Found += OnFound;
        }
    }

    void OnEnable() => game.ItemBroken += OnItemBroken;
    void OnDisable() => game.ItemBroken -= OnItemBroken;

    void OnItemBroken(Breakable item)
    {
        foreach (Evidence proof in evidence)
        {
            if (!proof.IsInside(item)) continue;
            proof.Drop(item.transform.position, player.position);
            Dropped?.Invoke(proof);
        }
    }

    void OnFound(Evidence proof)
    {
        Found++;
        Collected?.Invoke(proof);
    }
}
