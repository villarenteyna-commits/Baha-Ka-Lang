using UnityEngine;

public class EvacuationCenter : MonoBehaviour
{
    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (gameManager == null)
            return;

        if (gameManager.AllMissionObjectivesComplete())
        {
            gameManager.CompleteMission();
        }
        else
        {
            Debug.Log(
                "Rescue all residents and collect all supplies first!"
            );

            if (GameMessageUI.Instance != null)
            {
                GameMessageUI.Instance.ShowMessage(
                    "Hindi pa tapos! May kailangan ka pang iligtas o kolektahin!"
                );
            }
        }
    }
}