using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Respawn Configuración")]
    public GameObject[] enemyPrefabs;   // lista de enemigos distintos
    public float respawnX = 10f;        // posición X de respawn
    public float yPosition = -3f;       // posición Y (ajústalo en Inspector)
    public float spawnInterval = 3f;    // tiempo entre spawns
    public float enemySpeed = 2f;       // velocidad de los enemigos

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;

        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyPrefab = enemyPrefabs[index];

        Vector3 spawnPos = new Vector3(respawnX, yPosition, 0f);
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        EnemyController controller = newEnemy.GetComponent<EnemyController>();
        if (controller != null)
        {
            controller.speed = enemySpeed;
            // ❌ Ya no reasignamos respawnX aquí
        }
    }
}