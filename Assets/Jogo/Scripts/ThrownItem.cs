using System;
using System.Collections.Generic;
using UnityEngine;

// Vai no objeto que o chefe ou o jogador pega. Enquanto está na mão, o objeto segue as mãos;
// depois voa em curva até acertar alguém ou bater em alguma coisa. Um tiro quebra o que é do chefe, na mão dele ou no ar.
public class ThrownItem : MonoBehaviour
{
    const float BossSpeed = 11f;      // metros por segundo
    const float Gravity = 6f;         // menor que a de verdade, para o arremesso ir quase reto
    const float Thickness = 0.15f;    // folga para não atravessar parede
    const float HitSize = 0.2f;       // o quanto ele encosta no jogador
    const float Spin = 400f;          // graus por segundo
    const float BelowAim = 0.14f;     // o jogador segura com o topo do objeto logo abaixo da mira
    const float FromFace = 0.45f;     // da câmera até a parte de trás do objeto
    const float EasyShot = 0.12f;     // folga para o tiro no ar: ele vem depressa

    static readonly List<ThrownItem> fromBoss = new List<ThrownItem>();

    Breakable item;
    Vector3 middleOffset;             // do pé do objeto até o meio dele
    Vector3 half;                     // metade da largura, da altura e da profundidade
    Pose before, inHands;             // de onde o jogador tirou e onde ele segura

    Vector3 middle, velocity;
    PlayerHealth target;              // só no arremesso do chefe
    Collider thrower;
    int damage;
    Action<RaycastHit, Vector3> whenHit;   // só no arremesso do jogador
    bool flying;

    public static ThrownItem Take(Breakable item)
    {
        item.PickUp();
        BoxCollider[] boxes = item.GetComponents<BoxCollider>();
        Bounds size = new Bounds(boxes[0].center, boxes[0].size);
        foreach (BoxCollider box in boxes) size.Encapsulate(new Bounds(box.center, box.size));

        ThrownItem thrown = item.gameObject.AddComponent<ThrownItem>();
        thrown.item = item;
        thrown.middleOffset = size.center;
        thrown.half = size.extents;
        return thrown;
    }

    void OnDisable() => fromBoss.Remove(this);

    // O primeiro objeto do chefe que a bala acha até esta distância, ou null
    public static ThrownItem InTheWay(Vector3 from, Vector3 way, float distance)
    {
        ThrownItem first = null;
        foreach (ThrownItem thrown in fromBoss)
        {
            float along = Vector3.Dot(thrown.middle - from, way);
            float size = Mathf.Min(0.5f, Mathf.Max(thrown.half.x, thrown.half.y, thrown.half.z)) + EasyShot;
            if (along <= 0f || along >= distance || Vector3.Distance(from + way * along, thrown.middle) > size) continue;
            first = thrown;
            distance = along;
        }
        return first;
    }

    // O chefe pega: daqui em diante, dá para acertar com um tiro
    public static ThrownItem TakeForBoss(Breakable item)
    {
        ThrownItem thrown = Take(item);
        thrown.middle = item.transform.TransformPoint(thrown.middleOffset);
        fromBoss.Add(thrown);
        return thrown;
    }

    // O chefe segura perto da base, para o objeto não entrar na cabeça dele
    public void HoldIn(Vector3 hands, Quaternion rotation) =>
        MoveTo(hands + Vector3.up * Mathf.Max(0f, half.y - 0.1f), rotation);

    // O jogador segura na frente da câmera. Devolve onde fica a mão direita; a esquerda é o espelho.
    public Vector3 AttachTo(Transform hands)
    {
        transform.SetParent(hands, true);
        before = new Pose(transform.localPosition, transform.localRotation);
        Vector3 place = new Vector3(0f, -BelowAim - half.y, FromFace + half.z);
        inHands = new Pose(place - middleOffset, Quaternion.identity);
        return new Vector3(half.x + 0.03f, -BelowAim - Mathf.Min(half.y, 0.12f), place.z);
    }

    // 0 no lugar de onde saiu, 1 nas mãos
    public void Hold(float amount)
    {
        transform.localPosition = Vector3.Lerp(before.position, inHands.position, amount);
        transform.localRotation = Quaternion.Slerp(before.rotation, inHands.rotation, amount);
    }

    void MoveTo(Vector3 place, Quaternion rotation)
    {
        middle = place;
        transform.rotation = rotation;
        transform.position = middle - rotation * middleOffset;
    }

    // Arremesso do chefe: machuca o jogador
    public void Throw(PlayerHealth victim, Vector3 aim, int power, Collider ownBody)
    {
        target = victim;
        damage = power;
        thrower = ownBody;
        Launch(aim, BossSpeed);
    }

    // Arremesso do jogador: quem chama decide o que acontece com o que foi acertado
    public void Throw(Vector3 eyes, Vector3 aim, float speed, Action<RaycastHit, Vector3> onHit)
    {
        whenHit = onHit;

        // Perto de uma parede ou de um móvel, o objeto está dentro dele: sai de onde ainda cabe
        Vector3 way = transform.TransformPoint(middleOffset) - eyes;
        float room = Physics.SphereCast(eyes, Thickness, way.normalized, out RaycastHit hit, way.magnitude,
                                        GameLayers.HittableMask, QueryTriggerInteraction.Ignore)
            ? Mathf.Max(0f, hit.distance - 0.02f) : way.magnitude;
        MoveTo(eyes + way.normalized * room, transform.rotation);
        Launch(aim, speed);
    }

    // Curva que sai da mão e passa pelo ponto mirado
    void Launch(Vector3 aim, float speed)
    {
        flying = true;
        Vector3 way = aim - middle;
        float time = Mathf.Max(new Vector2(way.x, way.z).magnitude / speed, 0.2f);
        velocity = way / time + Vector3.up * (Gravity * time / 2f);
    }

    // Quebra onde está
    public void Smash(Vector3 direction) => item.Smash(transform.TransformPoint(middleOffset), direction);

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

        if (target != null && target.Touches(middle, HitSize))
        {
            flying = false;
            target.TakeHit(damage);
            Smash(direction);
        }
        else if (blocked)
        {
            flying = false;
            // Um pouco para trás, senão os cacos nascem dentro da parede
            MoveTo(middle - direction * Mathf.Max(0f, Mathf.Min(half.x, half.y, half.z) - Thickness), transform.rotation);
            whenHit?.Invoke(hit, direction);
            Smash(direction);
        }
    }
}
