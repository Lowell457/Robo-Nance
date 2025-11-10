using UnityEngine;

public class SwordSlash : MonoBehaviour
{
    public float lifetime = 0.2f;

    void OnEnable()
    {
        Invoke(nameof(DestroySelf), lifetime);
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }


    private void OnDisable()
    {
      
        CancelInvoke();
    }
}
