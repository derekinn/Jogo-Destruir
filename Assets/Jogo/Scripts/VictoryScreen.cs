using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

// Fim do jogo: o chefe cai, o pedido de aumento aparece na tela e leva o carimbo de aprovado.
public class VictoryScreen : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] GameHud hud;
    [SerializeField] CameraShake view;
    [SerializeField] GameObject paper;
    [SerializeField] Text requestText, damageText, raiseText;
    [SerializeField] RawImage stamp;
    [SerializeField] AudioClip paperSound, stampSound;
    [SerializeField] float fallDelay = 1.9f;    // dá tempo de ver o chefe cair
    [SerializeField] float stampDelay = 1.3f;   // e de ler o pedido antes do carimbo
    [SerializeField] float secondsOnScreen = 14f;

    static readonly CultureInfo Brazil = new CultureInfo("pt-BR");

    void OnEnable() => game.StateChanged += OnStateChanged;
    void OnDisable() => game.StateChanged -= OnStateChanged;
    void Start() => paper.SetActive(false);

    void OnStateChanged(GameState state)
    {
        if (state == GameState.Won) StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        yield return new WaitForSeconds(fallDelay);
        requestText.text = "Valor pedido: R$ " + hud.PromisedRaise.ToString("N0", Brazil) + " por mês";
        damageText.text = "Prejuízo até a aprovação: R$ " + game.Damage.ToString("N0", Brazil);
        raiseText.text = GameHud.Compare(game.Damage, hud.PromisedRaise);
        stamp.gameObject.SetActive(false);
        paper.SetActive(true);
        Play(paperSound);

        yield return new WaitForSeconds(stampDelay);
        stamp.gameObject.SetActive(true);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.14f)
        {
            PressStamp(t);
            yield return null;
        }
        PressStamp(1f);
        Play(stampSound);
        view.Shake(0.09f);

        yield return new WaitForSeconds(secondsOnScreen);
        paper.SetActive(false);   // dá para continuar quebrando
    }

    // De longe até o papel: 0 no ar, 1 carimbado
    void PressStamp(float amount)
    {
        stamp.transform.localScale = Vector3.one * Mathf.Lerp(2.4f, 1f, amount * amount);
        Color ink = stamp.color;
        ink.a = amount;
        stamp.color = ink;
    }

    void Play(AudioClip sound)
    {
        if (sound != null) AudioSource.PlayClipAtPoint(sound, view.transform.position);
    }
}
