using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class LaserBeamVisual : MonoBehaviour
{
    public float lifetime = 0.2f; // Short beam flash
    SpriteRenderer sr;
    Vector3 baseScale;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
    }

    public void Initialize(Vector2 worldStart, Vector2 worldEnd)
    {
        if (sr == null)
        {
            Debug.LogError("LaserBeamVisual: No SpriteRenderer found!");
            return;
        }

        Vector2 dir = worldEnd - worldStart;
        float dist = dir.magnitude;
        if (dist < 0.01f) dist = 0.1f;

        // Position beam midpoint
        transform.position = worldStart + dir * 0.5f;

        // Rotate to face target
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Scale to match distance
        float spriteWidth = sr.sprite ? sr.sprite.bounds.size.x : 1f;
        float scaleX = dist / spriteWidth;
        transform.localScale = new Vector3(scaleX * baseScale.x, baseScale.y, baseScale.z);

        // Make sure it renders on top
        sr.sortingLayerName = "UI"; // or "Foreground"
        sr.sortingOrder = 500;

        // Bright cyan color
        sr.color = new Color(0f, 1f, 1f, 1f);

        StartCoroutine(FadeAndDestroy());
    }

    IEnumerator FadeAndDestroy()
    {
        float t = 0;
        Color startColor = sr.color;
        while (t < lifetime)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, t / lifetime);
            sr.color = new Color(startColor.r, startColor.g, startColor.b, a);
            yield return null;
        }
        Destroy(gameObject);
    }
}
