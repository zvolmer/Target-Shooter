using UnityEngine;

public class Target : MonoBehaviour
{
    public int scoreValue = 10;
    public GameObject hitEffect;

    public void Hit()
    {
        if (hitEffect != null) Instantiate(hitEffect, transform.position, Quaternion.identity);
        if (GameManagerUI.Instance != null) GameManagerUI.Instance.AddScore(scoreValue);
        if (GameManagerUI.Instance != null) GameManagerUI.Instance.TargetDestroyed();
        Destroy(gameObject);
    }
}
