using UnityEngine;

public class GameOverAudio : MonoBehaviour
{
    private void Start()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOverSound();
    }
}