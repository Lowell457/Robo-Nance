using System;
public static class GameEvents
{
    public static Action<int> OnPlayerDamaged;   
    public static Action<int> OnEnemyKilled;      
    public static Action<float> OnTimeChanged;    
    public static Action OnWaveStarted;
    public static Action OnWaveEnded;
    public static Action<string> OnPlaySound;   
}
