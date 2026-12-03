using System;
using System.Collections.Generic;
using UnityEngine;

// ------------------------------------------------------------
// PlayerDataManager
// The game's player-data component (PT5).
// Saves the player's profile, high score, and a local Top 5
// leaderboard on the device using PlayerPrefs + JSON.
//
// Every load and save is wrapped in try/catch, so damaged or
// missing save data never crashes the game. It just starts
// with a fresh profile instead.
// ------------------------------------------------------------

[Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int score;
    public string rank;
    public bool missionCompleted;
    public string date;
}

[Serializable]
public class PlayerProfile
{
    public string playerName = "Rescuer";
    public int highScore;
    public int gamesPlayed;
    public int missionsCompleted;
    public List<LeaderboardEntry> leaderboard = new List<LeaderboardEntry>();
}

public static class PlayerDataManager
{
    private const string SaveKey = "BayanihanRescue_PlayerProfile";
    private const int MaxLeaderboardEntries = 5;
    private const int MaxNameLength = 12;

    private static PlayerProfile profile;

    // True after the last run beat the old high score.
    public static bool LastRunWasNewHighScore { get; private set; }

    // Loads the profile the first time it is needed.
    public static PlayerProfile Profile
    {
        get
        {
            if (profile == null)
                Load();

            return profile;
        }
    }

    public static void Load()
    {
        try
        {
            string json = PlayerPrefs.GetString(SaveKey, "");

            profile = string.IsNullOrEmpty(json)
                ? new PlayerProfile()
                : JsonUtility.FromJson<PlayerProfile>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Save data could not be read. Starting fresh. " + e.Message);
            profile = null;
        }

        // Repair anything missing or invalid.
        if (profile == null)
            profile = new PlayerProfile();

        if (profile.leaderboard == null)
            profile.leaderboard = new List<LeaderboardEntry>();

        profile.playerName = CleanName(profile.playerName);
    }

    public static void Save()
    {
        try
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Profile));
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Save data could not be written. " + e.Message);
        }
    }

    // Returns false if the name is empty after cleaning.
    public static bool SetPlayerName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            return false;

        Profile.playerName = CleanName(newName);
        Save();
        return true;
    }

    // Called by GameManager when a run ends (win or game over).
    public static void RecordRun(int score, string rank, bool missionCompleted)
    {
        PlayerProfile p = Profile;

        p.gamesPlayed++;

        if (missionCompleted)
            p.missionsCompleted++;

        LastRunWasNewHighScore = score > p.highScore;

        if (LastRunWasNewHighScore)
            p.highScore = score;

        p.leaderboard.Add(new LeaderboardEntry
        {
            playerName = p.playerName,
            score = Mathf.Max(score, 0),
            rank = rank,
            missionCompleted = missionCompleted,
            date = DateTime.Now.ToString("MMM dd")
        });

        // Highest score first, keep only the Top 5.
        p.leaderboard.Sort((a, b) => b.score.CompareTo(a.score));

        if (p.leaderboard.Count > MaxLeaderboardEntries)
            p.leaderboard.RemoveRange(
                MaxLeaderboardEntries,
                p.leaderboard.Count - MaxLeaderboardEntries);

        Save();
    }

    public static void ResetAllData()
    {
        profile = new PlayerProfile();
        Save();
    }

    // Trims the name, removes symbols, and limits the length.
    private static string CleanName(string rawName)
    {
        if (string.IsNullOrWhiteSpace(rawName))
            return "Rescuer";

        string result = "";

        foreach (char c in rawName.Trim())
        {
            if (char.IsLetterOrDigit(c) || c == ' ' || c == '_')
                result += c;
        }

        if (result.Length > MaxNameLength)
            result = result.Substring(0, MaxNameLength);

        return string.IsNullOrWhiteSpace(result) ? "Rescuer" : result.Trim();
    }
}
