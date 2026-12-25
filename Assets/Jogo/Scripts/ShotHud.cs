using UnityEngine;
using UnityEngine.UI;

// Diz na hora se o tiro valeu: o X em volta da mira e, nos melhores, uma palavra embaixo
public class ShotHud : MonoBehaviour
{
    const float MarkSeconds = 0.3f, WordSeconds = 1f;

    [SerializeField] PlayerGun gun;
    [SerializeField] GameObject mark;
    [SerializeField] Image[] lines = new Image[0];
    [SerializeField] GameObject wordBox;
    [SerializeField] Text word;
    [SerializeField] Color normal = Color.white, special = Color.yellow;
    [SerializeField] AudioClip specialSound;

    float markEnds, wordEnds;

    void OnEnable()
    {
        gun.Scored += OnScored;
        Trap.CaughtBoss += OnCaughtBoss;
    }

    void OnDisable()
    {
        gun.Scored -= OnScored;
        Trap.CaughtBoss -= OnCaughtBoss;
    }

    void Update()
    {
        mark.SetActive(Time.time < markEnds);
        mark.transform.localScale = Vector3.one * (1f + 0.5f * Mathf.Max(0f, markEnds - Time.time) / MarkSeconds);
        wordBox.SetActive(Time.time < wordEnds);
    }

    void OnScored(GoodShot shot)
    {
        if (shot == GoodShot.Head) Show("Na cabeça!");
        else if (shot == GoodShot.MidAir) Show("No ar!");
        else Mark(normal);
    }

    void OnCaughtBoss() => Show("Em cheio!");

    void Show(string text)
    {
        Mark(special);
        word.text = text;
        wordEnds = Time.time + WordSeconds;
        if (specialSound != null) AudioSource.PlayClipAtPoint(specialSound, gun.transform.position + Vector3.up * 1.6f, 0.7f);
    }

    void Mark(Color color)
    {
        markEnds = Time.time + MarkSeconds;
        foreach (Image line in lines) line.color = color;
    }
}
