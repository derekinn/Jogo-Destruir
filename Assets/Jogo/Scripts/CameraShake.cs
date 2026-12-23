using UnityEngine;

// Treme a câmera de leve a cada golpe
public class CameraShake : MonoBehaviour
{
    Vector3 home;
    float strength;

    void Awake() => home = transform.localPosition;

    public void Shake(float amount) => strength = Mathf.Max(strength, amount);

    void LateUpdate()
    {
        transform.localPosition = home + Random.insideUnitSphere * strength;
        strength = Mathf.MoveTowards(strength, 0f, 0.25f * Time.deltaTime);
    }
}
