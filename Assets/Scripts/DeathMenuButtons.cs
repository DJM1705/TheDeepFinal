using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathMenuButtons : MonoBehaviour
{
    public void RetryGame()
    {
        SceneManager.LoadScene("Game_House");
    }
}