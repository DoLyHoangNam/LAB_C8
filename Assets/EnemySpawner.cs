using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;  // Prefab của Enemy

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))  // Khi nhấn phím Space
        {
            // Tạo một instance của enemyPrefab tại vị trí của Spawner
            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        }
    }
}