using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public void RetryGame()
    {
        RestoreGameState();
        SceneManager.LoadScene("GameScene");
    }

    public void ReturnToMainMenu()
    {
        RestoreGameState();
        SceneManager.LoadScene("MainMenu");
    }

    // Bug fix: the Game Over sound stops the background music,
    // so it must be turned back on before leaving this screen.
    // Also makes sure the game is not left paused.
    private void RestoreGameState()
    {
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBackgroundMusic();
    }
}
