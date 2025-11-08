using UnityEngine;

[CreateAssetMenu(menuName = "SO/WeaponType")]
public class WeaponType : ScriptableObject
{
    public string weaponName;
    public float damage;
    public float cooldown = 0.5f;
    public BulletData bulletData;
}
