using UnityEngine;

public class Projectile : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Target"))
        {
            Target t = collision.collider.GetComponent<Target>();
            if (t != null) t.Hit();
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject, 0.05f);
        }
    }
}
