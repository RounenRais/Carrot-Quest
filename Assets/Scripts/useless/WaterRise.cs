using UnityEngine;
using UnityEngine.SceneManagement;

public class WaterRise : MonoBehaviour
{
    public float riseSpeed = 0.5f;
    public float maxHeight = 20f;

    void Update()
    {
        if (transform.position.y < maxHeight)
        {
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger tetiklendi: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Oyuncu suya deðdi!");

                // PlayerHealth yoksa direkt sahneyi yenile
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            
        }
    }
}