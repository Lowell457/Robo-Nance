public abstract class GameState
{
    protected GameStateMachine machine;
    protected GameManager gm;
    public GameState(GameStateMachine m, GameManager g) { machine = m; gm = g; }
    public virtual void Enter() { }
    public virtual void Tick() { }
    public virtual void Exit() { }
}

public class GameStateMachine
{
    public GameState Current { get; private set; }
    public void ChangeState(GameState next)
    {
        Current?.Exit();
        Current = next;
        Current?.Enter();
    }
    public void Tick() => Current?.Tick();
}

public class MainMenuState : GameState
{
    public MainMenuState(GameStateMachine m, GameManager g) : base(m, g) { }
    public override void Enter() 
    { 
        UIManager.I.ShowInfo("Press Enter to Start"); 
    }
    public override void Tick() 
    { 
        if (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Return)) 
        {
            machine.ChangeState(new PlayingState(machine, gm));
        }
    }
}

public class PlayingState : GameState
{
    public PlayingState(GameStateMachine m, GameManager g) : base(m, g) { }
    public override void Enter() 
    { 
        UIManager.I.ShowInfo("Good luck!"); 
    }

    public override void Tick()
    {
        if (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Escape))
        {
            machine.ChangeState(new PausedState(machine, gm));
            return;
        }
    }
}

public class PausedState : GameState
{
    public PausedState(GameStateMachine m, GameManager g) : base(m, g) { }
    public override void Enter() 
    { 
        UnityEngine.Time.timeScale = 0f; 
        UIManager.I.ShowInfo("Paused - Press ESC to Resume"); 
    }

    public override void Tick()
    {
        if (UnityEngine.Input.GetKey(UnityEngine.KeyCode.Escape))
        {
            machine.ChangeState(new PlayingState(machine, gm));
        }
    }

    public override void Exit()
    { 
        UnityEngine.Time.timeScale = 1f; 
    }
}

public class GameOverState : GameState
{
    private bool win;
    public GameOverState(GameStateMachine m, GameManager g, bool win) : base(m, g) { this.win = win; }
    public override void Enter()
    {
        UIManager.I.ShowInfo(win ? $"You win! Score: {gm.enemiesKilled}" : $"You died! Score: {gm.enemiesKilled}");
    }

    public override void Tick()
    {
        if (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Return))
        {
            gm.RestartGame();
        }
    }

}
