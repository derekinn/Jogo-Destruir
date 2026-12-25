using UnityEngine;

// Treme a câmera de leve a cada golpe, abre a visão na investida, aproxima na mira da pistola e cai quando o jogador desmaia
public class CameraShake : MonoBehaviour
{
    const float WiderView = 14f;      // graus a mais na investida
    const float CloserView = 0.62f;   // quanto sobra do ângulo olhando pela alça

    Camera lens;
    Vector3 home;
    float homeView, strength, wide, close;

    void Awake()
    {
        lens = GetComponent<Camera>();
        home = transform.localPosition;
        homeView = lens.fieldOfView;
    }

    public float Drop { get; set; }   // quanto ela desceu, em metros
    public float Rush { get; set; }   // 1 na investida, 0 no resto do tempo

    public bool Aiming { get; set; }

    public void Shake(float amount) => strength = Mathf.Max(strength, amount);

    void LateUpdate()
    {
        transform.localPosition = home + Vector3.down * Drop + Random.insideUnitSphere * strength;
        strength = Mathf.MoveTowards(strength, 0f, 0.25f * Time.deltaTime);
        wide = Mathf.MoveTowards(wide, Rush, 5f * Time.deltaTime);
        close = Mathf.MoveTowards(close, Aiming ? 1f : 0f, Time.deltaTime / 0.16f);
        lens.fieldOfView = (homeView + WiderView * wide) * Mathf.Lerp(1f, CloserView, Mathf.SmoothStep(0f, 1f, close));
    }
}
