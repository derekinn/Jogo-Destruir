using System.Collections;
using UnityEngine;

// As falas do chefe. A voz se ouve igual no andar inteiro: quem está longe também precisa saber que ele vem aí.
public class BossVoice : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] GameHud hud;
    [SerializeField] AudioSource mouth;
    [SerializeField] AudioClip threat, plea, complaint, dismissal, suspicion;
    [SerializeField] BossBrain brain;
    [SerializeField] float threatDelay = 5.3f;   // espera a sirene terminar

    [Header("Pancadas")]
    [SerializeField] BossHealth health;
    [SerializeField] AudioClip[] hurtSounds = new AudioClip[0];
    [SerializeField] AudioClip fallSound;

    bool complained;

    void OnEnable()
    {
        game.VitalFell += OnVitalFell;
        game.StateChanged += OnStateChanged;
        health.Hurt += OnHurt;
        health.StunChanged += OnStunChanged;
    }

    void OnDisable()
    {
        game.VitalFell -= OnVitalFell;
        game.StateChanged -= OnStateChanged;
        health.Hurt -= OnHurt;
        health.StunChanged -= OnStunChanged;
    }

    void OnVitalFell(int down)
    {
        StopAllCoroutines();   // o segundo ponto caiu antes da ameaça: ela não faz mais sentido
        if (down == 1) StartCoroutine(Threaten());
    }

    void OnStateChanged(GameState state)
    {
        if (state != GameState.Won) return;
        StopAllCoroutines();
        mouth.Stop();
        PlayHere(fallSound);
    }

    void OnHurt()
    {
        if (hurtSounds.Length > 0) PlayHere(hurtSounds[Random.Range(0, hurtSounds.Length)]);
    }

    void OnStunChanged(bool down)
    {
        if (!down) return;
        PlayHere(fallSound);
        if (complained) return;
        complained = true;
        StartCoroutine(Complain());
    }

    // Só no primeiro tombo, já no chão
    IEnumerator Complain()
    {
        yield return new WaitForSeconds(1.1f);
        Speak("CHEFE", "Você sabe quanto isso custa?", complaint);
    }

    void PlayHere(AudioClip sound)
    {
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position + Vector3.up);
    }

    IEnumerator Threaten()
    {
        yield return new WaitForSeconds(threatDelay);
        Speak("CHEFE, NO ALTO-FALANTE", "Isso vai sair do seu salário!", threat);
    }

    // Ao sair do elevador
    public void Plead() => Speak("CHEFE", "Tá bom, a gente conversa sobre o aumento!\nSó não encosta no último!", plea);

    // Quando a luta final começa
    public void Dismiss() => Speak("CHEFE", "Agora é pessoal.\nEstá demitido!", dismissal);

    // O jogador já achou metade das provas. Não interrompe outra fala.
    public void NoticeEvidence()
    {
        if (!hud.BossIsSpeaking)
            Speak(brain.Arrived ? "CHEFE" : "CHEFE, NO ALTO-FALANTE", "Quem está mexendo nos meus papéis?", suspicion);
    }

    void Speak(string speaker, string words, AudioClip voice)
    {
        mouth.Stop();
        mouth.clip = voice;
        mouth.Play();
        hud.BossSays(speaker, words, voice.length);
    }
}
