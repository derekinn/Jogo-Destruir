using UnityEngine;

// O chefe põe este script no objeto que pega. Enquanto está na mão, o objeto segue as mãos;
// depois voa em curva até acertar o jogador ou bater em alguma coisa.
public class ThrownItem : MonoBehaviour
{
    const float Speed = 11f;          // metros por segundo
    const float Gravity = 6f;         // menor que a de verdade, para o arremesso ir quase reto
    const float Thickness = 0.15f;    // folga para não atravessar parede
    const float HitSize = 0.2f;       // o quanto ele encosta no jogador
    const float Spin = 400f;          // graus por segundo

    Breakable item;
    Vector3 middleOffset;             // do pé do objeto até o meio dele
    float halfWidth, halfHeight;

    Vector3 middle, velocity;
    PlayerHealth target;
    Collider thrower;
    int damage;
    bool flying;

    public static ThrownItem Take(Breakable item)
    {
        ThrownItem thrown = item.gameObject.AddComponent<ThrownItem>();
        Bounds area = item.PickUp();
        thrown.item = item;
        thrown.middleOffset = item.transform.InverseTransformPoint(area.center);
        thrown.halfWidth = Mathf.Min(area.extents.x, area.extents.y, area.extents.z);
        thrown.halfHeight = area.extents.y;
        return thrown;
    }

    // Ele segura perto da base, para o objeto não entrar na cabeça dele
    public void HoldIn(Vector3 hands, Quaternion rotation) =>
        MoveTo(hands + Vector3.up * Mathf.Max(0f, halfHeight - 0.1f), rotation);

    void MoveTo(Vector3 place, Quaternion rotation)
    {
        middle = place;
        transform.rotation = rotation;
        transform.position = middle - rotation * middleOffset;
    }

    public void Throw(PlayerHealth victim, Vector3 aim, int power, Collider ownBody)
    {
        target = victim;
        damage = power;
        thrower = ownBody;
        flying = true;

        // Curva que sai da mão e passa pelo ponto mirado
        Vector3 way = aim - middle;
        float time = Mathf.Max(new Vector2(way.x, way.z).magnitude / Speed, 0.2f);
        velocity = way / time + Vector3.up * (Gravity * time / 2f);
    }

    // Quebra onde está
    public void Smash(Vector3 direction) => item.Smash(middle, direction);

    void Update()
    {
        if (!flying) return;

        velocity += Vector3.down * (Gravity * Time.deltaTime);
        Vector3 direction = velocity.normalized;
        float step = velocity.magnitude * Time.deltaTime;
        bool blocked = Physics.SphereCast(middle, Thickness, direction, out RaycastHit hit, step,
                                          GameLayers.HittableMask, QueryTriggerInteraction.Ignore) && hit.collider != thrower;
        if (blocked) step = hit.distance;

        Quaternion turn = Quaternion.AngleAxis(Spin * Time.deltaTime, Vector3.Cross(Vector3.up, direction));
        MoveTo(middle + direction * step, turn * transform.rotation);

        if (target.Touches(middle, HitSize))
        {
            flying = false;
            target.TakeHit(damage);
            Smash(direction);
        }
        else if (blocked)
        {
            flying = false;
            // Um pouco para trás, senão os cacos nascem dentro da parede
            MoveTo(middle - direction * Mathf.Max(0f, halfWidth - Thickness), transform.rotation);
            Smash(direction);
        }
    }
}
