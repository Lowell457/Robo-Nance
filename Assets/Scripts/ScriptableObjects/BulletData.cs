using UnityEngine;

[CreateAssetMenu(fileName = "NewBulletData", menuName = "Weapons/BulletData")]
public class BulletData : ScriptableObject
{
    public Sprite sprite;
    public int baseDamage = 10;
    public float speed = 10f;
    public float lifetime = 2f;
}
