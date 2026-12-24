using UnityEngine;

// A cápsula de cada tiro e o pente vazio: saem da pistola, quicam e ficam um tempo no chão
public class GunScrap : MonoBehaviour
{
    const float Gravity = 9.8f, Bounce = 0.35f, Seconds = 20f;

    [SerializeField] float height = 0.008f;   // do chão até o meio dele, quando deitado
    [SerializeField] Vector3 lying;           // como ele fica no chão
    [SerializeField] AudioClip sound;

    Vector3 velocity, spin;
    bool landed, still;

    public void Throw(Vector3 speed, Vector3 turn)
    {
        velocity = speed;
        spin = turn;
        Destroy(gameObject, Seconds);
    }

    void Update()
    {
        if (still) return;

        velocity += Vector3.down * (Gravity * Time.deltaTime);
        float step = velocity.magnitude * Time.deltaTime;
        if (!Physics.Raycast(transform.position, velocity.normalized, out RaycastHit hit, step + height, GameLayers.HittableMask, QueryTriggerInteraction.Ignore))
        {
            transform.position += velocity * Time.deltaTime;
            transform.Rotate(spin * Time.deltaTime);
            return;
        }

        if (!landed && sound != null) AudioSource.PlayClipAtPoint(sound, hit.point);
        landed = true;
        transform.position = hit.point + hit.normal * height;
        velocity = Vector3.Reflect(velocity, hit.normal) * Bounce;
        if (hit.normal.y < 0.7f || velocity.y > 0.6f) return;

        still = true;
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Quaternion.Euler(lying);
    }
}
