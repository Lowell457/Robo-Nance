using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public float timeBetweenWaves = 10f;
    public int waves = 5;
    public int enemiesPerWave = 10;
    public string enemyType = "melee";

    IEnemyFactory factory;

    void Start()
    {
        factory = EnemyFactory.I;
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        for (int w = 0; w < waves; w++)
        {
            Debug.Log($"Starting wave {w + 1}");
            for (int i = 0; i < enemiesPerWave; i++)
            {
                var sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
                factory.CreateEnemy(enemyType, sp.position);
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitForSeconds(timeBetweenWaves);
        }

        Debug.Log("All waves completed!");
    }
}
