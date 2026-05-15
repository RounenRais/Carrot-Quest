using UnityEngine;

public class UIManager: MonoBehaviour
{   
    public void StartGame()
     {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
