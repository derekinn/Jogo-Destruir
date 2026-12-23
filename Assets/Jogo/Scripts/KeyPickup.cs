using UnityEngine;

// Chave girando no ar. Quando o jogador encosta, destranca a porta.
[RequireComponent(typeof(Collider))]
public class KeyPickup : MonoBehaviour
{
    [SerializeField] LockedDoor door;
    [SerializeField] GameHud hud;
    [SerializeField] AudioClip sound;

    void Update() => transform.Rotate(0f, 140f * Time.deltaTime, 0f);

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerAttack _)) return;

        door.Unlock();
        hud.Say("Chave na mão. O almoxarifado fica no corredor", 5f);
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position);
        Destroy(gameObject);
    }
}
