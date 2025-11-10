using UnityEngine;
public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public void Setup(PowerUpType t) { type = t; /* set sprite etc */ }

    void OnTriggerEnter2D(Collider2D col)
    {
        var p = col.GetComponent<PlayerController>();
        if (p != null) { StartCoroutine(ApplyToPlayer(p)); gameObject.SetActive(false); }
    }

    System.Collections.IEnumerator ApplyToPlayer(PlayerController player)
    {

        player.speed *= type.speedMultiplier;

        yield return new WaitForSeconds(type.duration);
        player.speed /= type.speedMultiplier;
    }
}
