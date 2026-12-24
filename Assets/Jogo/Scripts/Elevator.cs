using System.Collections;
using UnityEngine;

// Elevador do fim do corredor: as duas folhas correm para dentro da parede.
public class Elevator : MonoBehaviour
{
    [SerializeField] Transform leftLeaf, rightLeaf;
    [SerializeField] Transform exit;             // primeiro lugar do corredor em que o chefe pisa
    [SerializeField] float slide = 0.68f;        // quanto cada folha anda, em metros
    [SerializeField] float seconds = 1.1f;

    public Vector3 Exit => exit.position;

    Vector3 leftClosed, rightClosed;
    float opened;   // 0 fechado, 1 aberto

    void Awake()
    {
        leftClosed = leftLeaf.localPosition;
        rightClosed = rightLeaf.localPosition;
    }

    public IEnumerator Open() => Move(1f);
    public IEnumerator Close() => Move(0f);

    IEnumerator Move(float target)
    {
        while (opened != target)
        {
            opened = Mathf.MoveTowards(opened, target, Time.deltaTime / seconds);
            float amount = opened * opened * (3f - 2f * opened);   // arranca e para devagar
            leftLeaf.localPosition = leftClosed + Vector3.back * (slide * amount);
            rightLeaf.localPosition = rightClosed + Vector3.forward * (slide * amount);
            yield return null;
        }
    }
}
