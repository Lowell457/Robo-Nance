using UnityEngine;

public class BowVisual : MonoBehaviour
{
    public Transform player;
    public float distanceFromPlayer = 0.5f;

    void Update()
    {
        if (player == null) return;

        // Get mouse position in world
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        // Direction from player to mouse
        Vector3 dir = (mousePos - player.position).normalized;

        // Position the bow at a fixed distance
        transform.position = player.position + dir * distanceFromPlayer;

        // Rotate to face the cursor
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
