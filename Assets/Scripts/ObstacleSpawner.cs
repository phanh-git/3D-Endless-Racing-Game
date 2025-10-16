using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab; // Prefab của obstacle
    public float spawnInterval = 2f;    // Thời gian giữa mỗi lần spawn
    public float spawnRangeX = 2f;      // Giới hạn ngang
    public float spawnZ = 30f;          // Khoảng cách trước mặt Player

    private float timer = 0f;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        timer += Time.deltaTime; // Mỗi frame, biến timer sẽ tăng lên bằng thời gian đã trôi qua kể từ frame trước

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnObstacle();
        }
    }

    void SpawnObstacle()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPos = new Vector3(randomX, 0.5f, player.position.z + spawnZ);
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }
}
