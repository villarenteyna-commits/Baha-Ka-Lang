using UnityEngine;

public class TrashPickup : MonoBehaviour
{
    [SerializeField] private int scoreReward = 5;

    [TextArea(2, 3)]
    [SerializeField] private string pickupMessage =
        "Basura collected! Salamat, hindi ka pasaway!";

    private GameManager gameManager;
    private bool hasBeenCollected;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasBeenCollected || !other.CompareTag("Player"))
            return;

        hasBeenCollected = true;

        if (gameManager != null)
        {
            gameManager.CollectTrash(scoreReward);
        }

        if (GameMessageUI.Instance != null)
        {
            GameMessageUI.Instance.ShowMessage(pickupMessage);
        }

        Destroy(gameObject);
    }
}