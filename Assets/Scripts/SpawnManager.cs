
using UnityEngine;

// OpenAI Credit
public class SpawnManager : MonoBehaviour
{
    [Header("Enemy Setup")]
    public GameObject objectPrefab;
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public float minSpawnInterval = 2f;
    public float maxSpawnInterval = 5f;

    public int maxEnemies = 2;
    public int absoluteMaxEnemies = 5;

    [Range(0f, 1f)]
    public float extraEnemyChance = 0.35f;

    private float spawnTimer = 0f;
    private float nextSpawnTime;

    private int totalEnemiesSpawned = 0;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        SetNextSpawnTime();
    }

    void Update()
    {
        // Only spawn while the level is active
        if (gameManager == null || !gameManager.isPlaying)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= nextSpawnTime)
        {
            spawnTimer = 0f;

            SetNextSpawnTime();

            SpawnObject();
        }
    }

    void SetNextSpawnTime()
    {
        float minimum = Mathf.Max(0.1f, minSpawnInterval);
        float maximum = Mathf.Max(minimum, maxSpawnInterval);

        nextSpawnTime = Random.Range(minimum, maximum);
    }

    public void SpawnObject()
    {
        if (gameManager == null || !gameManager.isPlaying)
            return;

        if (objectPrefab == null ||
            spawnPoints == null ||
            spawnPoints.Length == 0)
            return;

        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        int allowedEnemies = maxEnemies;

        // Occasionally allow additional enemies
        if (Random.value < extraEnemyChance)
        {
            allowedEnemies = absoluteMaxEnemies;
        }

        // Don't exceed the simultaneous enemy cap
        if (enemies.Length >= allowedEnemies)
            return;

        int randomIndex =
            Random.Range(0, spawnPoints.Length);

        Transform selectedSpawnPoint =
            spawnPoints[randomIndex];

        Instantiate(
            objectPrefab,
            selectedSpawnPoint.position,
            selectedSpawnPoint.rotation
        );

        totalEnemiesSpawned++;

        Debug.Log(
            "Enemy spawned! Total spawned: " +
            totalEnemiesSpawned +
            " | Currently active: " +
            (enemies.Length + 1)
        );
    }
}
