using UnityEngine;
using UnityEngine.UI;

// Balas no canto da tela, depois que o jogador acha a pistola
public class GunHud : MonoBehaviour
{
    [SerializeField] PlayerGun gun;
    [SerializeField] GameHud hud;
    [SerializeField] GameObject panel;
    [SerializeField] Text bulletsText, keysText;
    [SerializeField] Color normal = Color.white, low = Color.red;

    void OnEnable()
    {
        gun.Taken += OnTaken;
        gun.FoundBullets += OnFoundBullets;
        gun.RanOut += OnRanOut;
    }

    void OnDisable()
    {
        gun.Taken -= OnTaken;
        gun.FoundBullets -= OnFoundBullets;
        gun.RanOut -= OnRanOut;
    }

    void Update()
    {
        panel.SetActive(gun.Owned);
        if (!gun.Owned) return;

        bulletsText.text = gun.Loaded + " / " + gun.Spare;
        bulletsText.color = gun.Loaded == 0 ? low : normal;
        keysText.text = gun.Reloading ? "Recarregando" : gun.IsOut ? "Direito mira • R recarrega • Q guarda" : "Q puxa a pistola";
    }

    void OnTaken() => hud.Say("Desert Eagle do chefe: botão direito mira, R recarrega, Q guarda", 6f);
    void OnFoundBullets(int amount) => hud.Say(gun.Owned ? "Mais " + amount + " balas" : "Balas? Então tem uma pistola por aqui");
    void OnRanOut() => hud.Say("Acabaram as balas");
}
