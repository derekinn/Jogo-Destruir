using UnityEngine;
using UnityEngine.UI;

// Parte da tela que só aparece com o chefe no andar: a vida do jogador e o que falta para derrubar o chefe.
public class DefenseHud : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] GameHud hud;
    [SerializeField] PlayerAttack attack;
    [SerializeField] PlayerHealth player;
    [SerializeField] BossBrain boss;
    [SerializeField] BossHealth bossHealth;

    [Header("Vida")]
    [SerializeField] GameObject lifePanel;
    [SerializeField] Text lifeText;
    [SerializeField] Image lifeBar;
    [SerializeField] Color healthy = Color.green, weak = Color.red;
    [SerializeField] RawImage hurtTint;     // bordas vermelhas
    [SerializeField] Image darkness;        // tela preta do desmaio

    [Header("Chefe")]
    [SerializeField] GameObject bossPanel;
    [SerializeField] Text bossText;
    [SerializeField] Image[] hitMarks = new Image[0];   // uma para cada golpe que falta
    [SerializeField] Image openBar;                     // tempo que a blindagem ainda fica aberta
    [SerializeField] Color markOff = Color.gray, markOn = Color.yellow;

    float lifeWidth, openWidth;
    float pain;            // 1 na hora da pancada, some aos poucos
    int shownHealth = -1;
    bool explained;

    void Awake()
    {
        lifeWidth = lifeBar.rectTransform.sizeDelta.x;
        openWidth = openBar.rectTransform.sizeDelta.x;
    }

    void OnEnable()
    {
        player.Hurt += OnHurt;
        player.Returned += OnReturned;
        attack.HitShield += OnHitShield;
    }

    void OnDisable()
    {
        player.Hurt -= OnHurt;
        player.Returned -= OnReturned;
        attack.HitShield -= OnHitShield;
    }

    void OnHurt() => pain = 1f;
    void OnReturned() => hud.Say("Você desmaiou. O que já quebrou continua quebrado", 6f);
    void OnHitShield() => hud.Say("Blindado: derrube o chefe primeiro", 2f);

    void LateUpdate()
    {
        bool playing = boss.Arrived && game.State != GameState.Won;
        lifePanel.SetActive(playing);
        bossPanel.SetActive(playing && game.State == GameState.Defending);

        if (boss.OnGuard && !explained && !hud.BossIsSpeaking)
        {
            explained = true;
            hud.Say("Acerte o chefe " + bossHealth.HitsToStun + " vezes: a blindagem só abre com ele caído", 7f);
        }

        ShowLife();
        ShowBoss();
    }

    void ShowLife()
    {
        float left = (float)player.Health / player.MaxHealth;
        if (shownHealth != player.Health)
        {
            shownHealth = player.Health;
            lifeText.text = shownHealth.ToString();
            lifeBar.color = left > 0.35f ? healthy : weak;
            SetWidth(lifeBar, lifeWidth * left);
        }

        // Um clarão só, que some devagar: com pouca vida, sobra um vermelho fraco e parado
        pain = Mathf.MoveTowards(pain, 0f, 1.4f * Time.deltaTime);
        float warning = left <= 0.35f && game.State != GameState.Won ? 0.35f : 0f;
        SetAlpha(hurtTint, Mathf.Max(pain * 0.8f, warning));
        SetAlpha(darkness, player.Darkness);
    }

    void ShowBoss()
    {
        bool down = bossHealth.IsStunned;
        bossText.text = down ? "Blindagem aberta!" : "Derrube o chefe";
        openBar.gameObject.SetActive(down);
        SetWidth(openBar, openWidth * bossHealth.StunLeft);
        for (int i = 0; i < hitMarks.Length; i++)
        {
            hitMarks[i].gameObject.SetActive(!down);
            hitMarks[i].color = i < bossHealth.HitsTaken ? markOn : markOff;
        }
    }

    static void SetWidth(Image bar, float width) =>
        bar.rectTransform.sizeDelta = new Vector2(width, bar.rectTransform.sizeDelta.y);

    static void SetAlpha(Graphic graphic, float alpha)
    {
        Color color = graphic.color;
        color.a = alpha;
        graphic.color = color;
    }
}
