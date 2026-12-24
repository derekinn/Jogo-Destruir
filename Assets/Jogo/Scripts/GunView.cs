using System.Collections.Generic;
using UnityEngine;

// O revólver na mão: sobe ao puxar, dá o coice, vira para recarregar. Também faz o clarão e os furos na parede.
public class GunView : MonoBehaviour
{
    const int MaxHoles = 30;
    const float FlashSeconds = 0.05f;

    [SerializeField] PlayerGun gun;
    [SerializeField] PlayerAttack attack;
    [SerializeField] Transform model;
    [SerializeField] GameObject flash;      // clarão na boca do cano, com a luz dele
    [SerializeField] GameObject hole;       // modelo do furo, desligado na cena

    readonly Queue<GameObject> holes = new Queue<GameObject>();
    Pose home;
    float raised;        // 0 guardado, 1 na mão
    float kick;          // 1 na hora do tiro, some aos poucos
    float flashEnds;

    void Awake()
    {
        home = new Pose(model.localPosition, model.localRotation);
        model.gameObject.SetActive(false);
        flash.SetActive(false);
    }

    void OnEnable()
    {
        gun.Fired += OnFired;
        gun.Hit += OnHit;
    }

    void OnDisable()
    {
        gun.Fired -= OnFired;
        gun.Hit -= OnHit;
    }

    void Update()
    {
        raised = Mathf.MoveTowards(raised, gun.IsOut && !attack.HandsFull && !attack.Charging ? 1f : 0f, Time.deltaTime / 0.18f);
        kick = Mathf.MoveTowards(kick, 0f, Time.deltaTime / 0.28f);
        if (flash.activeSelf && Time.time >= flashEnds) flash.SetActive(false);

        model.gameObject.SetActive(raised > 0f);
        if (raised == 0f) return;

        float turn = Mathf.Sin(Mathf.Sqrt(gun.ReloadProgress) * Mathf.PI);   // vira logo e volta devagar
        float recoil = kick * kick;
        model.localPosition = home.position + new Vector3(0f, -0.45f, -0.05f) * (1f - raised)
                            + new Vector3(0f, 0.03f, -0.09f) * recoil + new Vector3(-0.05f, -0.02f, -0.04f) * turn;
        model.localRotation = home.rotation * Quaternion.Euler(40f * (1f - raised) - 22f * recoil - 30f * turn, 0f, 38f * turn);
    }

    void OnFired()
    {
        kick = 1f;
        flashEnds = Time.time + FlashSeconds;
        flash.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        flash.SetActive(true);
    }

    // Só em parede e porta: o que quebra já mostra o tiro, e no chefe não fica marca
    void OnHit(RaycastHit hit)
    {
        if (hit.collider.GetComponentInParent<Breakable>() != null || hit.collider.GetComponentInParent<BossHealth>() != null) return;

        while (holes.Count >= MaxHoles) Destroy(holes.Dequeue());
        GameObject copy = Instantiate(hole, hit.point + hit.normal * 0.002f, Quaternion.LookRotation(hit.normal));
        copy.transform.SetParent(hit.collider.transform, true);   // acompanha a porta quando ela abre
        copy.SetActive(true);
        holes.Enqueue(copy);
    }
}
