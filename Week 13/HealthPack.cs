using UnityEngine;

public class HealthPack : MonoBehaviour
{
    private PlayerHealth playerHealth;

    public float spawnRangeX = 8f;
    public float spawnRangeY = 5f;

    void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();

        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        transform.position = new Vector3(randomX, randomY, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerHealth.health < 100)
            {
                playerHealth.health += 10;

                if (playerHealth.health > 100)
                {
                    playerHealth.health = 100;
                }

                Destroy(gameObject);
            }
        }
    }
}