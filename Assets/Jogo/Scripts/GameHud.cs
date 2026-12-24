using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Prejuízo, pontos vitais, avisos e falas do chefe. Segurar o R recomeça; depois da vitória, basta apertar.
public class GameHud : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] PlayerAttack player;
    [SerializeField] int promisedRaise = 500;   // aumento prometido, em R$ por mês

    [Header("Tela")]
    [SerializeField] Text damageText;
    [SerializeField] Text raiseText;
    [SerializeField] Text vitalsText;
    [SerializeField] Text remainingText;
    [SerializeField] GameObject hint;
    [SerializeField] GameObject messageBox;
    [SerializeField] Text messageText;

    [Header("Fala do chefe")]
    [SerializeField] GameObject speech;
    [SerializeField] Text speakerText, speechText;

    const float RestartHold = 1.5f;   // segundos segurando o R, que também recarrega o revólver
    static readonly CultureInfo Brazil = new CultureInfo("pt-BR");
    InputAction restart;
    float restartHeld;
    float pop;           // pulinho do número
    float messageEnds;
    string words;        // fala inteira; na tela, as letras vão aparecendo
    float speechStarts, speechEnds, lettersPerSecond;

    public bool BossIsSpeaking => speech.activeSelf;
    public int PromisedRaise => promisedRaise;

    void Awake() => restart = new InputAction("Recomeçar", InputActionType.Button, "<Keyboard>/r");

    void OnEnable()
    {
        restart.Enable();
        game.ItemBroken += OnItemBroken;
        game.VitalFell += OnVitalFell;
        game.StateChanged += OnStateChanged;
        player.ToolChanged += OnToolChanged;
        player.Blocked += OnBlocked;
    }

    void OnDisable()
    {
        restart.Disable();
        game.ItemBroken -= OnItemBroken;
        game.VitalFell -= OnVitalFell;
        game.StateChanged -= OnStateChanged;
        player.ToolChanged -= OnToolChanged;
        player.Blocked -= OnBlocked;
    }

    void OnDestroy() => restart.Dispose();

    void Start()
    {
        Refresh();
        Say("Destrua os três pontos vitais: servidor, gerador e cofre", 8f);
    }

    void Update()
    {
        float before = restartHeld;
        restartHeld = restart.IsPressed() ? restartHeld + Time.deltaTime : 0f;
        if (before < 0.4f && restartHeld >= 0.4f && game.State != GameState.Won) Say("Continue segurando R para recomeçar", 1.2f);
        if (restartHeld >= RestartHold || game.State == GameState.Won && restart.WasPressedThisFrame())
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (messageBox.activeSelf && Time.time >= messageEnds) messageBox.SetActive(false);

        if (speech.activeSelf)
        {
            int letters = Mathf.FloorToInt((Time.time - speechStarts) * lettersPerSecond);
            speechText.text = words.Substring(0, Mathf.Clamp(letters, 0, words.Length));
            if (Time.time >= speechEnds) speech.SetActive(false);
        }

        // O número dá um pulinho a cada objeto quebrado
        pop = Mathf.MoveTowards(pop, 0f, 4f * Time.deltaTime);
        damageText.transform.localScale = Vector3.one * (1f + 0.12f * pop);
    }

    // Mostra um aviso por alguns segundos
    public void Say(string message, float seconds = 3.5f)
    {
        messageText.text = message;
        messageBox.SetActive(true);
        messageEnds = Time.time + seconds;
    }

    // Fala do chefe, com o rosto dele. As letras aparecem no ritmo da voz.
    public void BossSays(string speaker, string line, float voiceSeconds)
    {
        messageBox.SetActive(false);
        speakerText.text = speaker;
        speechText.text = "";
        words = line;
        speechStarts = Time.time;
        speechEnds = Time.time + voiceSeconds + 2f;
        lettersPerSecond = line.Length / (0.8f * voiceSeconds);
        speech.SetActive(true);
    }

    void OnItemBroken(Breakable item)
    {
        hint.SetActive(false);
        pop = 1f;
        Refresh();
        if (game.Remaining == 0) Say("Não sobrou nada em pé. " + raiseText.text, 10f);
    }

    void OnVitalFell(int down)
    {
        Refresh();
        int left = game.VitalsTotal - down;
        if (left > 0) Say(left == 1 ? "Só falta um ponto vital!" : "Ponto vital destruído. Faltam " + left, 5f);
    }

    void OnStateChanged(GameState state)
    {
        if (state != GameState.Won) return;

        messageBox.SetActive(false);
        speech.SetActive(false);
    }

    void OnToolChanged(Tool tool) =>
        Say(tool == Tool.Extinguisher ? "Extintor na mão: agora dá para quebrar vidro"
                                      : "Marreta na mão: grade e porta de aço não seguram mais");

    void OnBlocked(Tool needed) =>
        Say(needed == Tool.Extinguisher ? "Isso só quebra com o extintor" : "Isso só quebra com a marreta", 2f);

    void Refresh()
    {
        damageText.text = "Prejuízo: R$ " + game.Damage.ToString("N0", Brazil);
        raiseText.text = Compare(game.Damage, promisedRaise);
        vitalsText.text = "Pontos vitais: " + game.VitalsDown + " de " + game.VitalsTotal;
        remainingText.text = game.Remaining == 0 ? "Não sobrou nada"
                           : game.Remaining == 1 ? "1 objeto inteiro"
                           : game.Remaining + " objetos inteiros";
    }

    // Por quanto tempo esse prejuízo pagaria o aumento
    public static string Compare(int damage, int raise)
    {
        int months = damage / raise;
        if (months < 1) return "Seu aumento: R$ " + raise + " por mês. Negado.";
        if (months == 1) return "Pagava seu aumento por 1 mês";
        if (months < 24) return "Pagava seu aumento por " + months + " meses";
        return "Pagava seu aumento por " + months / 12 + " anos";
    }
}
