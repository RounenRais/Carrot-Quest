using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public GameObject[] blockPrefabs;
    public float fallSpeed = 2f;
    public float spawnInterval = 3f;
    public float spawnWidth = 4f;

    private GameObject currentBlock;
    private Rigidbody2D currentRb;
    private bool blockFalling = false;
    private float timer = 0f;

    void Start()
    {
        timer = spawnInterval; // hemen spawnlasýn
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!blockFalling && timer >= spawnInterval)
        {
            SpawnBlock();
            timer = 0f;
        }

        if (blockFalling && currentRb != null)
        {
            currentRb.linearVelocity = new Vector2(0, -fallSpeed);
        }
    }

    void SpawnBlock()
    {
        int randomIndex = Random.Range(0, blockPrefabs.Length);
        float randomX = Random.Range(-spawnWidth, spawnWidth);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0);

        currentBlock = Instantiate(
            blockPrefabs[randomIndex],
            spawnPos,
            Quaternion.identity
        );

        currentRb = currentBlock.GetComponent<Rigidbody2D>();

        LandingBlock lb = currentBlock.AddComponent<LandingBlock>();
        lb.spawner = this;

        blockFalling = true;
        Debug.Log("Spawn oldu: " + currentBlock.name);
    }

    public void BlockLanded()
    {
        blockFalling = false;
        currentBlock = null;
        currentRb = null;
        Debug.Log("Sýradaki blok bekleniyor...");
    }
}