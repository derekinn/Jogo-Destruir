using System.Collections;
using UnityEngine;

public enum Tool { Hands, Extinguisher, Sledgehammer }

// Vai em tudo que quebra. Perde resistência a cada golpe e, no fim,
// troca o objeto inteiro pela versão em pedaços.
public class Breakable : MonoBehaviour
{
    [Header("Regras")]
    [SerializeField] int toughness = 2;
    [SerializeField] int price = 300;
    [SerializeField] Tool minTool = Tool.Hands;

    [Header("Quebra")]
    [SerializeField] GameObject brokenPrefab;
    [SerializeField] float scatter = 1.4f;                       // força com que os cacos se espalham
    [SerializeField] Breakable[] itemsOnTop = new Breakable[0];  // quebram junto com este
    [SerializeField] Rigidbody[] looseItems = new Rigidbody[0];  // só caem (caneca, papéis)

    [Header("Som")]
    [SerializeField] AudioClip[] hitSounds = new AudioClip[0];
    [SerializeField] AudioClip[] breakSounds = new AudioClip[0];

    public event System.Action<Breakable> Broken;
    public int Price => price;
    public Tool MinTool => minTool;
    public bool IsBroken { get; private set; }
    public bool Locked { get; set; }   // blindagem do último ponto vital

    Vector3 home;
    Coroutine shaking;

    void Awake() => home = transform.localPosition;

    // Devolve false quando o golpe não faz efeito
    public bool TakeHit(Tool tool, int damage, Vector3 hitPoint, Vector3 direction)
    {
        if (IsBroken || Locked || tool < minTool) return false;

        toughness -= damage;
        if (toughness <= 0)
        {
            Break(hitPoint, direction);
            return true;
        }

        PlayRandom(hitSounds, hitPoint);
        if (shaking != null) StopCoroutine(shaking);
        shaking = StartCoroutine(Shake());
        return true;
    }

    void Break(Vector3 hitPoint, Vector3 direction)
    {
        if (IsBroken) return;
        IsBroken = true;
        transform.localPosition = home;

        // O que está em cima da mesa vai junto
        foreach (Breakable item in itemsOnTop)
            if (item != null) item.Break(item.transform.position, direction);

        foreach (Rigidbody item in looseItems)
        {
            if (item == null) continue;
            item.isKinematic = false;
            item.linearVelocity = Vector3.up * Random.Range(1f, 2f) + Random.insideUnitSphere;
            item.angularVelocity = Random.insideUnitSphere * 5f;
        }

        // Cacos antigos apoiados neste objeto voltam a cair
        Bounds area = new Bounds(transform.position, Vector3.zero);
        foreach (Collider part in GetComponentsInChildren<Collider>()) area.Encapsulate(part.bounds);
        area.Expand(0.4f);
        Debris.Release(area);

        // Troca a versão inteira pela versão em pedaços
        if (brokenPrefab != null)
            Scatter(Instantiate(brokenPrefab, transform.position, transform.rotation), hitPoint, direction);

        PlayRandom(breakSounds, transform.position);
        Broken?.Invoke(this);
        Destroy(gameObject);
    }

    void Scatter(GameObject pieces, Vector3 hitPoint, Vector3 direction)
    {
        direction.y = 0f;
        direction.Normalize();

        foreach (Rigidbody piece in pieces.GetComponentsInChildren<Rigidbody>())
        {
            Vector3 away = piece.transform.position - hitPoint;
            away.y = 0f;
            away.Normalize();

            piece.maxDepenetrationVelocity = 2f;   // caco preso dentro de outro sai devagar, sem pular
            piece.linearVelocity = away * (scatter * Random.Range(0.3f, 1.1f))
                                 + direction * (scatter * Random.Range(0.1f, 0.8f))
                                 + Vector3.up * Random.Range(0.2f, 1.6f);
            piece.angularVelocity = Random.insideUnitSphere * 4f;
        }
    }

    // Tremidinha para mostrar que o golpe pegou
    IEnumerator Shake()
    {
        for (float left = 0.16f; left > 0f; left -= Time.deltaTime)
        {
            transform.localPosition = home + Random.insideUnitSphere * (0.12f * left);
            yield return null;
        }
        transform.localPosition = home;
        shaking = null;
    }

    static void PlayRandom(AudioClip[] clips, Vector3 position)
    {
        if (clips.Length > 0) AudioSource.PlayClipAtPoint(clips[Random.Range(0, clips.Length)], position);
    }
}
