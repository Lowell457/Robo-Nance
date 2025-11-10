using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager I { get; private set; }
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI infoText;

    private Coroutine infoCoroutine;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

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
        if (infoCoroutine != null) StopCoroutine(infoCoroutine);
        infoText.text = s;
        infoText.gameObject.SetActive(true);
    }

    public void HideInfo()
    {
        infoText.text = "";
        infoText.gameObject.SetActive(false);
    }

    public void ShowInfoTemp(string s, float duration)
    {
        if (infoCoroutine != null) StopCoroutine(infoCoroutine);
        infoCoroutine = StartCoroutine(ShowTempRoutine(s, duration));
    }

    private IEnumerator ShowTempRoutine(string s, float duration)
    {
        infoText.gameObject.SetActive(true);
        infoText.text = s;
        yield return new WaitForSeconds(duration);
        HideInfo();
    }
}