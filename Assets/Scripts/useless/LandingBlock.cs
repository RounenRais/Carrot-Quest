using UnityEngine;

public class LandingBlock : MonoBehaviour
{
    public BlockSpawner spawner;
    private bool landed = false;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (landed) return;

        if (collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("Block"))
        {
            Land();
        }
    }

    void Land()
    {
        landed = true;

        // Bloðu tamamen dondur
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        gameObject.tag = "Block";

        if (spawner != null)
            spawner.BlockLanded();

        Debug.Log("Blok indi!");
    }
}