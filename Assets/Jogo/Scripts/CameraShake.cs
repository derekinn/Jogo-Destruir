using UnityEngine;

// Treme a câmera de leve a cada golpe e a derruba quando o jogador desmaia
public class CameraShake : MonoBehaviour
{
    Vector3 home;
    float strength;

    void Awake() => home = transform.localPosition;

    public float Drop { get; set; }   // quanto ela desceu, em metros

    public void Shake(float amount) => strength = Mathf.Max(strength, amount);

    void LateUpdate()
    {
        transform.localPosition = home + Vector3.down * Drop + Random.insideUnitSphere * strength;
        strength = Mathf.MoveTowards(strength, 0f, 0.25f * Time.deltaTime);
    }
}
