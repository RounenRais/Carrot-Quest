using UnityEngine;

public class PlayerMovement2 : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    private Rigidbody2D rb;
    private bool isGrounded;

    [Header("Zemin Kontrolü")]
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Şu anki aktif şeklin en alt noktasını bul
        Vector2 checkPos = GetGroundCheckPosition();

        isGrounded = Physics2D.OverlapCircle(
            checkPos,
            groundCheckRadius,
            groundLayer
        );

        // Yatay hareket
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // Zıplama
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    Vector2 GetGroundCheckPosition()
    {
        // Player'ın altındaki tüm Collider'ları bul, en altta olanı seç
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

        if (colliders.Length == 0)
            return transform.position;

        // En düşük Y değerine sahip collider'ı bul
        Bounds totalBounds = colliders[0].bounds;
        foreach (Collider2D col in colliders)
        {
            totalBounds.Encapsulate(col.bounds);
        }

        // En alt orta nokta
        return new Vector2(totalBounds.center.x, totalBounds.min.y - 0.05f);
    }

    // Görsel debug için (Scene view'da görmek için)
    void OnDrawGizmos()
    {
        Vector2 checkPos = GetGroundCheckPosition();
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(checkPos, groundCheckRadius);
    }
}