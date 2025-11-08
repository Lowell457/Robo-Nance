using UnityEngine;

[CreateAssetMenu(menuName = "SO/PowerUpType")]
public class PowerUpType : ScriptableObject
{
    public string id;
    public float duration = 5f;
    public float speedMultiplier = 1f;
    public float damageMultiplier = 1f;
    public Sprite icon;
}
