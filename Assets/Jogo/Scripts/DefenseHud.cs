using UnityEngine;
using UnityEngine.UI;

// Parte da tela que só aparece com o chefe no andar: a vida do jogador, o que falta para derrubar o chefe
// e, na luta final, a vida dele.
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
    [SerializeField] GameObject bossBarBack;
    [SerializeField] Image bossBar;                     // na defesa, o tempo de blindagem aberta; na luta, a vida dele
    [SerializeField] Color markOff = Color.gray, markOn = Color.yellow, openColor = Color.yellow, bossColor = Color.red;

    float lifeWidth, bossWidth;
    float bossLife;        // a barra dele enche no começo da luta e desce aos poucos a cada golpe
    float pain;            // 1 na hora da pancada, some aos poucos
    int shownHealth = -1;
    bool explainedGuard, explainedFight;

    void Awake()
    {
        lifeWidth = lifeBar.rectTransform.sizeDelta.x;
        bossWidth = bossBar.rectTransform.sizeDelta.x;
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
    void OnReturned() => hud.Say(game.State == GameState.Fighting ? "Você desmaiou, e o chefe recuperou a vida dele"
                                                                 : "Você desmaiou. O que já quebrou continua quebrado", 6f);
    void OnHitShield() => hud.Say("Blindado: derrube o chefe primeiro", 2f);

    void LateUpdate()
    {
        bool playing = boss.Arrived && game.State != GameState.Won;
        lifePanel.SetActive(playing);
        bossPanel.SetActive(playing);

        if (boss.OnGuard && game.State == GameState.Defending && !explainedGuard && !hud.BossIsSpeaking)
        {
            explainedGuard = true;
            hud.Say("Acerte o chefe " + bossHealth.HitsToStun + " vezes: a blindagem só abre com ele caído", 7f);
        }
        if (game.State == GameState.Fighting && bossHealth.Ready && !explainedFight && !hud.BossIsSpeaking)
        {
            explainedFight = true;
            hud.Say("Derrote o chefe: agora os seus golpes tiram a vida dele", 6f);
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
        bool fighting = game.State == GameState.Fighting, down = bossHealth.IsStunned;
        bossText.text = fighting ? "Vida do chefe" : down ? "Blindagem aberta!" : "Derrube o chefe";
        if (fighting) bossLife = Mathf.MoveTowards(bossLife, (float)bossHealth.Health / bossHealth.MaxHealth, Time.deltaTime);
        bossBarBack.SetActive(fighting);
        bossBar.gameObject.SetActive(fighting || down);
        bossBar.color = fighting ? bossColor : openColor;
        SetWidth(bossBar, bossWidth * (fighting ? bossLife : bossHealth.StunLeft));
        for (int i = 0; i < hitMarks.Length; i++)
        {
            hitMarks[i].gameObject.SetActive(!down && !fighting);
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
