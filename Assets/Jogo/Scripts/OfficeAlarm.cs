using System.Collections;
using UnityEngine;

// Luz e sirenes do andar. A cada ponto vital que cai, a luz falha e volta mais fraca; no último, quase tudo apaga.
// No primeiro, as sirenes também tocam, e as luzes vermelhas ficam acesas até o fim.
// Luminária derrubada não acende mais, e a sala dela escurece.
public class OfficeAlarm : MonoBehaviour
{
    // A luz falhando: tempo em segundos e quanto sobra dela. O som apagao.wav segue estes mesmos tempos.
    // São no máximo duas piscadas por segundo, para não fazer mal a quem tem sensibilidade à luz.
    static readonly Vector2[] Failure =
    {
        new Vector2(0f, 1f), new Vector2(0.05f, 0.1f), new Vector2(0.25f, 0.1f),
        new Vector2(0.32f, 0.75f), new Vector2(0.45f, 0.75f), new Vector2(0.5f, 0.08f), new Vector2(0.95f, 0.08f),
        new Vector2(1.02f, 0.6f), new Vector2(1.15f, 0.6f), new Vector2(1.2f, 0.04f), new Vector2(1.8f, 0.04f),
        new Vector2(2.6f, 1f),
    };
    const float SirenStart = 1.8f;
    const float LampReach = 6f;       // até onde uma luz do teto conta para a sala estar clara
    const float Gloom = 0.7f;         // quanto da luz de base some numa sala apagada

    [SerializeField] Transform viewer;                          // o jogador

    [SerializeField] GameManager game;

    [Header("Luz do teto")]
    [SerializeField] Light[] lamps = new Light[0];
    [SerializeField] Renderer[] ceilings = new Renderer[0];     // salas que usam o material das luminárias
    [SerializeField] Material lampGlow;
    [SerializeField] float[] powerLeft = { 1f, 0.8f, 0.62f, 0.3f };   // quanto sobra de luz com 0, 1, 2 e 3 pontos vitais no chão
    [SerializeField] AudioSource failureSound;

    [Header("Sirenes")]
    [SerializeField] Light[] beacons = new Light[0];
    [SerializeField] Renderer[] domes = new Renderer[0];
    [SerializeField] Material beaconGlow;
    [SerializeField] AudioSource siren;
    [SerializeField] float sirenSeconds = 3f;                   // duas voltas do som
    [SerializeField] float beaconPower = 3f;                    // com a sirene tocando
    [SerializeField] float beaconPowerAfter = 1f;               // depois que ela para
    [SerializeField] float beaconPowerFight = 2f;               // na luta final, com o teto quase apagado

    float level = 1f;      // luz do teto agora
    float beacon;          // força das luzes vermelhas agora, 0 apagadas
    float lampPower, sirenVolume;
    float gloom;           // 0 a sala do jogador tem luz, 1 está apagada
    float[] left;          // quanto sobra de cada luz do teto, de 0 a 1
    bool someLost;
    Color lampColor, beaconColor, sky, equator, ground;

    public Material LampGlow => lampGlow;

    void Awake()
    {
        lampGlow = OwnCopy(lampGlow, ceilings);
        beaconGlow = OwnCopy(beaconGlow, domes);
        lampColor = lampGlow.GetColor("_EmissionColor");
        beaconColor = beaconGlow.GetColor("_EmissionColor");
        lampPower = lamps[0].intensity;
        left = System.Array.ConvertAll(lamps, lamp => 1f);
        sirenVolume = siren.volume;
        sky = RenderSettings.ambientSkyColor.linear;
        equator = RenderSettings.ambientEquatorColor.linear;
        ground = RenderSettings.ambientGroundColor.linear;
        Pulse(0f);
    }

    void OnEnable() => game.VitalFell += OnVitalFell;
    void OnDisable() => game.VitalFell -= OnVitalFell;

    void OnDestroy()
    {
        Destroy(lampGlow);
        Destroy(beaconGlow);
    }

    void OnVitalFell(int down)
    {
        if (down >= powerLeft.Length) return;
        StopAllCoroutines();
        siren.Stop();
        StartCoroutine(Fail(powerLeft[down]));
        if (down == 1) StartCoroutine(SoundSiren());
        else beacon = down == game.VitalsTotal ? beaconPowerFight : beaconPowerAfter;
    }

    // Uma luminária caiu: a luz dela apaga, ou enfraquece se outra ainda ajuda
    public void LoseLamp(Light lamp, float share)
    {
        int index = System.Array.IndexOf(lamps, lamp);
        left[index] = Mathf.Max(0f, left[index] - share);
        someLost = true;
        SetLight(level);
    }

    // 0 com todas as luzes em volta acesas, 1 com todas no chão. A luz do outro lado da parede não conta.
    public float DarknessAt(Vector3 feet)
    {
        if (!someLost) return 0f;
        float all = 0f, lost = 0f;
        Vector3 eyes = feet + Vector3.up * 2f;
        for (int i = 0; i < lamps.Length; i++)
        {
            Vector3 lamp = lamps[i].transform.position;
            float near = 1f - new Vector2(lamp.x - feet.x, lamp.z - feet.z).magnitude / LampReach;
            if (near <= 0f || Physics.Linecast(eyes, lamp, 1, QueryTriggerInteraction.Ignore)) continue;
            all += near;
            lost += near * (1f - left[i]);
        }
        return all > 0f ? lost / all : 0f;
    }

    void Update()
    {
        if (someLost)
        {
            gloom = Mathf.MoveTowards(gloom, DarknessAt(viewer.position), Time.deltaTime / 0.35f);
            SetAmbient();
        }
        if (beacon > 0f) Pulse(0.5f - 0.5f * Mathf.Cos(Time.time * 0.8f * 2f * Mathf.PI));
    }

    IEnumerator Fail(float power)
    {
        float before = level, end = Failure[Failure.Length - 1].x;
        failureSound.Play();
        for (float t = 0f; t < end; t += Time.deltaTime)
        {
            SetLight(Mathf.Lerp(before, power, t / end) * FailureAt(t));
            yield return null;
        }
        SetLight(power);
    }

    IEnumerator SoundSiren()
    {
        yield return new WaitForSeconds(SirenStart);
        beacon = beaconPower;
        siren.volume = sirenVolume;
        siren.Play();
        yield return new WaitForSeconds(sirenSeconds);
        beacon = beaconPowerAfter;
        while (siren.volume > 0f)
        {
            siren.volume = Mathf.MoveTowards(siren.volume, 0f, sirenVolume * Time.deltaTime / 0.4f);
            yield return null;
        }
        siren.Stop();
    }

    static float FailureAt(float time)
    {
        int next = 1;
        while (next < Failure.Length - 1 && Failure[next].x < time) next++;
        Vector2 from = Failure[next - 1], to = Failure[next];
        return Mathf.Lerp(from.y, to.y, (time - from.x) / (to.x - from.x));
    }

    void SetLight(float amount)
    {
        level = amount;
        for (int i = 0; i < lamps.Length; i++) lamps[i].intensity = lampPower * amount * left[i];
        lampGlow.SetColor("_EmissionColor", lampColor * amount);

        SetAmbient();
    }

    void SetAmbient()
    {
        float soft = Mathf.Lerp(0.3f, 1f, level) * (1f - Gloom * gloom);   // a luz do dia continua entrando pelas janelas
        RenderSettings.ambientSkyColor = (sky * soft).gamma;
        RenderSettings.ambientEquatorColor = (equator * soft).gamma;
        RenderSettings.ambientGroundColor = (ground * soft).gamma;
    }

    void Pulse(float amount)
    {
        foreach (Light light in beacons)
        {
            light.enabled = beacon > 0f;
            light.intensity = beacon * amount;
        }
        beaconGlow.SetColor("_EmissionColor", beaconColor * Mathf.Lerp(0.05f, 1f, beacon > 0f ? amount : 0f));
    }

    // Cópia do material só para esta partida: mexer no original mudaria o arquivo dele no projeto
    static Material OwnCopy(Material original, Renderer[] renderers)
    {
        Material copy = new Material(original);
        foreach (Renderer renderer in renderers)
        {
            Material[] materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
                if (materials[i] == original) materials[i] = copy;
            renderer.sharedMaterials = materials;
        }
        return copy;
    }
}
