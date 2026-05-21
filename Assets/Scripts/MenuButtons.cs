using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void StartGame()
    {
        // Load your main game scene
        SceneManager.LoadScene("Game");
    }

    public void ExitGame()
    {
        // Quit the application
        Application.Quit();

        // This line helps you see it working in the editor
        Debug.Log("Quit Game");
    }
}