using UnityEngine;

// Extintor de parede cheio de pressão. Quebrou, explode: derruba o chefe, quebra o que está perto e enche o lugar de fumaça.
public class PressureTank : Trap
{
    const float FromWall = 0.45f;       // de onde a explosão se espalha
    const float SmokeFromWall = 1.2f;

    [SerializeField] CameraShake view;
    [SerializeField] SmokeCloud smoke;             // prefab
    [SerializeField] float radius = 2.7f;          // pega o chefe
    [SerializeField] float shortRadius = 1.9f;     // pega o jogador e os objetos
    [SerializeField] int itemDamage = 4;
    [SerializeField] AudioClip blastSound;

    public override string Hint => "Atire: o extintor explode";

    void OnEnable() => item.Broken += Explode;
    void OnDisable() => item.Broken -= Explode;

    void Explode(Breakable self)
    {
        Vector3 center = transform.position + transform.forward * FromWall;
        Instantiate(smoke, transform.position + transform.forward * SmokeFromWall, transform.rotation);
        if (blastSound != null) AudioSource.PlayClipAtPoint(blastSound, center);
        view.Shake(Mathf.Lerp(0.2f, 0.03f, Vector3.Distance(center, view.transform.position) / 10f));

        if (Reaches(center, boss.transform.position + Vector3.up * 1.2f, radius)) HitBoss();
        if (Reaches(center, player.Chest, shortRadius)) player.TakeHit(playerDamage);

        Vector3 low = new Vector3(center.x, 0.3f, center.z), high = new Vector3(center.x, 2f, center.z);
        foreach (Collider part in Physics.OverlapCapsule(low, high, shortRadius, 1 << GameLayers.Breakable, QueryTriggerInteraction.Ignore))
        {
            Breakable near = part.GetComponentInParent<Breakable>();
            if (near == null || near.IsBroken || !Reaches(center, part.bounds.center, 10f)) continue;
            near.TakeHit(Tool.Extinguisher, itemDamage, center, near.transform.position - center);
        }
    }

    // Perto o bastante e sem parede no meio. O corpo do chefe não conta como parede.
    static bool Reaches(Vector3 from, Vector3 to, float distance)
    {
        Vector3 way = to - from;
        if (new Vector2(way.x, way.z).magnitude > distance) return false;
        return !Physics.Raycast(from, way.normalized, out RaycastHit hit, way.magnitude, 1, QueryTriggerInteraction.Ignore)
               || hit.collider.GetComponentInParent<BossHealth>() != null;
    }
}
