using UnityEngine;
using UnityEngine.UI;

// A barra de raiva, o convite para a investida e os riscos de velocidade durante a corrida
public class RageHud : MonoBehaviour
{
    [SerializeField] PlayerRage rage;
    [SerializeField] GameHud hud;
    [SerializeField] Image bar;
    [SerializeField] GameObject keyText;     // só com a barra cheia
    [SerializeField] RawImage speedLines;
    [SerializeField] Color filling = Color.red, full = Color.yellow;

    float width;
    bool explained;

    void Awake() => width = bar.rectTransform.sizeDelta.x;

    void OnEnable()
    {
        rage.Filled += OnFilled;
        rage.NotYet += OnNotYet;
        rage.NoRoom += OnNoRoom;
    }

    void OnDisable()
    {
        rage.Filled -= OnFilled;
        rage.NotYet -= OnNotYet;
        rage.NoRoom -= OnNoRoom;
    }

    void Update()
    {
        keyText.SetActive(rage.Ready);
        bar.rectTransform.sizeDelta = new Vector2(width * rage.Level, bar.rectTransform.sizeDelta.y);
        bar.color = rage.Ready ? Color.Lerp(filling, full, 0.5f + 0.5f * Mathf.Sin(Time.time * 6f)) : filling;   // pulsa devagar

        Color lines = speedLines.color;
        lines.a = Mathf.MoveTowards(lines.a, rage.Charging ? 0.55f : 0f, 4f * Time.deltaTime);
        speedLines.color = lines;
    }

    // A primeira vez ensina; depois, o som e a barra bastam
    void OnFilled()
    {
        if (explained) return;
        explained = true;
        hud.Say("Raiva cheia: aperte Espaço e atravesse o que vier pela frente", 7f);
    }

    void OnNotYet() => hud.Say("A raiva enche quebrando coisas", 2f);
    void OnNoRoom() => hud.Say("Sem espaço para correr", 2f);
}
