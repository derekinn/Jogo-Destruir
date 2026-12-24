using System;
using System.Collections;
using UnityEngine;

// Vida do jogador. Só o chefe tira, e ela não volta sozinha.
// Quando acaba, ele desmaia e volta para a recepção. O que já quebrou continua quebrado.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] PlayerController controller;
    [SerializeField] PlayerAttack attack;
    [SerializeField] CharacterController body;
    [SerializeField] CameraShake view;
    [SerializeField] int maxHealth = 100;

    [Header("Som")]
    [SerializeField] AudioClip[] hurtSounds = new AudioClip[0];
    [SerializeField] AudioClip fallSound;

    public int Health { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDown { get; private set; }     // desmaiado: o chefe para de atacar
    public float Darkness { get; private set; }  // 0 vê tudo, 1 tela preta
    public Vector3 Chest => transform.position + Vector3.up * 1.2f;

    public event Action Hurt, Fell, Returned;

    Vector3 startPlace;
    Quaternion startTurn;

    void Awake()
    {
        Health = maxHealth;
        startPlace = transform.position;
        startTurn = transform.rotation;
    }

    void OnEnable() => game.StateChanged += OnStateChanged;
    void OnDisable() => game.StateChanged -= OnStateChanged;

    // A luta final começa sempre de igual para igual
    void OnStateChanged(GameState state)
    {
        if (state == GameState.Fighting) Health = maxHealth;
    }

    public void TakeHit(int damage)
    {
        if (IsDown || (game.State != GameState.Defending && game.State != GameState.Fighting)) return;

        Health = Mathf.Max(0, Health - damage);
        view.Shake(0.12f);
        Hurt?.Invoke();
        if (Health > 0)
        {
            if (hurtSounds.Length > 0)
                AudioSource.PlayClipAtPoint(hurtSounds[UnityEngine.Random.Range(0, hurtSounds.Length)], view.transform.position);
            return;
        }

        IsDown = true;
        if (fallSound != null) AudioSource.PlayClipAtPoint(fallSound, view.transform.position);
        Fell?.Invoke();
        StartCoroutine(Faint());
    }

    IEnumerator Faint()
    {
        controller.Frozen = attack.Frozen = true;
        for (float t = 0f; t < 1.2f; t += Time.deltaTime)
        {
            view.Drop = Mathf.Lerp(0f, 1.2f, t / 0.6f);      // cai no chão
            Darkness = Mathf.Clamp((t - 0.4f) / 0.7f, 0f, 1f);
            yield return null;
        }
        yield return new WaitForSeconds(1.2f);

        view.Drop = 0f;
        controller.PlaceAt(startPlace, startTurn);
        controller.Frozen = attack.Frozen = false;
        Health = maxHealth;
        IsDown = false;
        Returned?.Invoke();
        while (Darkness > 0f)
        {
            Darkness = Mathf.MoveTowards(Darkness, 0f, Time.deltaTime / 0.8f);
            yield return null;
        }
    }

    // O corpo dele encosta em algo deste tamanho, neste ponto?
    public bool Touches(Vector3 point, float radius)
    {
        Vector3 offset = point - transform.position;
        offset.y -= Mathf.Clamp(offset.y, body.radius, body.height - body.radius);
        return offset.magnitude < body.radius + radius;
    }
}
