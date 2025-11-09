using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    public int enemiesKilled { get; private set; }
    public float gameTime = 60f; // total time to survive
    public float timeLeft;
    public bool IsRewinding => rewindSystem != null && rewindSystem.IsRewinding;

    [Header("Refs")]
    public RewindSystem rewindSystem;

    public GameStateMachine stateMachine;

    public WaveSpawner waveSpawner;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this; DontDestroyOnLoad(gameObject);
        timeLeft = gameTime;
    }

    void Start()
    {
        stateMachine = new GameStateMachine();
        stateMachine.ChangeState(new MainMenuState(stateMachine, this));
    }

    void Update()
    {
        stateMachine.Tick();

        if (stateMachine.Current is PlayingState)
        {
            if (!IsRewinding)
            {
                timeLeft -= Time.deltaTime;
                GameEvents.OnTimeChanged?.Invoke(timeLeft);
                if (timeLeft <= 0f) Win();
            }
        }
    }

    public void AddScore(int n = 1)
    {
        enemiesKilled += n;
        GameEvents.OnEnemyKilled?.Invoke(enemiesKilled);
    }

    public void PlayerDamaged(int newHealth)
    {
        GameEvents.OnPlayerDamaged?.Invoke(newHealth);
        if (newHealth <= 0) Lose();
    }

    public void Win()
    {
        stateMachine.ChangeState(new GameOverState(stateMachine, this, true));
    }

    public void Lose()
    {
        stateMachine.ChangeState(new GameOverState(stateMachine, this, false));
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

}
