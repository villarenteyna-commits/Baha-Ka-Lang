using System.Collections;
using TMPro;
using UnityEngine;

public class GameMessageUI : MonoBehaviour
{
    public static GameMessageUI Instance { get; private set; }

    [SerializeField] private GameObject messagePanel;
    [SerializeField] private TMP_Text messageText;

    private Coroutine messageCoroutine;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);
    }

    public void ShowMessage(string message, float duration = 2.5f)
    {
        // Error handling: do nothing if the UI is not assigned.
        if (messagePanel == null || messageText == null)
            return;

        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        messageCoroutine = StartCoroutine(
            ShowMessageRoutine(message, duration)
        );
    }

    private IEnumerator ShowMessageRoutine(string message, float duration)
    {
        messageText.text = message;
        messagePanel.SetActive(true);

        yield return new WaitForSeconds(duration);

        messagePanel.SetActive(false);
        messageCoroutine = null;
    }
}