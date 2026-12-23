using UnityEngine;

// Ferramenta que o jogador pega ao encostar
[RequireComponent(typeof(Collider))]
public class Pickup : MonoBehaviour
{
    [SerializeField] Tool tool = Tool.Extinguisher;
    [SerializeField] AudioClip sound;

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerAttack player)) return;

        player.PickUp(tool);
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position);
        Destroy(gameObject);
    }
}
