using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForestEnemyFactory : MonoBehaviour, IEnemyFactory
{
    [Header("Enemies of this Biome")]
    public Enemy[] enemies;


    public Enemy CreateEnemy(string type, Vector2 pos)
    {
       
        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogError("ForestEnemyFactory: No enemies assigned in the inspector!");
            return null;
        }


        foreach (var e in enemies)
        {
            if (e.name.ToLower().Contains(type.ToLower()))
            {
                var go = Instantiate(e, pos, Quaternion.identity);
                go.Init();
                return go;
            }
        }


        var fallback = Instantiate(enemies[0], pos, Quaternion.identity);
        fallback.Init();
        return fallback;
    }


    public Enemy CreateRandomEnemy(Vector2 pos)
    {
 
        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogError("ForestEnemyFactory: No enemies assigned in the inspector!");
            return null;
        }

        var e = enemies[Random.Range(0, enemies.Length)];
        var go = Instantiate(e, pos, Quaternion.identity);
        go.Init();
        return go;
    }
}