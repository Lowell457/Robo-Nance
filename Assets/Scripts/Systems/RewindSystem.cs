using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class RewindSystem : MonoBehaviour
{
    public static RewindSystem I;
    public float maxRecordTime = 5f;
    public float recordDelta = 0.05f;

    class Frame
    {
        public Vector3 pos;
        public Vector3 vel;
        public int hp;
        public float time;
    }

    List<Frame> buffer = new List<Frame>();
    bool recording = true;
    public bool IsRewinding { get; private set; }

    PlayerController player;
    Rigidbody2D playerRb;

    void Awake() { I = this; }
    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        playerRb = player.GetComponent<Rigidbody2D>();
        StartCoroutine(RecordLoop());
    }

    IEnumerator RecordLoop()
    {
        while (true)
        {
            if (!IsRewinding)
            {
                RecordFrame();
            }
            yield return new WaitForSeconds(recordDelta);
        }
    }

    void RecordFrame()
    {
        if (player == null) return;
        buffer.Insert(0, new Frame { pos = player.transform.position, vel = playerRb.velocity, hp = player.health, time = Time.time });
        // drop old
        float limit = maxRecordTime;
        float age = 0;
        while (buffer.Count * recordDelta > limit && buffer.Count > 0) buffer.RemoveAt(buffer.Count - 1);
    }

    public void StartRewind()
    {
        if (IsRewinding || buffer.Count == 0) return;
        IsRewinding = true;
        StartCoroutine(RewindCoroutine());
    }

    public void StopRewind()
    {
        IsRewinding = false;
    }

    IEnumerator RewindCoroutine()
    {
        // disable physics while rewinding
        playerRb.isKinematic = true;
        int idx = 0;
        while (IsRewinding && idx < buffer.Count)
        {
            var f = buffer[idx];
            player.transform.position = f.pos;
            player.health = f.hp;
            GameEvents.OnPlayerDamaged?.Invoke(player.health);
            idx++;
            yield return new WaitForSeconds(recordDelta);
        }
        playerRb.isKinematic = false;
        IsRewinding = false;
    }
}
