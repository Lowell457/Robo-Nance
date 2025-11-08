using UnityEngine;
using System.Collections.Generic;

public class BulletPool : MonoBehaviour
{
    public static BulletPool I { get; private set; }
    public GameObject bulletPrefab;
    public int initial = 50;
    Queue<Bullet> pool = new Queue<Bullet>();

    void Awake()
    {
        I = this;
        for (int i = 0; i < initial; i++) CreateBullet();
    }

    Bullet CreateBullet()
    {
        var go = Instantiate(bulletPrefab, transform);
        var b = go.GetComponent<Bullet>();
        go.SetActive(false);
        pool.Enqueue(b);
        return b;
    }

    public Bullet Spawn()
    {
        if (pool.Count == 0) CreateBullet();
        var b = pool.Dequeue();
        b.gameObject.SetActive(true);
        return b;
    }

    public void Despawn(Bullet b)
    {
        b.gameObject.SetActive(false);
        pool.Enqueue(b);
    }
}
