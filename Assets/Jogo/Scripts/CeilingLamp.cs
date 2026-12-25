using UnityEngine;

// Luminária do teto. Um tiro solta ela: a luz apaga na hora, e ela cai inteira em cima de quem estiver embaixo.
public class CeilingLamp : Trap
{
    const float Gravity = 9.8f;
    const float BossTop = 1.95f, PlayerTop = 1.8f;

    [SerializeField] OfficeAlarm alarm;
    [SerializeField] Light bulb;               // a luz que ela sustenta
    [SerializeField] float share = 1f;         // quanto dessa luz é dela: duas luminárias podem dividir uma
    [SerializeField] Renderer body;
    [SerializeField] Material offGlass;
    [SerializeField] GameObject wires;         // o que sobra no teto
    [SerializeField] Vector2 half = new Vector2(0.65f, 0.175f);   // metade do comprimento e da largura
    [SerializeField] int itemDamage = 4;
    [SerializeField] AudioClip snapSound;

    public override string Hint => "Atire: a luminária cai";

    bool falling;
    float speed;
    Quaternion hung;    // como estava no teto
    Vector3 tumble;     // graus por segundo

    // Devolve false se já está caindo
    public bool Drop()
    {
        if (falling) return false;
        falling = true;
        hung = transform.rotation;
        tumble = new Vector3(Random.Range(-25f, 25f), 0f, Random.value < 0.5f ? -35f : 35f);

        item.PickUp();   // solta do teto: não segura mais tiro nem objeto
        wires.SetActive(true);
        alarm.LoseLamp(bulb, share);
        Material[] materials = body.sharedMaterials;
        for (int i = 0; i < materials.Length; i++)
            if (materials[i] == alarm.LampGlow) materials[i] = offGlass;
        body.sharedMaterials = materials;
        if (snapSound != null) AudioSource.PlayClipAtPoint(snapSound, transform.position);
        return true;
    }

    void Update()
    {
        if (!falling) return;

        speed += Gravity * Time.deltaTime;
        float step = speed * Time.deltaTime;
        Vector3 before = transform.position;
        transform.position += Vector3.down * step;
        transform.Rotate(tumble * Time.deltaTime);

        if (boss.Ready && transform.position.y < BossTop && Over(boss.transform.position, 0.3f)) HitBoss();
        else if (!player.IsDown && transform.position.y < PlayerTop && Over(player.transform.position, 0.25f)) player.TakeHit(playerDamage);
        else
        {
            if (!Physics.Raycast(before, Vector3.down, out RaycastHit hit, step + 0.05f, GameLayers.HittableMask, QueryTriggerInteraction.Ignore)) return;
            transform.position = hit.point + Vector3.up * 0.05f;
            Breakable below = hit.collider.GetComponentInParent<Breakable>();
            if (below != null) below.TakeHit(Tool.Extinguisher, itemDamage, hit.point, Vector3.zero);
        }
        falling = false;
        item.Smash(transform.position, Vector3.zero);
    }

    // Tem alguém embaixo?
    bool Over(Vector3 feet, float width)
    {
        Vector3 local = Quaternion.Inverse(hung) * (feet - transform.position);
        return Mathf.Abs(local.x) < half.x + width && Mathf.Abs(local.z) < half.y + width;
    }
}
