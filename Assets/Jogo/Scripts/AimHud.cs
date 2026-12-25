using UnityEngine;
using UnityEngine.UI;

// A mira. Cresce e fica dourada quando dá para pegar alguma coisa, ou quando um tiro ali derruba ou explode algo.
// Nas primeiras vezes, um texto ensina. Olhando pela alça da pistola, o ponto some.
public class AimHud : MonoBehaviour
{
    const int Lessons = 3;   // depois de fazer tantas vezes, o texto não aparece mais

    [SerializeField] PlayerGrab grab;
    [SerializeField] PlayerGun gun;
    [SerializeField] GameHud hud;
    [SerializeField] Image dot;
    [SerializeField] GameObject promptBox;
    [SerializeField] Text prompt;
    [SerializeField] Color grabColor = Color.yellow;

    Color normalColor;
    int thrown, sprung;

    void Awake() => normalColor = dot.color;

    void OnEnable()
    {
        grab.Thrown += OnThrown;
        grab.TooHeavy += OnTooHeavy;
        gun.Scored += OnScored;
    }

    void OnDisable()
    {
        grab.Thrown -= OnThrown;
        grab.TooHeavy -= OnTooHeavy;
        gun.Scored -= OnScored;
    }

    void Update()
    {
        bool trap = gun.Ahead != null, lit = trap || grab.CanGrab || grab.Holding;
        dot.gameObject.SetActive(!gun.Aiming);
        dot.color = lit ? grabColor : normalColor;
        dot.transform.localScale = Vector3.one * (lit ? 1.6f : 1f);

        promptBox.SetActive(lit && (trap ? sprung : thrown) < Lessons);
        if (lit) prompt.text = trap ? gun.Ahead.Hint : grab.Holding ? "Clique para arremessar" : "Botão direito pega";
    }

    void OnThrown() => thrown++;

    void OnScored(GoodShot shot)
    {
        if (shot == GoodShot.Trap) sprung++;
    }

    void OnTooHeavy() => hud.Say("Pesado demais para levantar", 2f);
}
