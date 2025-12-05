using UnityEngine;

public class GunController : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 20f;
    public float projectileLifetime = 4f;
    public float spawnOffset = 0.6f;

    Camera cam;

    void Awake()
    {
        cam = Camera.main;
        if (cam == null && Camera.main == null)
            cam = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        if (GameManagerUI.Instance == null) return;
        if (!GameManagerUI.Instance.GameActive()) return;

        if (Input.GetMouseButtonDown(0))
            Shoot();
    }

    void Shoot()
    {
        if (projectilePrefab == null) return;
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f));
        Vector3 dir = ray.direction.normalized;

        Vector3 spawnPos;
        Quaternion spawnRot = Quaternion.LookRotation(dir);
        if (firePoint != null)
        {
            spawnPos = firePoint.position + dir * spawnOffset;
        }
        else
        {
            spawnPos = ray.origin + dir * spawnOffset;
        }

        GameObject proj = Instantiate(projectilePrefab, spawnPos, spawnRot);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.linearVelocity = dir * projectileSpeed;
        }
        Destroy(proj, projectileLifetime);
    }
}
