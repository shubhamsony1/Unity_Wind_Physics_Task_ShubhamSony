using UnityEngine;

public class LeafSpawner : MonoBehaviour
{
    [Header("Leaf")]
    public GameObject leafPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 1f;

    public Vector3 spawnArea = new Vector3(5f, 1f, 5f);

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnLeaf();

            timer = 0f;
        }
    }

    void SpawnLeaf()
    {
        Vector3 randomPos =
            transform.position
            + new Vector3(
                Random.Range(-spawnArea.x, spawnArea.x),
                Random.Range(-spawnArea.y, spawnArea.y),
                Random.Range(-spawnArea.z, spawnArea.z)
            );

        Instantiate(
            leafPrefab,
            randomPos,
            Random.rotation
        );
    }
}