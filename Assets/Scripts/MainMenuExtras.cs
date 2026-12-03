using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// ------------------------------------------------------------
// MainMenuExtras
// Adds four buttons to the Main Menu (top-right corner):
//   PLAYER      - enter/change player name, see your stats
//   SETTINGS    - music volume, sound volume, vibration, reset
//   LEADERBOARD - local Top 5 scores saved on this device
//   CREDITS     - credits and AI / third-party acknowledgements
// Created automatically by ExtrasBootstrap when MainMenu loads.
// ------------------------------------------------------------
public class MainMenuExtras : MonoBehaviour
{
    // Edit this text to update the Credits screen.
    private const string CreditsText =
        "<b>BAHA KA LANG: BAYANIHAN RESCUE</b>\n" +
        "Theme: Disaster Risk Reduction and Management\n\n" +
        "<b>Game design, programming and level design</b>\n" +
        "Louisse Glaze C. Villarente\n\n" +
        "<b>Third-party resources</b>\n" +
        "Engine: Unity 6 with TextMesh Pro\n" +
        "Font: Pixelify Sans (SIL Open Font License)\n" +
        "Sound effects: \"Computer Mouse Click\" and \"Marimba Game Over\" by Universfield (Pixabay)\n" +
        "Background music: BackGroundMusic.mp3\n\n" +
        "<b>AI-assisted resources</b>\n" +
        "Some background and artwork images were generated with ChatGPT (OpenAI) and edited for the game.\n" +
        "Player profile, leaderboard, settings and credits code was written with help from Claude (Anthropic), then reviewed and tested by the developer.";

    private RectTransform canvas; // container inside the Main Menu Canvas
    private TMP_Text greetingText;

    private GameObject playerPopup;
    private GameObject settingsPopup;
    private GameObject leaderboardPopup;
    private GameObject creditsPopup;

    private TMP_Text playerStatsText;
    private TMP_Text playerErrorText;
    private TMP_InputField nameInput;
    private TMP_Text leaderboardText;
    private TMP_Text vibrationLabel;
    private TMP_Text resetLabel;
    private bool resetArmed;

    private void Start()
    {
        canvas = UIFactory.CreateRootInSceneCanvas("MainMenuExtras");

        // Put the new buttons in the same column and style as
        // START MISSION / HOW TO PLAY / EXIT. If those buttons are
        // missing for some reason, fall back to corner buttons.
        if (!ArrangeMenuColumn())
            BuildCornerButtons();

        BuildGreeting();

        playerPopup = BuildPlayerPopup();
        settingsPopup = BuildSettingsPopup();
        leaderboardPopup = BuildLeaderboardPopup();
        creditsPopup = BuildCreditsPopup();

        CloseAll();
        RefreshGreeting();
    }

    // ---------- Main menu button column ----------

    // Layout of the menu column (Canvas reference size 1920x1080).
    // The column is measured from the BOTTOM of the screen, so it fits
    // on wide phones (20:9) as well as 16:9 screens.
    private const float ColumnBottomY = 82f;  // center of EXIT, from the bottom
    private const float ColumnStep = 54f;     // space between buttons
    private const float ButtonWidth = 480f;
    private const float ButtonHeight = 50f;
    private const float ButtonFontSize = 38f;

    // Makes one uniform column:
    // START MISSION, HOW TO PLAY, PLAYER, SETTINGS, LEADERBOARD, CREDITS, EXIT
    // The new buttons are copies of START MISSION, so they use exactly
    // the same font, color, size and click sound.
    private bool ArrangeMenuColumn()
    {
        Transform sceneCanvas = canvas.parent;
        RectTransform play = sceneCanvas.Find("PlayButtton") as RectTransform;
        RectTransform howTo = sceneCanvas.Find("InstructionsButton") as RectTransform;
        RectTransform exit = sceneCanvas.Find("ExitButton") as RectTransform;

        if (play == null || howTo == null || exit == null)
            return false;

        // Make the title logo a little smaller and higher to make room.
        RectTransform logo = sceneCanvas.Find("TitleLogo") as RectTransform;
        if (logo != null)
        {
            logo.sizeDelta *= 0.8f;
            logo.anchoredPosition = new Vector2(logo.anchoredPosition.x, -305f);
        }

        RectTransform player = CopyMenuButton(play, "PLAYER", () => RequestOpen(playerPopup));
        RectTransform settings = CopyMenuButton(play, "SETTINGS", () => RequestOpen(settingsPopup));
        RectTransform leaderboard = CopyMenuButton(play, "LEADERBOARD", () => RequestOpen(leaderboardPopup));
        RectTransform credits = CopyMenuButton(play, "CREDITS", () => RequestOpen(creditsPopup));

        RectTransform[] column = { play, howTo, player, settings, leaderboard, credits, exit };

        for (int i = 0; i < column.Length; i++)
        {
            // Keep the original three buttons in the same parent as the new
            // ones so they all line up and draw below the popups.
            column[i].SetParent(canvas, false);

            // Last button (EXIT) is lowest; each one above is ColumnStep higher.
            int fromBottom = column.Length - 1 - i;
            PlaceMenuButton(column[i], ColumnBottomY + fromBottom * ColumnStep);
        }

        return true;
    }

    private RectTransform CopyMenuButton(RectTransform source, string label, UnityEngine.Events.UnityAction onClick)
    {
        GameObject copy = Instantiate(source.gameObject, canvas);
        copy.name = label + "Button";

        Button button = copy.GetComponent<Button>();

        // Turn off START MISSION's PlayGame() call that was copied with it,
        // then add this button's own action. (ButtonSound still plays.)
        for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            button.onClick.SetPersistentListenerState(i, UnityEngine.Events.UnityEventCallState.Off);

        button.onClick.AddListener(onClick);

        TMP_Text text = copy.GetComponentInChildren<TMP_Text>();
        if (text != null)
            text.text = label;

        return (RectTransform)copy.transform;
    }

    // Gives every menu button the same size, position and text layout.
    private void PlaceMenuButton(RectTransform button, float y)
    {
        button.anchorMin = button.anchorMax = new Vector2(0.5f, 0f);
        button.pivot = new Vector2(0.5f, 0.5f);
        button.sizeDelta = new Vector2(ButtonWidth, ButtonHeight);
        button.anchoredPosition = new Vector2(0f, y);

        // Invisible but still clickable over the whole button area.
        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            Color c = image.color;
            image.color = new Color(c.r, c.g, c.b, 0f);
            image.enabled = true;
        }

        TMP_Text text = button.GetComponentInChildren<TMP_Text>();
        if (text != null)
        {
            RectTransform t = text.rectTransform;
            t.anchorMin = Vector2.zero;
            t.anchorMax = Vector2.one;
            t.offsetMin = Vector2.zero;
            t.offsetMax = Vector2.zero;
            text.enableAutoSizing = false;
            text.fontSize = ButtonFontSize;
            text.alignment = TextAlignmentOptions.Center;

            // Thin dark outline so every label stays readable over the
            // bright water and waves of the background.
            text.outlineWidth = 0.18f;
            text.outlineColor = new Color32(10, 40, 48, 255);
        }
    }

    // ---------- Corner buttons (fallback) and greeting ----------

    private void BuildCornerButtons()
    {
        RectTransform column = UIFactory.CreateRect(canvas.transform, "ExtrasButtons");
        column.anchorMin = column.anchorMax = new Vector2(1, 1);
        column.pivot = new Vector2(1, 1);
        column.anchoredPosition = new Vector2(-30, -30);
        column.sizeDelta = new Vector2(280, 340);

        VerticalLayoutGroup layout = column.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 12;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;

        UIFactory.CreateButton(column, "PLAYER", () => RequestOpen(playerPopup));
        UIFactory.CreateButton(column, "SETTINGS", () => RequestOpen(settingsPopup));
        UIFactory.CreateButton(column, "LEADERBOARD", () => RequestOpen(leaderboardPopup));
        UIFactory.CreateButton(column, "CREDITS", () => RequestOpen(creditsPopup));
    }

    private void BuildGreeting()
    {
        RectTransform box = UIFactory.CreateRect(canvas.transform, "Greeting");
        box.anchorMin = box.anchorMax = new Vector2(0, 1);
        box.pivot = new Vector2(0, 1);
        box.anchoredPosition = new Vector2(30, -30);
        box.sizeDelta = new Vector2(620, 110);
        box.gameObject.AddComponent<Image>().color = UIFactory.PanelColor;

        greetingText = UIFactory.CreateText(box, "", 32, TextAlignmentOptions.Left);
        RectTransform rt = (RectTransform)greetingText.transform;
        UIFactory.Stretch(rt);
        rt.offsetMin = new Vector2(24, 10);
        rt.offsetMax = new Vector2(-24, -10);
    }

    private void RefreshGreeting()
    {
        PlayerProfile p = PlayerDataManager.Profile;
        greetingText.text =
            "Mabuhay, <b>" + p.playerName + "</b>!\n" +
            "High Score: " + p.highScore;
    }

    // ---------- PLAYER ----------

    private GameObject BuildPlayerPopup()
    {
        RectTransform panel = UIFactory.CreatePopup(canvas.transform, "PlayerPopup", new Vector2(900, 720));

        UIFactory.CreateText(panel, "PLAYER PROFILE", 52, TextAlignmentOptions.Center, 70);
        UIFactory.CreateText(panel, "Your name (max 12 letters):", 30, TextAlignmentOptions.Left, 40);

        nameInput = UIFactory.CreateInputField(panel, PlayerDataManager.Profile.playerName, 12);

        playerErrorText = UIFactory.CreateText(panel, "", 26, TextAlignmentOptions.Center, 36);
        playerErrorText.color = new Color(1f, 0.55f, 0.45f);

        UIFactory.CreateButton(panel, "SAVE NAME", SaveName);

        playerStatsText = UIFactory.CreateText(panel, "", 32, TextAlignmentOptions.Center, 170);

        UIFactory.CreateButton(panel, "CLOSE", RequestClose);

        return panel.parent.gameObject;
    }

    private void RefreshPlayerPopup()
    {
        PlayerProfile p = PlayerDataManager.Profile;

        nameInput.text = p.playerName;
        playerErrorText.text = "";
        playerStatsText.text =
            "High Score: " + p.highScore + "\n" +
            "Games Played: " + p.gamesPlayed + "\n" +
            "Missions Completed: " + p.missionsCompleted;
    }

    private void SaveName()
    {
        // Error handling: an empty name is rejected with a message.
        if (!PlayerDataManager.SetPlayerName(nameInput.text))
        {
            playerErrorText.color = new Color(1f, 0.55f, 0.45f);
            playerErrorText.text = "Please type a name first.";
            return;
        }

        nameInput.text = PlayerDataManager.Profile.playerName;
        playerErrorText.color = new Color(0.6f, 1f, 0.6f);
        playerErrorText.text = "Saved!";
        RefreshGreeting();
    }

    // ---------- SETTINGS ----------

    private GameObject BuildSettingsPopup()
    {
        RectTransform panel = UIFactory.CreatePopup(canvas.transform, "SettingsPopup", new Vector2(900, 760));

        UIFactory.CreateText(panel, "SETTINGS", 52, TextAlignmentOptions.Center, 70);

        UIFactory.CreateText(panel, "Music Volume", 30, TextAlignmentOptions.Left, 40);
        UIFactory.CreateSlider(panel, GameSettings.MusicVolume, v => GameSettings.MusicVolume = v);

        UIFactory.CreateText(panel, "Sound Effects Volume", 30, TextAlignmentOptions.Left, 40);
        UIFactory.CreateSlider(panel, GameSettings.SoundVolume, v => GameSettings.SoundVolume = v);

        Button vibration = UIFactory.CreateButton(panel, "", ToggleVibration);
        vibrationLabel = vibration.GetComponentInChildren<TMP_Text>();

        Button reset = UIFactory.CreateButton(panel, "", ResetProgress);
        resetLabel = reset.GetComponentInChildren<TMP_Text>();

        UIFactory.CreateButton(panel, "CLOSE", RequestClose);

        return panel.parent.gameObject;
    }

    private void RefreshSettingsPopup()
    {
        vibrationLabel.text = "VIBRATION: " + (GameSettings.VibrationOn ? "ON" : "OFF");
        resetArmed = false;
        resetLabel.text = "RESET PROGRESS";
    }

    private void ToggleVibration()
    {
        GameSettings.VibrationOn = !GameSettings.VibrationOn;
        Haptics.Vibrate(); // quick test buzz when turned on
        RefreshSettingsPopup();
    }

    // Asks for a second tap before deleting saved progress.
    private void ResetProgress()
    {
        if (!resetArmed)
        {
            resetArmed = true;
            resetLabel.text = "TAP AGAIN TO CONFIRM";
            return;
        }

        PlayerDataManager.ResetAllData();
        resetArmed = false;
        resetLabel.text = "PROGRESS RESET!";
        RefreshGreeting();
    }

    // ---------- LEADERBOARD ----------

    private GameObject BuildLeaderboardPopup()
    {
        RectTransform panel = UIFactory.CreatePopup(canvas.transform, "LeaderboardPopup", new Vector2(1000, 720));

        UIFactory.CreateText(panel, "TOP 5 RESCUERS", 52, TextAlignmentOptions.Center, 70);
        leaderboardText = UIFactory.CreateText(panel, "", 32, TextAlignmentOptions.Left, 440);
        UIFactory.CreateButton(panel, "CLOSE", RequestClose);

        return panel.parent.gameObject;
    }

    private void RefreshLeaderboard()
    {
        var entries = PlayerDataManager.Profile.leaderboard;

        if (entries.Count == 0)
        {
            leaderboardText.alignment = TextAlignmentOptions.Center;
            leaderboardText.text = "\n\nNo scores yet.\nPlay a mission to get on the board!";
            return;
        }

        leaderboardText.alignment = TextAlignmentOptions.Left;
        string text = "";

        for (int i = 0; i < entries.Count; i++)
        {
            LeaderboardEntry e = entries[i];
            string result = e.missionCompleted ? e.rank : "Game Over";

            text += (i + 1) + ". <b>" + e.playerName + "</b>  -  " + e.score + " pts\n" +
                    "    <size=24>" + result + "  (" + e.date + ")</size>\n";
        }

        leaderboardText.text = text;
    }

    // ---------- CREDITS ----------

    private GameObject BuildCreditsPopup()
    {
        RectTransform panel = UIFactory.CreatePopup(canvas.transform, "CreditsPopup", new Vector2(1400, 940));

        UIFactory.CreateText(panel, "CREDITS", 52, TextAlignmentOptions.Center, 70);
        UIFactory.CreateText(panel, CreditsText, 27, TextAlignmentOptions.Center, 680);
        UIFactory.CreateButton(panel, "CLOSE", RequestClose);

        return panel.parent.gameObject;
    }

    // ---------- Open / close ----------

    // Buttons call these instead of Open/CloseAll directly.
    // The popup is shown or hidden one frame later, after the
    // click has fully finished. Hiding the button that is being
    // clicked in the middle of the click can make the next click
    // get lost, so waiting one frame avoids that.
    private void RequestOpen(GameObject popup)
    {
        StartCoroutine(NextFrame(() => Open(popup)));
    }

    private void RequestClose()
    {
        StartCoroutine(NextFrame(CloseAll));
    }

    private IEnumerator NextFrame(System.Action action)
    {
        yield return null;

        // Clear the "selected" button so no hidden button stays selected.
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        action();
    }

    private void Open(GameObject popup)
    {
        CloseAll();

        if (popup == playerPopup) RefreshPlayerPopup();
        if (popup == settingsPopup) RefreshSettingsPopup();
        if (popup == leaderboardPopup) RefreshLeaderboard();

        popup.SetActive(true);
    }

    private void CloseAll()
    {
        playerPopup.SetActive(false);
        settingsPopup.SetActive(false);
        leaderboardPopup.SetActive(false);
        creditsPopup.SetActive(false);
    }
}
