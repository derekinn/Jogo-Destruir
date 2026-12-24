using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// As provas na tela: quantas já foram achadas, o papel que aparece ao pegar uma e a pasta, aberta enquanto o Tab está apertado.
public class EvidenceHud : MonoBehaviour
{
    [SerializeField] EvidenceCase evidence;
    [SerializeField] GameManager game;
    [SerializeField] GameHud hud;
    [SerializeField] BossVoice boss;
    [SerializeField] VictoryScreen ending;
    [SerializeField] Text counterText;
    [SerializeField] GameObject folder;
    [SerializeField] EvidencePage[] pages = new EvidencePage[0];   // na ordem das provas
    [SerializeField] EvidencePage newPage;
    [SerializeField] float readingTime = 9f;
    [SerializeField] int bossNoticesAt = 3;
    [SerializeField] AudioSource sounds;
    [SerializeField] AudioClip openSound, completeSound;

    InputAction open;
    float newPageEnds;

    void Awake() => open = new InputAction("Pasta", InputActionType.Button, "<Keyboard>/tab");

    void OnEnable()
    {
        open.Enable();
        evidence.Dropped += OnDropped;
        evidence.Collected += OnCollected;
    }

    void OnDisable()
    {
        open.Disable();
        evidence.Dropped -= OnDropped;
        evidence.Collected -= OnCollected;
    }

    void OnDestroy() => open.Dispose();

    void Start()
    {
        folder.SetActive(false);
        newPage.gameObject.SetActive(false);
        Count();
    }

    void Update()
    {
        bool reading = open.IsPressed();
        if (reading != folder.activeSelf)
        {
            if (reading)
            {
                RefreshPages();
                newPageEnds = 0f;
                if (openSound != null) sounds.PlayOneShot(openSound);
            }
            folder.SetActive(reading);
        }
        newPage.gameObject.SetActive(Time.time < newPageEnds && !folder.activeSelf && !ending.IsShowing);
    }

    void OnDropped(Evidence proof)
    {
        hud.Say("Caiu um envelope! Encoste nele para pegar", 4f);
        if (folder.activeSelf) RefreshPages();
    }

    void OnCollected(Evidence proof)
    {
        Count();
        if (folder.activeSelf) RefreshPages();

        newPage.Show(proof);
        newPageEnds = Time.time + readingTime;

        if (evidence.IsComplete)
        {
            if (completeSound != null) sounds.PlayOneShot(completeSound);
            hud.Say(game.State == GameState.Won ? "Pasta completa: a história vai parar no jornal"
                                                : "Pasta completa! Agora derrube o chefe com as provas na mão", 7f);
        }
        else
        {
            hud.Say(evidence.Found == 1 ? "É uma prova contra o chefe! Segure Tab para abrir a pasta"
                                        : "Prova na pasta: " + evidence.Found + " de " + evidence.Total, 5f);
            if (evidence.Found == bossNoticesAt && game.State != GameState.Won) boss.NoticeEvidence();
        }
    }

    void Count() => counterText.text = "Provas (Tab): " + evidence.Found + " de " + evidence.Total;

    void RefreshPages()
    {
        for (int i = 0; i < pages.Length; i++) pages[i].Show(evidence[i]);
    }
}
