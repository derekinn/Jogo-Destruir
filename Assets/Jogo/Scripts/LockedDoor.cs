using System.Collections;
using UnityEngine;

// Porta do almoxarifado: abre sozinha quando o jogador chega perto, mas só depois de pegar a chave.
[RequireComponent(typeof(Collider))]
public class LockedDoor : MonoBehaviour
{
    [SerializeField] Transform leftLeaf, rightLeaf;   // cada folha gira na própria dobradiça
    [SerializeField] GameHud hud;
    [SerializeField] AudioClip lockedSound, openSound;

    bool unlocked, open;

    public void Unlock() => unlocked = true;

    void OnTriggerEnter(Collider other)
    {
        if (open || !other.TryGetComponent(out PlayerAttack _)) return;

        AudioClip sound = unlocked ? openSound : lockedSound;
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position + Vector3.up);

        if (!unlocked)
        {
            hud.Say("Trancada. A chave está em alguma mesa do administrativo");
            return;
        }
        open = true;
        StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        Quaternion left = leftLeaf.localRotation, right = rightLeaf.localRotation;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.7f)
        {
            Turn(left, right, t * (2f - t));   // começa rápido e termina devagar
            yield return null;
        }
        Turn(left, right, 1f);
    }

    void Turn(Quaternion left, Quaternion right, float amount)
    {
        leftLeaf.localRotation = left * Quaternion.Euler(0f, 100f * amount, 0f);
        rightLeaf.localRotation = right * Quaternion.Euler(0f, -100f * amount, 0f);
    }
}
