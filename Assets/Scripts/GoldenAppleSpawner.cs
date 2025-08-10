using UnityEngine;

public class GoldenAppleSpawner : MonoBehaviour
{
    public GameObject goldenApplePrefab; // Assign the prefab in Inspector
    public float spawnInterval = 5f;     // Spawn every 5 seconds
    public float xRange = 6f;            // X range of spawn area
    public float yRange = 4f;            // Y range of spawn area

    void Start()
    {
        // Call Spawn function repeatedly
        InvokeRepeating("SpawnGoldenApple", 3f, spawnInterval);
    }

    //    void SpawnGoldenApple()
    // {
    //     if (goldenApplePrefab == null)
    //     {
    //         Debug.LogWarning("Golden Apple prefab is missing or destroyed!");
    //         return;
    //     }

    //     Vector2 position = new Vector2(
    //         Random.Range(-xRange, xRange),
    //         Random.Range(-yRange, yRange)
    //     );

    //     Debug.Log("Apple position: " + position);

    //     Instantiate(goldenApplePrefab, position, Quaternion.identity);
    // }



void SpawnGoldenApple()
{
    if (goldenApplePrefab == null)
    {
        Debug.LogWarning("Golden Apple prefab is missing or destroyed!");
        return;
    }

    // Generate random position
    Vector2 position = new Vector2(Random.Range(-xRange, xRange), Random.Range(-yRange, yRange));

    Debug.Log("Spawning golden apple at: " + position);

    // Instantiate
    Instantiate(goldenApplePrefab, position, Quaternion.identity);
}


}
