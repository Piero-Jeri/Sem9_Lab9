using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject EnemyPrefab;
    public Transform EnemyHolderTransform;
    [SerializeField] private float timeToSpawn = 5;
    private float currentTime;

    public List<GameObject> enemies = new ();
    void Start()
    {
        
    }

    void Update()
    {
        Spawner();
    }
    public void Spawner()
    {
        currentTime += Time.deltaTime;
        if (currentTime >= timeToSpawn)
        {
            GameObject enemy = Instantiate(EnemyPrefab, EnemyHolderTransform);

            float randomX = Random.Range(-5, 5);
            float randomY = Random.Range(-5, 5);

            enemy.transform.position = new Vector3 (randomX, randomY, 0);

            enemies.Add(enemy);
            currentTime = 0;
        }
    }
    public void DeleteAllEnemies()
    {
        Debug.Log("Eliminaste a todos los enemigos");
        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy);
        }
        enemies.Clear();
    }
}
