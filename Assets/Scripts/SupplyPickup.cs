using UnityEngine;

public class SupplyPickup : MonoBehaviour
{
    [SerializeField] private int scoreValue = 10;

    [TextArea(2, 3)]
    [SerializeField] private string pickupMessage =
        "Supply collected!";

    private GameManager gameManager;
    private bool hasBeenCollected;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasBeenCollected || !other.CompareTag("Player"))
        {
            return;
        }

        hasBeenCollected = true;

        if (gameManager != null)
        {
            gameManager.AddScore(scoreValue);
        }

        if (GameMessageUI.Instance != null)
        {
            GameMessageUI.Instance.ShowMessage(pickupMessage);
        }

        Destroy(gameObject);
    }
}