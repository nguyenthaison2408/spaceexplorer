using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject[] asteroidPrefabs;
    public float spawnRate = 2f;
    public float minX = -8f, maxX = 8f;
    public float spawnY = 6f;
    public float asteroidSpeed = 3f;

    [Header("⚠️ Tránh trùng vị trí")]
    [SerializeField] private float safeDistance = 1.5f; // khoảng cách tối thiểu giữa các vật thể
    [SerializeField] private int maxAttempts = 5;       // số lần thử lại

    void Start()
    {
        InvokeRepeating(nameof(SpawnAsteroid), 1f, spawnRate);
    }

    void SpawnAsteroid()
    {
        if (asteroidPrefabs.Length == 0)
        {
            Debug.LogWarning("⚠️ Chưa gán prefab thiên thạch!");
            return;
        }

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            GameObject prefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];
            float randomX = Random.Range(minX, maxX);
            Vector2 spawnPos = new Vector2(randomX, spawnY);

            // Kiểm tra có vật thể nào gần vị trí spawn không
            Collider2D hit = Physics2D.OverlapCircle(spawnPos, safeDistance);
            if (hit == null)
            {
                GameObject asteroid = Instantiate(prefab, spawnPos, Quaternion.identity);

                Rigidbody2D rb = asteroid.GetComponent<Rigidbody2D>();
                if (rb == null)
                    rb = asteroid.AddComponent<Rigidbody2D>();

                rb.gravityScale = 0;
                rb.linearVelocity = Vector2.down * asteroidSpeed;

                if (asteroid.GetComponent<Collider2D>() == null)
                    asteroid.AddComponent<CircleCollider2D>();

                Destroy(asteroid, 10f);
                return;
            }
        }

        Debug.Log("🚫 Không tìm được vị trí an toàn để spawn thiên thạch lần này.");
    }
}
