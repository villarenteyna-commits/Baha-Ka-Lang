using UnityEngine;

public class ResidentRescue : MonoBehaviour
{
    [SerializeField] private int scoreReward = 25;

    [TextArea(2, 3)]
    [SerializeField] private string rescueMessage = "Salamat sa pag-rescue!";

    private GameManager gameManager;
    private bool hasBeenRescued;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasBeenRescued || !other.CompareTag("Player"))
        {
            return;
        }

        hasBeenRescued = true;

        if (gameManager != null)
        {
            gameManager.RescueResident(scoreReward);
        }

        if (GameMessageUI.Instance != null)
        {
            GameMessageUI.Instance.ShowMessage(rescueMessage);
        }

        Destroy(gameObject);
    }
}