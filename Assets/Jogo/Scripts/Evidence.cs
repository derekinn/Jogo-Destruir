using System;
using UnityEngine;

// Uma prova contra o chefe. Fica desligada dentro de um móvel, cai num envelope e some quando o jogador encosta.
[RequireComponent(typeof(Collider))]
public class Evidence : MonoBehaviour
{
    [SerializeField] string title, amount, hint;
    [SerializeField, TextArea] string text;
    [SerializeField] Breakable[] hidingPlaces = new Breakable[0];   // uma é sorteada a cada partida
    [SerializeField] AudioClip sound;

    Breakable hidingPlace;

    public string Title => title;
    public string Text => text;
    public string Amount => amount;     // o valor, em destaque no papel
    public string Hint => hint;         // onde procurar
    public bool Dropped { get; private set; }     // já saiu do móvel
    public bool Collected { get; private set; }   // está na pasta
    public bool OnTheFloor => Dropped && !Collected;

    public event Action<Evidence> Found;

    public void Hide() => hidingPlace = hidingPlaces[UnityEngine.Random.Range(0, hidingPlaces.Length)];
    public bool IsInside(Breakable item) => !Dropped && item == hidingPlace;

    // Cai um pouco para o lado do jogador, longe da parede
    public void Drop(Vector3 place, Vector3 player)
    {
        Vector3 toPlayer = Vector3.ProjectOnPlane(player - place, Vector3.up);
        place += Vector3.ClampMagnitude(toPlayer, 0.45f);
        transform.position = new Vector3(place.x, 1.3f, place.z);
        Dropped = true;
        gameObject.SetActive(true);
    }

    void Update() => transform.Rotate(0f, 110f * Time.deltaTime, 0f);

    void OnTriggerEnter(Collider other)
    {
        if (Collected || !other.TryGetComponent(out PlayerAttack _)) return;

        Collected = true;
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position);
        gameObject.SetActive(false);
        Found?.Invoke(this);
    }
}
