using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text rescuedText;
    [SerializeField] private TMP_Text suppliesText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text trashText;

    [Header("Mission")]
    [SerializeField] private int requiredResidents = 4;
    [SerializeField] private int requiredSupplies = 5;
    [SerializeField] private int requiredTrash = 10;

    [Header("Player Health")]
    [SerializeField] private int startingHealth = 3;

    private int score;
    private int rescuedResidents;
    private int collectedSupplies;
    private int collectedTrash;
    private int hazardsTouched;
    private int currentHealth;
    private bool gameEnded; // stops Game Over / Complete from running twice

    // Results kept when MissionComplete scene opens
    public static int FinalScore { get; private set; }
    public static int FinalResidents { get; private set; }
    public static int FinalRequiredResidents { get; private set; }
    public static int FinalSupplies { get; private set; }
    public static int FinalRequiredSupplies { get; private set; }
    public static int FinalTrash { get; private set; }
    public static int FinalRequiredTrash { get; private set; }
    public static int FinalHazardsTouched { get; private set; }
    public static int FinalHealth { get; private set; }

    private void Start()
    {
        currentHealth = startingHealth;
        UpdateDisplay();
    }

    public void AddScore(int amount)
    {
        collectedSupplies++;
        score += amount;
        UpdateDisplay();
    }

    public void RescueResident(int scoreReward)
    {
        rescuedResidents++;
        score += scoreReward;
        UpdateDisplay();
    }

    public void CollectTrash(int scoreReward)
    {
        collectedTrash++;
        score += scoreReward;
        UpdateDisplay();
    }

    public void TakeDamage(int damage)
    {
        if (gameEnded)
            return;

        hazardsTouched++;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        // Phone vibration as feedback (can be turned off in Settings).
        Haptics.Vibrate();

        UpdateDisplay();

        if (currentHealth <= 0)
        {
            gameEnded = true;

            // Save this run to the player profile and leaderboard.
            SaveFinalResults();
            PlayerDataManager.RecordRun(score, "GAME OVER", false);

            SceneManager.LoadScene("GameOver");
        }
    }

    public bool AllMissionObjectivesComplete()
    {
        return rescuedResidents >= requiredResidents &&
               collectedSupplies >= requiredSupplies;
    }

    public void CompleteMission()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        SaveFinalResults();

        // Save this run to the player profile and leaderboard.
        PlayerDataManager.RecordRun(
            score,
            MissionReportUI.GetFinalRank(),
            true
        );

        SceneManager.LoadScene("MissionComplete");
    }

    // Copies the results into static values so the next scene
    // (MissionComplete or GameOver) can read them.
    private void SaveFinalResults()
    {
        FinalScore = score;

        FinalResidents = rescuedResidents;
        FinalRequiredResidents = requiredResidents;

        FinalSupplies = collectedSupplies;
        FinalRequiredSupplies = requiredSupplies;

        FinalTrash = collectedTrash;
        FinalRequiredTrash = requiredTrash;

        FinalHazardsTouched = hazardsTouched;
        FinalHealth = currentHealth;
    }

    private void UpdateDisplay()
    {
        // Error handling: skip any text box that is not assigned
        // in the Inspector instead of crashing the game.
        if (scoreText != null)
            scoreText.text = "SCORE: " + score;

        if (rescuedText != null)
            rescuedText.text =
                "RESCUED: " + rescuedResidents + "/" + requiredResidents;

        if (suppliesText != null)
            suppliesText.text =
                "SUPPLIES: " + collectedSupplies + "/" + requiredSupplies;

        if (healthText != null)
            healthText.text = "HEALTH: " + currentHealth;

        if (trashText != null)
        {
            trashText.text =
                "TRASH: " + collectedTrash + "/" + requiredTrash;
        }
    }
}