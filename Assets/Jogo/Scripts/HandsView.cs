using UnityEngine;

// Mostra as mãos ou a ferramenta na frente da câmera e anima os golpes.
public class HandsView : MonoBehaviour
{
    [SerializeField] PlayerAttack attack;
    [SerializeField] CharacterController body;
    [SerializeField] Transform rightHand, leftHand;
    [SerializeField] Transform extinguisher, sledgehammer;

    // Onde o punho direito chega no soco. O esquerdo usa o espelho disso.
    static readonly Vector3 PunchPosition = new Vector3(0.035f, -0.065f, 0.72f);
    static readonly Vector3 PunchAngles = new Vector3(-21f, -9f, -17f);

    // Na investida, os dois punhos vão à frente do rosto
    static readonly Vector3 RamPosition = new Vector3(0.085f, -0.085f, 0.46f);
    static readonly Vector3 RamAngles = new Vector3(-52f, -34f, 22f);

    // A marreta gira a partir do ombro, senão os braços entram na frente da câmera
    static readonly Vector3 Shoulder = new Vector3(0.15f, -0.55f, 0f);

    Pose rightHome, leftHome, extinguisherHome, sledgehammerHome;
    float swing = 1f;         // 0 = começo do golpe, 1 = parado
    float duration = 0.35f;
    bool useLeft;
    float walk;

    bool gunOut;              // o revólver tem a mão dele: aqui some tudo
    bool carrying;            // com um objeto nas mãos
    Vector3 grip;             // onde a mão direita segura; a esquerda é o espelho
    float grab;               // 0 = mãos no lugar, 1 = segurando
    float push = 1f;          // 0 = soltou agora, 1 = acabou o arremesso
    float ram;                // 1 = na investida

    void Awake()
    {
        rightHome = LocalPose(rightHand);
        leftHome = LocalPose(leftHand);
        extinguisherHome = LocalPose(extinguisher);
        sledgehammerHome = LocalPose(sledgehammer);
    }

    void OnEnable()
    {
        attack.Swung += OnSwung;
        attack.ToolChanged += Show;
        Show(attack.Current);
    }

    void OnDisable()
    {
        attack.Swung -= OnSwung;
        attack.ToolChanged -= Show;
    }

    void Show(Tool tool)
    {
        bool busy = carrying || push < 1f || ram > 0f;   // a ferramenta some enquanto as mãos estão ocupadas
        bool showTool = !busy && !attack.GunOut;
        rightHand.gameObject.SetActive(busy || showTool && tool == Tool.Hands);
        leftHand.gameObject.SetActive(busy || showTool && tool == Tool.Hands);
        extinguisher.gameObject.SetActive(showTool && tool == Tool.Extinguisher);
        sledgehammer.gameObject.SetActive(showTool && tool == Tool.Sledgehammer);
        swing = 1f;
    }

    public void Carry(Vector3 rightGrip)
    {
        grip = rightGrip;
        grab = 0f;
        push = 1f;
        carrying = true;
        Show(attack.Current);
    }

    // Soltou: as mãos vão para a frente e a ferramenta volta
    public void Release()
    {
        carrying = false;
        push = 0f;
    }

    void OnSwung(Tool tool)
    {
        swing = 0f;
        duration = tool == Tool.Hands ? 0.35f : tool == Tool.Extinguisher ? 0.5f : 0.65f;
        useLeft = !useLeft;
    }

    void Update()
    {
        if (gunOut != attack.GunOut)
        {
            gunOut = attack.GunOut;
            Show(attack.Current);
        }
        swing = Mathf.MoveTowards(swing, 1f, Time.deltaTime / duration);
        float hit = Mathf.Sin(Mathf.Sqrt(swing) * Mathf.PI);   // vai rápido e volta devagar

        float before = ram;
        ram = Mathf.MoveTowards(ram, attack.Charging ? 1f : 0f, Time.deltaTime / 0.15f);
        if ((before > 0f) != (ram > 0f)) Show(attack.Current);

        if (ram > 0f)
        {
            push = 1f;   // arremessou e saiu correndo
            Ram(rightHand, rightHome, 1f);
            Ram(leftHand, leftHome, -1f);
        }
        else if (carrying || push < 1f) HoldItem();
        else
        {
            Punch(rightHand, rightHome, useLeft ? 0f : hit, 1f);
            Punch(leftHand, leftHome, useLeft ? hit : 0f, -1f);
        }

        extinguisher.localPosition = extinguisherHome.position + new Vector3(-0.08f, 0.09f, 0.3f) * hit;
        extinguisher.localRotation = extinguisherHome.rotation * Quaternion.Euler(-8f * hit, 0f, 0f);

        Quaternion chop = Quaternion.Euler(36f * hit, -10f * hit, 0f);
        sledgehammer.localPosition = Shoulder + chop * (sledgehammerHome.position - Shoulder) + new Vector3(0f, 0.12f, 0.1f) * hit;
        sledgehammer.localRotation = chop * sledgehammerHome.rotation;

        // Balanço ao andar e uma respirada quando parado
        float speed = new Vector2(body.velocity.x, body.velocity.z).magnitude;
        walk += Time.deltaTime * (1.8f + 2.2f * speed);
        float size = 0.004f + 0.0028f * speed;
        transform.localPosition = new Vector3(Mathf.Cos(walk * 0.5f) * size, Mathf.Sin(walk) * size, 0f);
    }

    void HoldItem()
    {
        grab = Mathf.MoveTowards(grab, 1f, Time.deltaTime / 0.15f);
        Vector3 place = Vector3.Lerp(rightHome.position, grip, grab);
        if (!carrying)
        {
            push = Mathf.MoveTowards(push, 1f, Time.deltaTime / 0.3f);
            place += new Vector3(0f, 0.08f, 0.25f) * Mathf.Sin(push * Mathf.PI);
            if (push == 1f) Show(attack.Current);
        }
        rightHand.localPosition = place;
        leftHand.localPosition = new Vector3(-place.x, place.y, place.z);
        rightHand.localRotation = rightHome.rotation;
        leftHand.localRotation = leftHome.rotation;
    }

    void Ram(Transform hand, Pose home, float side)
    {
        Vector3 position = new Vector3(RamPosition.x * side, RamPosition.y, RamPosition.z);
        position += new Vector3(0f, 0.012f, 0.03f) * (Mathf.Sin(Time.time * 22f) * side);   // o embalo da corrida
        hand.localPosition = Vector3.Lerp(home.position, position, ram);
        hand.localRotation = Quaternion.Slerp(home.rotation, Quaternion.Euler(RamAngles.x, RamAngles.y * side, RamAngles.z * side), ram);
    }

    static void Punch(Transform hand, Pose home, float amount, float side)
    {
        Vector3 position = new Vector3(PunchPosition.x * side, PunchPosition.y, PunchPosition.z);
        Quaternion rotation = Quaternion.Euler(PunchAngles.x, PunchAngles.y * side, PunchAngles.z * side);
        hand.localPosition = Vector3.LerpUnclamped(home.position, position, amount);
        hand.localRotation = Quaternion.SlerpUnclamped(home.rotation, rotation, amount);
    }

    static Pose LocalPose(Transform t) => new Pose(t.localPosition, t.localRotation);
}
