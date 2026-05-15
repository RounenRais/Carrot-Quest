using UnityEngine;
using System.Collections;

public class RabbitMovement : MonoBehaviour
{
    [Header("Referanslar")]
    public TetrisManager tetris;

    [Header("Zıplama Ayarları")]
    public float jumpInterval = 0.8f;
    public float jumpHeight = 1.5f;
    public float jumpDuration = 0.4f;
    public LayerMask blockLayer;

    private float timer = 0f;
    private bool isJumping = false;
    private Collider2D myCollider;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();

        // Başlangıçta tam grid pozisyonuna yerleş
        transform.position = new Vector3(
            Mathf.Round(transform.position.x),
            Mathf.Round(transform.position.y),
            0
        );
    }

    void Update()
    {
        if (!tetris.phase1Complete) return;
        if (isJumping) return;

        timer += Time.deltaTime;
        if (timer >= jumpInterval)
        {
            timer = 0f;
            StartJump();
        }
    }

    void StartJump()
    {
        Vector2 currentPos = new Vector2(
            Mathf.Round(transform.position.x),
            Mathf.Round(transform.position.y)
        );

        Vector2 targetPos = CalculateTarget(currentPos);

        // Sağ üstte engel varsa zıplayamıyor
        Vector2 rightUpPos = currentPos + Vector2.right + Vector2.up;
        if (HasBlockAt(rightUpPos))
        {
            GameManager.instance.GameOver();
            return;
        }

        StartCoroutine(JumpAnimation(currentPos, targetPos));
    }

    Vector2 CalculateTarget(Vector2 from)
    {
        Vector2 target = from + Vector2.right;

        // Sağda blok var mı? Üstüne çık
        if (HasBlockAt(target))
        {
            target += Vector2.up;
            return target;
        }

        // Altında blok var mı? Aynı seviye
        if (HasBlockAt(target + Vector2.down))
        {
            return target;
        }

        // Hiç blok yok → düş
        int drop = 0;
        while (drop < 20)
        {
            if (HasBlockAt(target + Vector2.down)) break;
            target += Vector2.down;
            drop++;
        }

        return target;
    }

    // Kendi collider'ını yok sayarak blok kontrolü
    bool HasBlockAt(Vector2 pos)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(pos, new Vector2(0.8f, 0.8f), 0f, blockLayer);

        foreach (Collider2D hit in hits)
        {
            // Kendi collider'ım değilse → gerçek blok
            if (hit != myCollider && hit.gameObject != gameObject)
            {
                return true;
            }
        }

        return false;
    }

    IEnumerator JumpAnimation(Vector2 from, Vector2 to)
    {
        isJumping = true;
        float elapsed = 0f;

        while (elapsed < jumpDuration)
        {
            float t = elapsed / jumpDuration;
            Vector2 pos = Vector2.Lerp(from, to, t);
            float arc = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            pos.y += arc;

            transform.position = pos;
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = to;
        isJumping = false;
        Debug.Log("Zıpladı: " + to);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
        {
            Debug.Log("KAZANDIN!");
            Time.timeScale = 0f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("carrot"))
        {
            GameManager.instance.Win();
            Time.timeScale = 0f;
        }
    }
}