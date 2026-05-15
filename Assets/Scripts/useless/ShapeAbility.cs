using UnityEngine;

public class ShapeAbility : MonoBehaviour
{
    [Header("Referanslar")]
    public ShapeShifter shifter;
    public Rigidbody2D rb;

    [Header("I — Yüksek Zýplama")]
    public float highJumpForce = 22f; // normal jumpforce'un 2 katý

    [Header("O — Yere Çakýlma")]
    public float slamForce = 30f;
    private bool isSlamming = false;

    [Header("T — Blok Kýrma")]
    public Transform headCheck;
    public float headCheckRadius = 0.5f;
    public LayerMask blockLayer;

    void Update()
    {
        // Space tuþuna basýnca aktif þekle göre yetenek
        if (Input.GetKeyDown(KeyCode.Space))
        {
            UseAbility();
        }

        // O þekli yere çakýlýrken collision kontrolü
        if (isSlamming && IsGrounded())
        {
            isSlamming = false;
        }
    }

    void UseAbility()
    {
        int currentShape = shifter.currentIndex; // ShapeShifter'a bu eriþimi ekleyeceðiz

        // Hangi þekildeyse o yeteneði kullan
        if (currentShape == 1) // shape1 = I
        {
            DoHighJump();
        }
        else if (currentShape == 2) // shape2 = O
        {
            DoSlam();
        }
        else if (currentShape == 3) // shape3 = T
        {
            DoHeadBreak();
        }
    }

    void DoHighJump()
    {
        if (IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, highJumpForce);
            Debug.Log("Yüksek zýplama!");
        }
    }

    void DoSlam()
    {
        if (!IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -slamForce);
            isSlamming = true;
            Debug.Log("Yere çakýlma!");
        }
    }

    void DoHeadBreak()
    {
        // Kafanýn üstünde blok var mý kontrol et
        Collider2D block = Physics2D.OverlapCircle(
            headCheck.position,
            headCheckRadius,
            blockLayer
        );

        if (block != null)
        {
            Destroy(block.gameObject);
            Debug.Log("Blok kýrýldý!");
        }
        else
        {
            Debug.Log("Üstte blok yok");
        }
    }

    bool IsGrounded()
    {
        // PlayerMovement'taki gibi basit kontrol
        return Physics2D.Raycast(transform.position, Vector2.down, 1.1f);
    }
}