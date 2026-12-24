using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

// Fim do jogo: o chefe cai, o pedido de aumento aparece na tela e leva o carimbo de aprovado.
// Com todas as provas na pasta, o final é outro: a história sai no jornal e o chefe perde o emprego.
public class VictoryScreen : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] GameHud hud;
    [SerializeField] CameraShake view;
    [SerializeField] GameObject paper;
    [SerializeField] Text requestText, damageText, raiseText, evidenceText;
    [SerializeField] RawImage stamp;

    [Header("Final com todas as provas")]
    [SerializeField] EvidenceCase evidence;
    [SerializeField] GameObject newspaper;
    [SerializeField] Text newspaperDamageText;
    [SerializeField] RawImage newspaperStamp;

    [Header("Ritmo")]
    [SerializeField] AudioClip paperSound, stampSound;
    [SerializeField] float fallDelay = 1.9f;    // dá tempo de ver o chefe cair
    [SerializeField] float stampDelay = 1.3f;   // e de ler o pedido antes do carimbo
    [SerializeField] float secondsOnScreen = 14f;

    static readonly CultureInfo Brazil = new CultureInfo("pt-BR");

    public bool IsShowing => paper.activeSelf || newspaper.activeSelf;

    void OnEnable()
    {
        game.StateChanged += OnStateChanged;
        evidence.Collected += OnEvidenceCollected;
    }

    void OnDisable()
    {
        game.StateChanged -= OnStateChanged;
        evidence.Collected -= OnEvidenceCollected;
    }

    void Start() => HidePapers();

    void OnStateChanged(GameState state)
    {
        if (state == GameState.Won) StartCoroutine(Show());
    }

    // A última prova também vale depois da vitória
    void OnEvidenceCollected(Evidence proof)
    {
        if (game.State != GameState.Won || !evidence.IsComplete) return;
        StopAllCoroutines();
        HidePapers();
        StartCoroutine(Show());
    }

    void HidePapers()
    {
        paper.SetActive(false);
        newspaper.SetActive(false);
    }

    IEnumerator Show()
    {
        yield return new WaitForSeconds(fallDelay);
        bool exposed = evidence.IsComplete;
        GameObject page = exposed ? newspaper : paper;
        RawImage ink = exposed ? newspaperStamp : stamp;
        requestText.text = "Valor pedido: R$ " + hud.PromisedRaise.ToString("N0", Brazil) + " por mês";
        damageText.text = "Prejuízo até a aprovação: R$ " + game.Damage.ToString("N0", Brazil);
        raiseText.text = GameHud.Compare(game.Damage, hud.PromisedRaise);
        evidenceText.text = "Provas: " + evidence.Found + " de " + evidence.Total;
        newspaperDamageText.text = "Prejuízo do escritório: R$ " + game.Damage.ToString("N0", Brazil);
        ink.gameObject.SetActive(false);
        page.SetActive(true);
        Play(paperSound);

        yield return new WaitForSeconds(stampDelay);
        ink.gameObject.SetActive(true);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.14f)
        {
            Press(ink, t);
            yield return null;
        }
        Press(ink, 1f);
        Play(stampSound);
        view.Shake(0.09f);

        yield return new WaitForSeconds(secondsOnScreen);
        page.SetActive(false);   // dá para continuar quebrando
    }

    // De longe até o papel: 0 no ar, 1 carimbado
    static void Press(RawImage stamp, float amount)
    {
        stamp.transform.localScale = Vector3.one * Mathf.Lerp(2.4f, 1f, amount * amount);
        Color color = stamp.color;
        color.a = amount;
        stamp.color = color;
    }

    void Play(AudioClip sound)
    {
        if (sound != null) AudioSource.PlayClipAtPoint(sound, view.transform.position);
    }
}
