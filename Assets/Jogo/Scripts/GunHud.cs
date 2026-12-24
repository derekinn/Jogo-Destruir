using UnityEngine;
using UnityEngine.UI;

// Balas no canto da tela, depois que o jogador acha o revólver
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
        keysText.text = gun.Reloading ? "Recarregando" : gun.IsOut ? "R recarrega • Q guarda" : "Q puxa o revólver";
    }

    void OnTaken() => hud.Say("Revólver do chefe: Q puxa e guarda, R recarrega", 6f);
    void OnFoundBullets(int amount) => hud.Say(gun.Owned ? "Mais " + amount + " balas" : "Balas? Então tem um revólver por aqui");
    void OnRanOut() => hud.Say("Acabaram as balas");
}
