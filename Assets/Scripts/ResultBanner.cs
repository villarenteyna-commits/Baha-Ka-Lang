using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ------------------------------------------------------------
// ResultBanner
// Shows the score and saved high score at the top of the
// GameOver and MissionComplete screens.
// Created automatically by ExtrasBootstrap.
// ------------------------------------------------------------
public class ResultBanner : MonoBehaviour
{
    private void Start()
    {
        Canvas canvas = UIFactory.CreateOverlayCanvas("ResultBannerCanvas", 50);

        RectTransform box = UIFactory.CreateRect(canvas.transform, "ResultBanner");
        box.anchorMin = box.anchorMax = new Vector2(0.5f, 1f);
        box.pivot = new Vector2(0.5f, 1f);
        box.anchoredPosition = new Vector2(0, -20);
        box.sizeDelta = new Vector2(760, 90);
        box.gameObject.AddComponent<Image>().color = UIFactory.PanelColor;

        string text;

        if (PlayerDataManager.LastRunWasNewHighScore)
        {
            text = "<color=#FFD24A>NEW HIGH SCORE!</color>  " + GameManager.FinalScore;
        }
        else
        {
            text = "Score: " + GameManager.FinalScore +
                   "     Best: " + PlayerDataManager.Profile.highScore;
        }

        TMP_Text label = UIFactory.CreateText(box, text, 40);
        UIFactory.Stretch((RectTransform)label.transform);
    }
}
