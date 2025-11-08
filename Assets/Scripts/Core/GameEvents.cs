using System;
public static class GameEvents
{
    public static Action<int> OnPlayerDamaged;     // pasa nueva vida
    public static Action<int> OnEnemyKilled;       // pasa puntuación o 1
    public static Action<float> OnTimeChanged;     // time remaining
    public static Action OnWaveStarted;
    public static Action OnWaveEnded;
    public static Action<string> OnPlaySound;      // simple channel for EventQueue/AudioManager
}
