using UnityEngine;

// Onde o chefe fica para defender um ponto vital. Dá para arrastar na cena.
public class GuardPost : MonoBehaviour
{
    [SerializeField] Breakable vital;
    [SerializeField] Breakable door;       // porta da sala
    [SerializeField] Transform doorSpot;   // no corredor, na distância do soco

    public Breakable Vital => vital;
    public Breakable Door => door;         // vira null quando a porta quebra
    public Vector3 DoorSpot => doorSpot.position;
}
