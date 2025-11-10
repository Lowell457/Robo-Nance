using UnityEngine;
using System.Collections.Generic;
public class EnemyPool : MonoBehaviour
{
    public static EnemyPool I;
    public Enemy enemyPrefab;
    Queue<Enemy> pool = new Queue<Enemy>();
    public int initial = 20;

    void Awake()
    {
        I = this;
        for (int i = 0; i < initial; i++) Create();
    }
    Enemy Create()
    {
        var go = Instantiate(enemyPrefab, transform);
        go.gameObject.SetActive(false);
        var e = go.GetComponent<Enemy>();
        pool.Enqueue(e);
        return e;
    }

    public Enemy Spawn(Vector2 pos)
    {
        if (pool.Count == 0) Create();
        var e = pool.Dequeue();
        e.transform.position = pos;
        e.gameObject.SetActive(true);
        e.Init();
        return e;
    }

    public void Despawn(Enemy e)
    {
        e.gameObject.SetActive(false);
        pool.Enqueue(e);
    }
}

