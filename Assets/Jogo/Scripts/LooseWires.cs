using UnityEngine;

// Os fios que ficam no teto quando a luminária cai: soltam faíscas, cada vez mais espaçadas
public class LooseWires : MonoBehaviour
{
    const float SparkSeconds = 0.07f;

    [SerializeField] GameObject spark;
    [SerializeField] AudioClip buzz;

    float next, off, pause = 0.6f;

    void OnEnable()
    {
        spark.SetActive(false);
        next = Time.time + 0.1f;
    }

    void Update()
    {
        if (spark.activeSelf && Time.time >= off) spark.SetActive(false);
        if (Time.time < next || pause > 12f) return;

        spark.transform.localRotation = Quaternion.Euler(Random.Range(0f, 360f), Random.Range(0f, 360f), 0f);
        spark.SetActive(true);
        off = Time.time + SparkSeconds;
        next = Time.time + pause;
        pause *= 1.7f;
        if (buzz != null) AudioSource.PlayClipAtPoint(buzz, spark.transform.position, 0.5f);
    }
}
