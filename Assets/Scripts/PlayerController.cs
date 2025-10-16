using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float forwardSpeed = 5f;     // Tốc độ chạy tới
    [SerializeField] private float sideSpeed = 5f;        // Tốc độ sang ngang
    [SerializeField] private float jumpForce = 5f;        // Lực nhảy

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Luôn chạy về phía trước (không thay đổi)
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        // Điều khiển sang trái/phải
        HandleMovement();

        // Nhảy
        HandleJump();

        // Giới hạn Player không ra khỏi đường
        LimitPlayerPosition();
    }

    void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal"); 
        // "Horizontal" = -1 khi nhấn A/←, = 1 khi nhấn D/→, = 0 khi không nhấn

        transform.Translate(Vector3.right * moveInput * sideSpeed * Time.deltaTime);
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; // Đánh dấu Player đang nhảy
        }
    }


    void LimitPlayerPosition()
    {
        // Giới hạn vị trí của player trên trục X để tránh đi ra ngoài màn hình
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -2f, 2f); // Điều chỉnh tùy theo kích thước màn hình
        transform.position = pos;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true; // Khi chạm đất, cho phép nhảy lại
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            FindObjectOfType<GameManager>().GameOver(); // Gọi Game Over khi va chạm với vật cản
        }
    }
}
