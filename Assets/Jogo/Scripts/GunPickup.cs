using UnityEngine;

// O revólver na parede ou uma caixa de balas: o jogador pega ao encostar
[RequireComponent(typeof(Collider))]
public class GunPickup : MonoBehaviour
{
    [SerializeField] bool isGun;
    [SerializeField] int bullets = 6;   // só na caixa
    [SerializeField] AudioClip sound;

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerGun gun)) return;

        if (isGun) gun.Take();
        else gun.AddBullets(bullets);
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position);
        Destroy(gameObject);
    }
}
