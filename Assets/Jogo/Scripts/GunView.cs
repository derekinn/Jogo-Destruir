using System.Collections.Generic;
using UnityEngine;

// A pistola na mão: sobe ao puxar, o ferrolho recua a cada tiro e trava atrás quando acaba o pente,
// e na recarga o pente vazio cai e a outra mão traz um cheio. Mirando, vem para o meio da tela, com a alça e a massa alinhadas. Também faz o clarão, as cápsulas e os furos na parede.
public class GunView : MonoBehaviour
{
    const int MaxHoles = 30;
    const float FlashSeconds = 0.05f;
    const float SlideTravel = 0.045f;    // quanto o ferrolho recua, em metros
    const float Lag = 14f, MaxLag = 7f;  // a arma é pesada: ao virar, ela chega um pouco depois

    // Os momentos da recarga, de 0 a 1. O som da recarga segue os mesmos.
    const float DropAt = 0.12f, BringAt = 0.3f, SeatAt = 0.6f, PullAt = 0.68f, CloseAt = 0.8f;

    // Mirando: o alto da alça e o da massa caem bem no meio da tela, onde a bala bate
    static readonly Vector3 AimPlace = new Vector3(0f, -0.1107f, 0.4f);
    static readonly Quaternion AimTurn = Quaternion.Euler(0.45f, 0f, 0f);

    static readonly Vector3 MagazineWay = new Vector3(0f, -0.34f, -0.085f);   // por onde o pente sai do cabo
    static readonly Vector3 Window = new Vector3(0.016f, 0.097f, 0.058f);     // por onde sai a cápsula

    [SerializeField] PlayerGun gun;
    [SerializeField] PlayerAttack attack;
    [SerializeField] Transform model, slide, magazine, loadingHand;
    [SerializeField] GameObject flash;      // clarão na boca do cano, com a luz dele
    [SerializeField] GameObject hole;       // modelos desligados na cena, copiados a cada uso
    [SerializeField] GunScrap spentCase, emptyMagazine;

    readonly Queue<GameObject> holes = new Queue<GameObject>();
    Pose home;
    Quaternion late;     // para onde a arma ainda aponta quando a câmera vira
    float raised;        // 0 guardada, 1 na mão
    float aimed;         // 0 ao lado, 1 na frente do olho
    float kick;          // 1 na hora do tiro, some aos poucos
    float recoiling;     // 1 com o ferrolho atrás, some depressa
    float flashEnds;
    bool dropped;        // o pente vazio já caiu nesta recarga

    void Awake()
    {
        home = new Pose(model.localPosition, model.localRotation);
        late = transform.rotation;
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
        kick = Mathf.MoveTowards(kick, 0f, Time.deltaTime / 0.36f);
        recoiling = Mathf.MoveTowards(recoiling, 0f, Time.deltaTime / 0.12f);
        aimed = Mathf.MoveTowards(aimed, gun.Aiming ? 1f : 0f, Time.deltaTime / 0.16f);
        if (flash.activeSelf && Time.time >= flashEnds) flash.SetActive(false);

        late = Quaternion.Slerp(late, transform.rotation, Mathf.Min(1f, Lag * Time.deltaTime));
        late = Quaternion.RotateTowards(transform.rotation, late, MaxLag);

        model.gameObject.SetActive(raised > 0f);
        if (raised == 0f) return;

        float reload = gun.ReloadProgress;
        MoveSlide(reload);
        MoveMagazine(reload);

        float turn = Part(reload, 0f, 0.14f) * (1f - Part(reload, 0.84f, 1f));
        float knock = Pulse(reload, SeatAt, 0.09f) - Pulse(reload, CloseAt, 0.08f);   // o pente entra, o ferrolho fecha
        float recoil = kick * kick;
        float low = (1f - raised) * (1f - raised);
        float aim = Mathf.SmoothStep(0f, 1f, aimed);
        Quaternion sway = Quaternion.Slerp(Quaternion.Inverse(transform.rotation) * late, Quaternion.identity, 0.85f * aim);
        Vector3 place = Vector3.Lerp(home.position, AimPlace - transform.localPosition, aim);   // o balanço do passo não tira a alça do olho
        model.localPosition = place + new Vector3(0f, -0.45f, -0.05f) * low
                            + new Vector3(0f, 0.035f, -0.1f) * recoil + new Vector3(-0.02f, 0.115f + 0.012f * knock, 0.07f) * turn;
        model.localRotation = sway * Quaternion.Slerp(home.rotation, AimTurn, aim)
                            * Quaternion.Euler(45f * low - Mathf.Lerp(26f, 12f, aim) * recoil - 12f * turn - 3f * knock, -16f * turn, -30f * turn - 4f * recoil);
    }

    // Atrás a cada tiro, travado atrás com o pente vazio; na recarga, solta e fecha com o pente novo
    void MoveSlide(float reload)
    {
        float back = recoiling;
        if (gun.Loaded == 0 && reload < CloseAt) back = 1f;
        else if (reload > 0f && reload < CloseAt) back = Part(reload, PullAt, CloseAt - 0.02f);
        slide.localPosition = Vector3.back * (SlideTravel * back);
    }

    void MoveMagazine(float reload)
    {
        if (reload == 0f) dropped = false;
        else if (reload >= DropAt && !dropped)
        {
            dropped = true;
            Throw(emptyMagazine, magazine.position, model.TransformDirection(MagazineWay) * 3f, new Vector3(120f, 0f, 60f));
        }

        magazine.gameObject.SetActive(reload < DropAt || reload >= BringAt);
        float away = reload < BringAt ? 0f : 1f - Part(reload, BringAt, SeatAt);
        magazine.localPosition = MagazineWay * away;
        loadingHand.gameObject.SetActive(reload >= BringAt && reload < CloseAt);
        loadingHand.localPosition = MagazineWay * (away + Part(reload, SeatAt + 0.03f, CloseAt));
    }

    // O quanto já andou entre dois momentos, de 0 a 1, com começo e fim suaves
    static float Part(float now, float from, float to) => Mathf.SmoothStep(0f, 1f, (now - from) / (to - from));

    static float Pulse(float now, float from, float length) => Mathf.Sin(Mathf.Clamp((now - from) / length, 0f, 1f) * Mathf.PI);

    void Throw(GunScrap original, Vector3 place, Vector3 speed, Vector3 turn)
    {
        GunScrap copy = Instantiate(original, place, model.rotation);
        copy.gameObject.SetActive(true);
        copy.Throw(speed, turn);
    }

    void OnFired()
    {
        kick = recoiling = 1f;
        flashEnds = Time.time + FlashSeconds;
        flash.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        flash.SetActive(true);

        Vector3 speed = model.right * Random.Range(1.3f, 1.9f) + model.up * Random.Range(1.6f, 2.2f) - model.forward * 0.4f;
        Throw(spentCase, model.TransformPoint(Window), speed, new Vector3(Random.Range(500f, 900f), 300f, 0f));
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
