using UnityEngine;
using UnityEngine.InputSystem;

public class ShipScript : MonoBehaviour
{
    [SerializeField] private float Speed = 5f;
    [SerializeField] private GameObject[] BulletList;
    [SerializeField] private int CurrentTierBullet = 0;

    private Vector2 moveInput;
    private bool isDead = false; // ✅ tránh gọi lại nhiều lần

    void Update()
    {
        if (isDead) return; // Khi thua thì ngừng di chuyển/bắn

        Move();
        RotateToMouse();
        Fire();
    }

    void Move()
    {
        moveInput = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) moveInput.y += 1;
        if (Keyboard.current.sKey.isPressed) moveInput.y -= 1;
        if (Keyboard.current.aKey.isPressed) moveInput.x -= 1;
        if (Keyboard.current.dKey.isPressed) moveInput.x += 1;

        Vector3 direction = new Vector3(moveInput.x, moveInput.y, 0);
        transform.position += direction.normalized * Time.deltaTime * Speed;

        // Giới hạn vùng di chuyển trong màn hình
        Vector3 topLeft = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -topLeft.x, topLeft.x),
            Mathf.Clamp(transform.position.y, -topLeft.y, topLeft.y),
            transform.position.z
        );
    }

    /// <summary>
    /// Xoay tàu theo hướng con trỏ chuột
    /// </summary>
    void RotateToMouse()
    {
        // Lấy vị trí chuột trong world
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePos.z = 0f;

        // Tính vector hướng từ tàu → chuột
        Vector3 direction = mousePos - transform.position;

        // Tính góc xoay (radians → degrees)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Xoay tàu (góc quay -90 độ nếu sprite của bạn mặc định hướng lên)
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    void Fire()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Instantiate(BulletList[CurrentTierBullet], transform.position, transform.rotation);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ✅ Va vào ngôi sao
        if (collision.CompareTag("Star"))
        {
            Debug.Log("Nhặt sao: +200 điểm!");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(200);
            }
            Destroy(collision.gameObject);
        }

        // ✅ Va vào thiên thạch → Thua game
        if (collision.CompareTag("Asteroid"))
        {
            Debug.Log("Trúng thiên thạch → Game Over!");
            Destroy(collision.gameObject);
            LoseGame();
        }
    }

    private void LoseGame()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Game Over!");

        // Ẩn tàu
        gameObject.SetActive(false);

        // ✅ Gọi GameManager để lưu điểm và chuyển sang EndScene
        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndGame();
        }
        else
        {
            Debug.LogWarning("⚠ GameManager.Instance = null, không thể lưu điểm!");
        }
    }
}
