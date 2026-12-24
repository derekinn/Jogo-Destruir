using UnityEngine;
using UnityEngine.UI;

// Mapa no canto da tela, no estilo do Valorant: gira junto com a câmera, então a sua frente fica sempre para cima.
public class Minimap : MonoBehaviour
{
    [Header("Opções, como no Valorant")]
    [SerializeField] bool rotate = true;                       // desligado: o mapa fica parado e só a seta gira
    [SerializeField] bool keepPlayerCentered = false;          // ligado: a seta fica no meio e o mapa anda
    [SerializeField, Range(0.5f, 3f)] float zoom = 1f;

    [Header("Desenho")]
    [SerializeField] RectTransform map;                        // planta do andar
    [SerializeField] RectTransform arrow;                      // jogador
    [SerializeField] RectTransform cone;                       // o que ele está vendo
    [SerializeField] RectTransform mark;                       // modelo da marca dos móveis
    [SerializeField] RawImage[] vitalIcons = new RawImage[0];  // na mesma ordem dos pontos vitais
    [SerializeField] Texture destroyedIcon;
    [SerializeField] RawImage bossIcon;                        // aparece quando ele chega
    [SerializeField] RawImage[] evidenceIcons = new RawImage[0];   // só enquanto o envelope está no chão
    [SerializeField] float pixelsPerMeter = 12.5f;             // escala da planta: só mude se trocar a imagem
    [SerializeField] Vector2 center = new Vector2(0f, -5f);    // lugar da empresa (X e Z) que fica no meio da imagem

    [Header("Jogo")]
    [SerializeField] Transform player;
    [SerializeField] Transform furniture;                      // pai de tudo que quebra
    [SerializeField] Breakable[] vitalPoints = new Breakable[0];
    [SerializeField] BossBrain boss;
    [SerializeField] Evidence[] evidence = new Evidence[0];

    Vector2[] vitalSpots;

    void Start()
    {
        foreach (Breakable item in furniture.GetComponentsInChildren<Breakable>())
            foreach (BoxCollider box in item.GetComponents<BoxCollider>())
                AddMark(item, box);

        vitalSpots = new Vector2[vitalPoints.Length];
        for (int i = 0; i < vitalPoints.Length; i++)
        {
            RawImage icon = vitalIcons[i];
            vitalSpots[i] = OnMap(vitalPoints[i].transform.position);
            vitalPoints[i].Broken += _ => icon.texture = destroyedIcon;
        }
    }

    // Tudo que quebra aparece no mapa, no tamanho certo. Quebrou, some.
    void AddMark(Breakable item, BoxCollider box)
    {
        RectTransform copy = Instantiate(mark, map);
        copy.anchoredPosition = OnMap(box.transform.TransformPoint(box.center));
        copy.localRotation = Quaternion.Euler(0f, 0f, -box.transform.eulerAngles.y);
        copy.sizeDelta = new Vector2(Mathf.Max(box.size.x * pixelsPerMeter, 3f), Mathf.Max(box.size.z * pixelsPerMeter, 3f));
        copy.gameObject.SetActive(true);
        item.Broken += _ => Destroy(copy.gameObject);
    }

    // Depois do Update, quando o jogador já andou e virou neste quadro
    void LateUpdate()
    {
        float yaw = player.eulerAngles.y;
        Quaternion turn = Quaternion.Euler(0f, 0f, rotate ? yaw : 0f);
        Vector2 here = turn * (OnMap(player.position) * zoom);
        Vector2 shift = keepPlayerCentered ? -here : Vector2.zero;

        map.localRotation = turn;
        map.localScale = new Vector3(zoom, zoom, 1f);
        map.anchoredPosition = shift;

        arrow.anchoredPosition = cone.anchoredPosition = here + shift;
        arrow.localRotation = cone.localRotation = Quaternion.Euler(0f, 0f, rotate ? 0f : -yaw);

        // Os ícones acompanham o mapa, mas ficam sempre em pé
        for (int i = 0; i < vitalIcons.Length; i++)
        {
            Vector2 spot = turn * (vitalSpots[i] * zoom);
            vitalIcons[i].rectTransform.anchoredPosition = spot + shift;
        }

        bossIcon.gameObject.SetActive(boss.Arrived);
        bossIcon.rectTransform.anchoredPosition = (Vector2)(turn * (OnMap(boss.transform.position) * zoom)) + shift;

        for (int i = 0; i < evidenceIcons.Length; i++)
        {
            evidenceIcons[i].gameObject.SetActive(evidence[i].OnTheFloor);
            evidenceIcons[i].rectTransform.anchoredPosition = (Vector2)(turn * (OnMap(evidence[i].transform.position) * zoom)) + shift;
        }
    }

    // Lugar na empresa, em metros -> lugar no mapa antes de girar, em pixels
    Vector2 OnMap(Vector3 place) => (new Vector2(place.x, place.z) - center) * pixelsPerMeter;
}
