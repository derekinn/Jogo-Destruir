using UnityEngine;
using UnityEngine.UI;

// A mira. Cresce e fica dourada quando dá para pegar alguma coisa, e ensina o arremesso nas primeiras vezes.
public class AimHud : MonoBehaviour
{
    const int Lessons = 3;   // depois de tantos arremessos, o texto não aparece mais

    [SerializeField] PlayerGrab grab;
    [SerializeField] GameHud hud;
    [SerializeField] Image dot;
    [SerializeField] GameObject promptBox;
    [SerializeField] Text prompt;
    [SerializeField] Color grabColor = Color.yellow;

    Color normalColor;
    int thrown;

    void Awake() => normalColor = dot.color;

    void OnEnable()
    {
        grab.Thrown += OnThrown;
        grab.TooHeavy += OnTooHeavy;
    }

    void OnDisable()
    {
        grab.Thrown -= OnThrown;
        grab.TooHeavy -= OnTooHeavy;
    }

    void Update()
    {
        bool lit = grab.CanGrab || grab.Holding;
        dot.color = lit ? grabColor : normalColor;
        dot.transform.localScale = Vector3.one * (lit ? 1.6f : 1f);

        promptBox.SetActive(lit && thrown < Lessons);
        if (lit) prompt.text = grab.Holding ? "Clique para arremessar" : "Botão direito pega";
    }

    void OnThrown() => thrown++;
    void OnTooHeavy() => hud.Say("Pesado demais para levantar", 2f);
}
