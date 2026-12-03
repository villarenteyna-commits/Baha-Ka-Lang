using UnityEngine;
using UnityEngine.SceneManagement;

// ------------------------------------------------------------
// ExtrasBootstrap
// Runs automatically when the game starts (no GameObject
// needed). Each time a scene loads, it adds the right extra UI:
//   MainMenu         -> MainMenuExtras
//   GameOver         -> ResultBanner
//   MissionComplete  -> ResultBanner
// ------------------------------------------------------------
public static class ExtrasBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        // Remove first so it is never added twice.
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        // The first scene is already loaded at this point.
        AddExtras(SceneManager.GetActiveScene().name);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AddExtras(scene.name);
    }

    private static void AddExtras(string sceneName)
    {
        switch (sceneName)
        {
            case "MainMenu":
                // Only add it if the scene does not have one yet.
                if (Object.FindAnyObjectByType<MainMenuExtras>() == null)
                    new GameObject("MainMenuExtras").AddComponent<MainMenuExtras>();
                break;

            case "GameOver":
            case "MissionComplete":
                if (Object.FindAnyObjectByType<ResultBanner>() == null)
                    new GameObject("ResultBanner").AddComponent<ResultBanner>();
                break;
        }
    }
}
