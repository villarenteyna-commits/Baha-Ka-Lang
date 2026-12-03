using System;
using UnityEngine;

// ------------------------------------------------------------
// GameSettings
// Stores the player's settings (music volume, sound volume,
// vibration) in PlayerPrefs so they are kept after the app
// closes. AudioManager listens to OnSettingsChanged and
// updates the volume immediately.
// ------------------------------------------------------------
public static class GameSettings
{
    private const string MusicKey = "Settings_MusicVolume";
    private const string SoundKey = "Settings_SoundVolume";
    private const string VibrationKey = "Settings_Vibration";

    public static event Action OnSettingsChanged;

    public static float MusicVolume
    {
        get { return PlayerPrefs.GetFloat(MusicKey, 1f); }
        set { PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value)); Changed(); }
    }

    public static float SoundVolume
    {
        get { return PlayerPrefs.GetFloat(SoundKey, 1f); }
        set { PlayerPrefs.SetFloat(SoundKey, Mathf.Clamp01(value)); Changed(); }
    }

    public static bool VibrationOn
    {
        get { return PlayerPrefs.GetInt(VibrationKey, 1) == 1; }
        set { PlayerPrefs.SetInt(VibrationKey, value ? 1 : 0); Changed(); }
    }

    private static void Changed()
    {
        PlayerPrefs.Save();
        OnSettingsChanged?.Invoke();
    }
}

// ------------------------------------------------------------
// Haptics
// Short phone vibration used as feedback when the player gets
// hurt. Does nothing in the editor or if vibration is off.
// ------------------------------------------------------------
public static class Haptics
{
    public static void Vibrate()
    {
        if (!GameSettings.VibrationOn)
            return;

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        Handheld.Vibrate();
#endif
    }
}
