using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GameEvent { public abstract IEnumerator Execute(); }

public class PlaySoundEvent : GameEvent
{
    string id; public PlaySoundEvent(string id) { this.id = id; }
    public override IEnumerator Execute()
    {
        GameEvents.OnPlaySound?.Invoke(id);
        yield return null;
    }
}

public class EventQueue : MonoBehaviour
{
    Queue<GameEvent> q = new Queue<GameEvent>();
    bool busy = false;
    public static EventQueue I;

    void Awake() { I = this; }

    public void Enqueue(GameEvent e)
    {
        q.Enqueue(e);
        if (!busy) StartCoroutine(Process());
    }

    IEnumerator Process()
    {
        busy = true;
        while (q.Count > 0)
        {
            var e = q.Dequeue();
            yield return StartCoroutine(e.Execute());
        }
        busy = false;
    }
}
