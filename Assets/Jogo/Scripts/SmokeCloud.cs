using System.Collections.Generic;
using UnityEngine;

// A fumaça do extintor. Enche de uma vez, fica um tempo e some. Quem está do outro lado não enxerga através dela.
public class SmokeCloud : MonoBehaviour
{
    const float FlashSeconds = 0.09f;
    const float OpenSeconds = 0.7f, FadeSeconds = 2.5f;

    static readonly List<SmokeCloud> clouds = new List<SmokeCloud>();

    [SerializeField] GameObject flash;
    [SerializeField] Transform[] puffs = new Transform[0];
    [SerializeField] float seconds = 9f;
    [SerializeField] float reach = 1.5f;       // do meio da nuvem ao meio dos bolos de fora
    [SerializeField] float puffSize = 1.7f;

    Vector3[] places;
    float born;
    float amount;    // 0 nada, 1 cheia

    // A nuvem tapa a visão entre estes dois pontos?
    public static bool Hides(Vector3 from, Vector3 to)
    {
        foreach (SmokeCloud cloud in clouds)
        {
            Vector3 way = to - from, toCenter = cloud.transform.position - from;
            Vector3 closest = from + way * Mathf.Clamp(Vector3.Dot(toCenter, way) / Mathf.Max(way.sqrMagnitude, 0.01f), 0f, 1f);
            if (Vector3.Distance(closest, cloud.transform.position) < (cloud.reach + 0.3f) * cloud.amount) return true;
        }
        return false;
    }

    void OnEnable() => clouds.Add(this);
    void OnDisable() => clouds.Remove(this);

    // Espalha os bolos em volta do meio, sem passar das paredes, do chão nem do teto
    void Start()
    {
        born = Time.time;
        places = new Vector3[puffs.Length];
        float half = puffSize * 0.45f;
        for (int i = 0; i < puffs.Length; i++)
        {
            float height = 1f - 2f * (i + 0.5f) / puffs.Length, around = i * 2.4f, wide = Mathf.Sqrt(1f - height * height);
            Vector3 way = new Vector3(Mathf.Cos(around) * wide, height, Mathf.Sin(around) * wide);
            float room = Physics.Raycast(transform.position, way, out RaycastHit hit, reach + half, 1, QueryTriggerInteraction.Ignore)
                ? Mathf.Max(0f, hit.distance - half) : reach;
            places[i] = transform.position + way * room;
            puffs[i].rotation = Quaternion.Euler(i * 77f, i * 131f, i * 53f);
        }
        Update();
    }

    void Update()
    {
        float age = Time.time - born;
        if (age > seconds + FadeSeconds)
        {
            Destroy(gameObject);
            return;
        }
        flash.SetActive(age < FlashSeconds);

        float open = 1f - Mathf.Clamp(1f - age / OpenSeconds, 0f, 1f);
        open = 1f - (1f - open) * (1f - open);               // abre de uma vez e vai parando
        amount = open * (1f - Mathf.SmoothStep(0f, 1f, (age - seconds) / FadeSeconds));
        for (int i = 0; i < puffs.Length; i++)
        {
            float breath = 1f + 0.06f * Mathf.Sin(age * 1.3f + i);
            puffs[i].position = Vector3.Lerp(transform.position, places[i], open);
            puffs[i].localScale = Vector3.one * (puffSize * (0.8f + 0.2f * (i % 3)) * amount * breath);
            puffs[i].Rotate(new Vector3(0f, i % 2 == 0 ? 9f : -9f, 0f) * Time.deltaTime);
        }
    }
}
