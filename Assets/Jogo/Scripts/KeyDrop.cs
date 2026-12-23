using System;
using UnityEngine;

// A chave do almoxarifado cai da terceira mesa ou escrivaninha quebrada, seja qual for.
public class KeyDrop : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] GameHud hud;
    [SerializeField] GameObject key;                        // começa desligada na cena
    [SerializeField] Breakable[] desks = new Breakable[0];
    [SerializeField] int dropOn = 3;

    int broken;

    void OnEnable() => game.ItemBroken += OnItemBroken;
    void OnDisable() => game.ItemBroken -= OnItemBroken;

    void OnItemBroken(Breakable item)
    {
        if (Array.IndexOf(desks, item) < 0) return;
        broken++;
        if (broken != dropOn) return;

        key.transform.position = item.transform.position + Vector3.up;
        key.SetActive(true);
        hud.Say("Caiu uma chave! É a do almoxarifado", 5f);
    }
}
