using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionCompleteMenu : MonoBehaviour
{
    public void PlayAgain()
    {
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBackgroundMusic();

        SceneManager.LoadScene("GameScene");
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBackgroundMusic();

        SceneManager.LoadScene("MainMenu");
    }
}