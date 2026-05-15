using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
    private Rigidbody2D rb;
    private bool isGrounded;
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public TetrisManager tetris;
    void Update()
    {
        if (tetris.phase1Complete) { 
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        //new Vector2(moveInput * moveSpeed, rb.linearVelocity.y) → X hızını inputa göre ayarla, Y hızına dokunma (yerçekimi çalışsın diye)
        // Örnek: sağa basınca → 1 * 6 = 6 birim/saniye sağa gider
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
       }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {

            GameManager.instance.Win();
        }
    }
}
