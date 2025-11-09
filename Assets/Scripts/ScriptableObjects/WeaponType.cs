using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponType", menuName = "Weapons/WeaponType")]
public class WeaponType : ScriptableObject
{
    public string weaponName;
    public float damage;
    public float cooldown;
    public float range;
    public BulletData bulletData;
}
