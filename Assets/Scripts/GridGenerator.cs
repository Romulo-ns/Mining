using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    public int width = 12;         // Grid width
    public int height = 12;        // Grid height
    public float cellSize = 1f;    // Distance between cells

    public GameObject rockTypeA;   // First rock prefab
    public GameObject rockTypeB;   // Second rock prefab

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Randomly choose rock type
                GameObject rockToSpawn = Random.value > 0.5f ? rockTypeA : rockTypeB;

                // Position in world
                Vector3 spawnPos = new Vector3(x * cellSize, y * cellSize, 0);

                // Instantiate
                Instantiate(rockToSpawn, spawnPos, Quaternion.identity, transform);
            }
        }
    }
}
