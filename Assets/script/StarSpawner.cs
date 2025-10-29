using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [Header("⭐ Prefab Ngôi Sao")]
    [SerializeField] private GameObject starPrefab;

    [Header("⚙️ Cài Đặt Spawn")]
    [Range(0.5f, 10f)]
    [SerializeField] private float spawnInterval = 3f;

    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float spawnY = 6f;

    [Header("🌠 Tốc độ rơi")]
    [Range(0.1f, 10f)]
    [SerializeField] private float fallSpeed = 1.5f;

    [Header("⚠️ Tránh trùng vị trí")]
    [SerializeField] private float safeDistance = 1.5f; // khoảng cách tối thiểu giữa các vật thể
    [SerializeField] private int maxAttempts = 5;       // số lần thử lại khi bị trùng

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnStar();
            timer = 0f;
        }
    }

    void SpawnStar()
    {
        if (starPrefab == null)
        {
            Debug.LogWarning("⚠️ Chưa gán prefab ngôi sao!");
            return;
        }

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            float randomX = Random.Range(minX, maxX);
            Vector3 spawnPos = new Vector3(randomX, spawnY, 0);

            // Kiểm tra có vật thể nào gần vị trí spawn không
            Collider2D hit = Physics2D.OverlapCircle(spawnPos, safeDistance);
            if (hit == null) // nếu không trùng, tạo luôn
            {
                GameObject star = Instantiate(starPrefab, spawnPos, Quaternion.identity);

                Rigidbody2D rb = star.GetComponent<Rigidbody2D>();
                if (rb == null)
                    rb = star.AddComponent<Rigidbody2D>();

                rb.gravityScale = 0;
                rb.linearVelocity = Vector2.down * fallSpeed;

                if (star.GetComponent<Collider2D>() == null)
                {
                    var col = star.AddComponent<CircleCollider2D>();
                    col.isTrigger = true;
                }

                Destroy(star, 10f);
                return; // đã spawn xong
            }
        }

        Debug.Log("🚫 Không tìm được vị trí an toàn để spawn sao lần này.");
    }
}
