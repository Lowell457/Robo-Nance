using UnityEngine;

public interface IBiomeFactory
{
    Enemy CreateMelee(Vector2 pos);
    Enemy CreateRanged(Vector2 pos);
    Enemy CreateSpecial(Vector2 pos);
}

public class ForestFactory : IBiomeFactory
{
    public Enemy meleePrefab, rangedPrefab, specialPrefab;
    public Enemy CreateMelee(Vector2 pos) => Object.Instantiate(meleePrefab, pos, Quaternion.identity);
    public Enemy CreateRanged(Vector2 pos) => Object.Instantiate(rangedPrefab, pos, Quaternion.identity);
    public Enemy CreateSpecial(Vector2 pos) => Object.Instantiate(specialPrefab, pos, Quaternion.identity);
}
