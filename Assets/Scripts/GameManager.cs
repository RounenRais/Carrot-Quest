using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject gameOverPanel;
    public GameObject winPanel;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Baþlangýçta paneller kapalý olsun
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // Oyunu dondur
    }

    public void Win()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f; // Oyunu dondur
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public string nextScene = "Game2";
    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);

    }
}