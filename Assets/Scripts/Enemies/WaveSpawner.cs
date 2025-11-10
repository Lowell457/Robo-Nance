using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public float timeBetweenWaves = 7f;
    public int waves = 5;
    public int enemiesPerWave = 10;

    public MonoBehaviour[] biomeFactoryObjects;
    IEnemyFactory[] biomeFactories;

    int currentBiomeIndex = 0;
    float biomeTimer = 0f;
    public float biomeDuration = 30f;

    void Awake()
    {
        biomeFactories = new IEnemyFactory[biomeFactoryObjects.Length];
        for (int i = 0; i < biomeFactoryObjects.Length; i++)
        {
            biomeFactories[i] = biomeFactoryObjects[i] as IEnemyFactory;
            if (biomeFactories[i] == null)
                Debug.LogError($"{biomeFactoryObjects[i].name} no implementa IEnemyFactory");
        }
    }

    void Start()
    {
        StartCoroutine(RunWaves());
    }

    void Update()
    {
        biomeTimer += Time.deltaTime;
        if (biomeTimer >= biomeDuration)
        {
            biomeTimer = 0f;
            currentBiomeIndex = (currentBiomeIndex + 1) % biomeFactories.Length;
        }
    }

    IEnumerator RunWaves()
    {
        for (int w = 0; w < waves; w++)
        {
            for (int i = 0; i < enemiesPerWave; i++)
            {
                var sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
                biomeFactories[currentBiomeIndex].CreateRandomEnemy(sp.position);
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }
}
