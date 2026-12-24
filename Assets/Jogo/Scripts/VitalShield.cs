using UnityEngine;

// Blindagem do último ponto vital: a caixa de vidro sobe do chão quando ele é trancado
// e desce enquanto o chefe estiver caído.
public class VitalShield : MonoBehaviour
{
    [SerializeField] Breakable vital;
    [SerializeField] Transform cage;
    [SerializeField] float height = 2f;
    [SerializeField] float seconds = 0.6f;
    [SerializeField] AudioClip closeSound, openSound;

    float raised;   // 0 embaixo do chão, 1 fechada
    bool closed;

    void Awake() => Place();

    void Update()
    {
        bool wanted = vital != null && vital.Locked;
        if (wanted != closed)
        {
            closed = wanted;
            AudioClip sound = closed ? closeSound : openSound;
            if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position + Vector3.up);
        }

        float target = closed ? 1f : 0f;
        if (raised == target) return;
        raised = Mathf.MoveTowards(raised, target, Time.deltaTime / seconds);
        Place();
    }

    void Place()
    {
        cage.gameObject.SetActive(raised > 0f);
        cage.localPosition = Vector3.down * ((height + 0.05f) * (1f - raised));
    }
}
