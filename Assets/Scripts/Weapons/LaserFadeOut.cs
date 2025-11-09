using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LaserFadeOut : MonoBehaviour
{
    public float lifetime = 0.2f;
    LineRenderer lr;
    float timer;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = timer / lifetime;

        Color start = lr.startColor;
        Color end = lr.endColor;
        start.a = Mathf.Lerp(1f, 0f, t);
        end.a = Mathf.Lerp(0.3f, 0f, t);
        lr.startColor = start;
        lr.endColor = end;

        if (timer >= lifetime)
            Destroy(gameObject);
    }
}
