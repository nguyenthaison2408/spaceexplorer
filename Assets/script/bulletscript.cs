using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [SerializeField] private float Speed = 10f;
    [SerializeField] private GameObject explosionEffect; // hiệu ứng nổ (nếu có)

    void Update()
    {
        // 🔹 Đạn bay theo hướng mà nó đang xoay
        transform.position += transform.up * Time.deltaTime * Speed;

        // 🔹 Nếu đạn bay ra ngoài màn hình thì hủy
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        if (screenPos.y > Screen.height || screenPos.y < 0 ||
            screenPos.x > Screen.width || screenPos.x < 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Asteroid"))
        {
            // ✅ Cộng điểm khi bắn trúng
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(100);
            }

            // ✅ Hiệu ứng nổ
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, collision.transform.position, Quaternion.identity);
            }

            // ✅ Hủy thiên thạch và đạn
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
