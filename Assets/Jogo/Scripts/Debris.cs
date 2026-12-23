using System.Collections.Generic;
using UnityEngine;

// Fica na raiz da versão quebrada. Depois de um tempo os cacos param no lugar.
public class Debris : MonoBehaviour
{
    [SerializeField] float secondsWithPhysics = 4f;

    void Start() => Invoke(nameof(Freeze), secondsWithPhysics);

    void Freeze()
    {
        foreach (Rigidbody piece in GetComponentsInChildren<Rigidbody>()) piece.isKinematic = true;
    }

    // Quando um objeto quebra, os cacos que estavam apoiados nele voltam a cair.
    // Sem isto, o computador quebrado ficaria flutuando depois que a mesa sumisse.
    public static void Release(Bounds area)
    {
        HashSet<Debris> owners = new HashSet<Debris>();
        foreach (Collider piece in Physics.OverlapBox(area.center, area.extents, Quaternion.identity, 1 << GameLayers.Debris))
        {
            if (piece.attachedRigidbody != null) piece.attachedRigidbody.WakeUp();
            Debris owner = piece.GetComponentInParent<Debris>();
            if (owner != null) owners.Add(owner);
        }
        foreach (Debris owner in owners) owner.Loosen();
    }

    void Loosen()
    {
        CancelInvoke();
        Invoke(nameof(Freeze), secondsWithPhysics);
        foreach (Rigidbody piece in GetComponentsInChildren<Rigidbody>())
        {
            piece.isKinematic = false;
            piece.WakeUp();
        }
    }
}
