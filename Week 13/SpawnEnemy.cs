using UnityEngine;
using System.Collections;

public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRangeX;
    public float spawnRangeY;

    public bool isSpawning = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnEnemyNow());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator SpawnEnemyNow()
    {

        while (isSpawning == true)
        {
            Spawn();

            yield return new WaitForSeconds(spawnRate);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Destroy(Instantiate(enemyPrefab, spawnPosition, Quaternion.identity), 10f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isSpawning = false;
        }
    }
    public float spawnRate = 8f;
    public int maxEnemies = 5;


}