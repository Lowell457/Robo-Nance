using UnityEngine;

public class PowerUpFactory : MonoBehaviour
{
    public static PowerUpFactory I;
    public GameObject powerUpPrefab;

    void Awake() { I = this; }

    public GameObject Spawn(PowerUpType type, Vector2 pos)
    {
        var go = Instantiate(powerUpPrefab, pos, Quaternion.identity);
        var p = go.GetComponent<PowerUp>();
        p.Setup(type);
        return go;
    }
}
