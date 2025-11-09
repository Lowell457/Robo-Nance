using UnityEngine;

public interface IEnemyFactory
{
    Enemy CreateEnemy(string type, Vector2 pos);
}

public class EnemyFactory : MonoBehaviour, IEnemyFactory
{
    public static EnemyFactory I;

    [Header("Enemy Prefabs")]
    public Enemy[] enemyPrefabs; // assign your prefabs in Inspector!

    void Awake()
    {
        I = this;
    }

    public Enemy CreateEnemy(string type, Vector2 pos)
    {
        foreach (var prefab in enemyPrefabs)
        {
            if (prefab.name.ToLower().Contains(type.ToLower()))
            {
                var go = Instantiate(prefab, pos, Quaternion.identity);
                var enemy = go.GetComponent<Enemy>();
                enemy.Init();
                return enemy;
            }
        }

        // fallback if type not found
        Debug.LogWarning($"EnemyFactory: No enemy matches type '{type}'. Using first prefab as fallback.");
        var fallback = Instantiate(enemyPrefabs[0], pos, Quaternion.identity);
        fallback.Init();
        return fallback;
    }
}
