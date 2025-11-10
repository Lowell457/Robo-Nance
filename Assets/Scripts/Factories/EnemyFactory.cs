using UnityEngine;

public interface IEnemyFactory
{

    Enemy CreateRandomEnemy(Vector2 pos);
    Enemy CreateEnemy(string type, Vector2 pos);
}

public class EnemyFactory : MonoBehaviour, IEnemyFactory
{
    public static EnemyFactory I;

    [System.Serializable]
    public struct EnemyEntry
    {
        public string type;
        public Enemy prefab;
    }

    [Header("Enemy Prefabs")]
    public EnemyEntry[] enemyEntries; 

    void Awake()
    {
        I = this;
    }

   
    public Enemy CreateEnemy(string type, Vector2 pos)
    {
        if (enemyEntries == null || enemyEntries.Length == 0)
        {
            Debug.LogError("EnemyFactory: No enemies assigned in enemyEntries!");
            return null;
        }

        if (string.IsNullOrEmpty(type))
        {
            Debug.LogWarning("EnemyFactory: type is null or empty");
            return null;
        }

        string key = type.ToLower().Trim();

        foreach (var entry in enemyEntries)
        {
            if (entry.type.ToLower().Trim() == key && entry.prefab != null)
            {
                var enemy = Instantiate(entry.prefab, pos, Quaternion.identity);
                enemy.Init(); 
                return enemy;
            }
        }

        Debug.LogWarning($"EnemyFactory: No prefab found for '{type}', using first as fallback.");
        if (enemyEntries.Length == 0) return null;

        var fallback = Instantiate(enemyEntries[0].prefab, pos, Quaternion.identity);
        fallback.Init();
        return fallback;
    }
    public Enemy CreateRandomEnemy(Vector2 pos)
    {
        if (enemyEntries == null || enemyEntries.Length == 0)
        {
            Debug.LogError("EnemyFactory: No enemies assigned in enemyEntries!");
            return null;
        }

        if (enemyEntries == null || enemyEntries.Length == 0)
        {
            Debug.LogWarning("EnemyFactory: No enemies assigned in enemyEntries.");
            return null;
        }

        var entry = enemyEntries[Random.Range(0, enemyEntries.Length)];

        if (entry.prefab == null)
        {
            Debug.LogWarning("EnemyFactory: One of the prefabs in enemyEntries is null.");
            return null;
        }

        var enemy = Instantiate(entry.prefab, pos, Quaternion.identity);
        enemy.Init();
        return enemy;
    }
}
