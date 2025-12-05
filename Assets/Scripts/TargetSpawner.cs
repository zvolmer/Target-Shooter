using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;
    public int count = 8;
    public float areaWidth = 12f;
    public float areaDepth = 10f;
    public float minY = 0.4f;
    public float maxY = 1.6f;
    public float spawnDistanceMin = 1f;
    public float spawnDistanceMax = 8f;
    public Transform parentHolder;

    public int SpawnTargets()
    {
        if (targetPrefab == null) return 0;
        if (count <= 0) return 0;
        if (parentHolder == null)
        {
            GameObject g = new GameObject("Targets");
            parentHolder = g.transform;
        }

        int spawned = 0;
        for (int i = 0; i < count; i++)
        {
            float x = Random.Range(-areaWidth / 2f, areaWidth / 2f);
            float y = Random.Range(minY, maxY);
            float z = Random.Range(spawnDistanceMin, spawnDistanceMax);
            Vector3 pos = new Vector3(x, y, z);
            GameObject t = Instantiate(targetPrefab, pos, Quaternion.identity, parentHolder);
            t.name = "Target_" + i;
            spawned++;
        }
        return spawned;
    }
}
