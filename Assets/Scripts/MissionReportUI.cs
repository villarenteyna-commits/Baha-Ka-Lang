using TMPro;
using UnityEngine;

public class MissionReportUI : MonoBehaviour
{
    [Header("Report Text")]
    [SerializeField] private TMP_Text reportText;
    [SerializeField] private TMP_Text rankText;

    private void Start()
    {
        DisplayMissionReport();
    }

    private void DisplayMissionReport()
    {
        if (reportText == null || rankText == null)
        {
            Debug.LogWarning("MissionReportUI: Report Text or Rank Text is not assigned.");
            return;
        }

        reportText.text =
            "Residents Rescued: " +
            GameManager.FinalResidents + "/" +
            GameManager.FinalRequiredResidents + "\n\n" +

            "Supplies Collected: " +
            GameManager.FinalSupplies + "/" +
            GameManager.FinalRequiredSupplies + "\n\n" +

            "Trash Collected: " +
            GameManager.FinalTrash + "/" +
            GameManager.FinalRequiredTrash + "\n\n" +

            "Hazards Touched: " +
            GameManager.FinalHazardsTouched + "\n\n" +

            "Final Score: " +
            GameManager.FinalScore;

        rankText.text = GetFinalRank();
    }

    // Public + static so GameManager can also use it when
    // saving the run to the leaderboard.
    public static string GetFinalRank()
    {
        int trash = GameManager.FinalTrash;
        int hazards = GameManager.FinalHazardsTouched;
        int health = GameManager.FinalHealth;

        if (trash >= 8 && hazards == 0 && health == 3)
        {
            return "BAYANIHAN HERO";
        }

        if (trash >= 5 && hazards <= 2)
        {
            return "CERTIFIED RESCUER";
        }

        if (health >= 2)
        {
            return "LUTANG PERO LABAN";
        }

        if (health == 1 && hazards <= 4)
        {
            return "NEEDS MORE TRAINING";
        }

        return "IKAW ANG KAILANGANG I-RESCUE";
    }
}