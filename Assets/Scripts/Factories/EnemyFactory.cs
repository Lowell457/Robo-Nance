using UnityEngine;

public interface IEnemyFactory
{
    Enemy CreateEnemy(string type, Vector2 pos);
}

public class EnemyFactory : MonoBehaviour, IEnemyFactory
{
    public Enemy[] enemyPrefabs; // assign melee, ranged, exploder...
    public static EnemyFactory I;

    void Awake() { I = this; }

    public Enemy CreateEnemy(string type, Vector2 pos)
    {
        foreach (var p in enemyPrefabs)
        {
            if (p.name.ToLower().Contains(type.ToLower()))
            {
                var go = Instantiate(p, pos, Quaternion.identity);
                var e = go.GetComponent<Enemy>();
                e.Init();
                return e;
            }
        }
        // fallback: clone first
        var fallback = Instantiate(enemyPrefabs[0], pos, Quaternion.identity);
        fallback.Init();
        return fallback;
    }
}
