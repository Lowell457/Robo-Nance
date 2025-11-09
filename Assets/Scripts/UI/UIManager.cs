using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager I { get; private set; }
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI infoText;

    void Start()
    {
        if (GameManager.I != null)
        {
            UpdateHealth(GameManager.I.rewindSystem != null && GameManager.I.rewindSystem.GetComponent<RewindSystem>() != null
                ? FindObjectOfType<PlayerController>().health
                : 100);
            UpdateScore(GameManager.I.enemiesKilled);
            UpdateTime(GameManager.I.timeLeft);
        }
    }


    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    void OnEnable()
    {
        GameEvents.OnPlayerDamaged += UpdateHealth;
        GameEvents.OnEnemyKilled += UpdateScore;
        GameEvents.OnTimeChanged += UpdateTime;
    }

    void OnDisable()
    {
        GameEvents.OnPlayerDamaged -= UpdateHealth;
        GameEvents.OnEnemyKilled -= UpdateScore;
        GameEvents.OnTimeChanged -= UpdateTime;
    }

    public void UpdateHealth(int hp) => healthText.text = $"HP: {hp}";
    void UpdateScore(int score) => scoreText.text = $"Score: {score}";
    void UpdateTime(float t) => timeText.text = $"Time: {Mathf.CeilToInt(t)}s";

    public void ShowInfo(string s)
    {
        infoText.text = s;
    }
}
