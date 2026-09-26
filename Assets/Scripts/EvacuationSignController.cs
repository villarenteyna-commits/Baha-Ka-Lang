using UnityEngine;

public class EvacuationSignController : MonoBehaviour
{
    [SerializeField] private GameObject evacuationSign;

    private GameManager gameManager;
    private bool signWasShown;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();

        if (evacuationSign != null)
            evacuationSign.SetActive(false);
    }

    private void Update()
    {
        if (gameManager == null || signWasShown)
            return;

        if (gameManager.AllMissionObjectivesComplete())
        {
            signWasShown = true;
            evacuationSign.SetActive(true);

            if (GameMessageUI.Instance != null)
            {
                GameMessageUI.Instance.ShowMessage(
                    "Kumpleto na! Sundan ang EVACUATION sign—uwian na, bes!"
                );
            }
        }
    }
}