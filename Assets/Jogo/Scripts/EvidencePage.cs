using UnityEngine;
using UnityEngine.UI;

// O papel de uma prova na tela. Enquanto ela não aparece, mostra onde procurar.
public class EvidencePage : MonoBehaviour
{
    [SerializeField] GameObject paper;
    [SerializeField] GameObject blank;      // vazio no papel que aparece ao achar
    [SerializeField] Text titleText, bodyText, amountText, hintText;

    public void Show(Evidence proof)
    {
        paper.SetActive(proof.Collected);
        if (blank != null)
        {
            blank.SetActive(!proof.Collected);
            hintText.text = proof.Dropped ? "O envelope já caiu.\nEle está marcado no mapa." : proof.Hint;
        }
        titleText.text = proof.Title;
        bodyText.text = proof.Text;
        amountText.text = proof.Amount;
    }
}
