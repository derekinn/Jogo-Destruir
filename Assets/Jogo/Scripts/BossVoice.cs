using System.Collections;
using UnityEngine;

// As falas do chefe. A voz se ouve igual no andar inteiro: quem está longe também precisa saber que ele vem aí.
public class BossVoice : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] GameHud hud;
    [SerializeField] AudioSource mouth;
    [SerializeField] AudioClip threat, plea;
    [SerializeField] float threatDelay = 5.3f;   // espera a sirene terminar

    void OnEnable()
    {
        game.VitalFell += OnVitalFell;
        game.StateChanged += OnStateChanged;
    }

    void OnDisable()
    {
        game.VitalFell -= OnVitalFell;
        game.StateChanged -= OnStateChanged;
    }

    void OnVitalFell(int down)
    {
        StopAllCoroutines();   // o segundo ponto caiu antes da ameaça: ela não faz mais sentido
        if (down == 1) StartCoroutine(Threaten());
    }

    void OnStateChanged(GameState state)
    {
        if (state == GameState.Won) mouth.Stop();
    }

    IEnumerator Threaten()
    {
        yield return new WaitForSeconds(threatDelay);
        Speak("CHEFE, NO ALTO-FALANTE", "Isso vai sair do seu salário!", threat);
    }

    // Ao sair do elevador
    public void Plead() => Speak("CHEFE", "Tá bom, a gente conversa sobre o aumento!\nSó não encosta no último!", plea);

    void Speak(string speaker, string words, AudioClip voice)
    {
        mouth.Stop();
        mouth.clip = voice;
        mouth.Play();
        hud.BossSays(speaker, words, voice.length);
    }
}
