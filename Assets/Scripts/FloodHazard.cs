using UnityEngine;

public class FloodHazard : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    [TextArea(2, 3)]
    [SerializeField] private string hazardMessage =
        "Hazard! Mag-ingat sa baha!";

    private GameManager gameManager;
    private bool canDamage = true;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canDamage || !other.CompareTag("Player"))
        {
            return;
        }

        canDamage = false;

        if (gameManager != null)
        {
            gameManager.TakeDamage(damage);
        }

        if (GameMessageUI.Instance != null)
        {
            GameMessageUI.Instance.ShowMessage(hazardMessage);
        }

        Invoke(nameof(ResetDamage), 1.5f);
    }

    private void ResetDamage()
    {
        canDamage = true;
    }
}