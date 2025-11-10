using UnityEngine;

public class BowVisual : MonoBehaviour
{
    public Transform player;
    public float distanceFromPlayer = 0.5f;

    void Update()
    {
        if (player == null) return;


        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        Vector3 dir = (mousePos - player.position).normalized;

        transform.position = player.position + dir * distanceFromPlayer;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
