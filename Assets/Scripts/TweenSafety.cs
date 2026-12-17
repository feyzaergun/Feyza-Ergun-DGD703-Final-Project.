using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

/// <summary>
/// Keeps DOTween from ever animating an object that was destroyed:
/// right before a scene changes every tween of that scene is stopped (only tweens marked
/// with <see cref="PersistentId"/>, like the music fade, live on), and after the change
/// any leftover tween whose target is gone is removed.
/// </summary>
public static class TweenSafety
{
    /// <summary>Id for tweens on objects that survive scene changes (DontDestroyOnLoad).</summary>
    public const string PersistentId = "Persistent";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        // Every screen has many idle animations (stars, bats, pumpkins...) plus effects: reserve room up front
        // so DOTween never has to grow its pools mid-game (that is what the "Max Tweens reached" warning means).
        DOTween.SetTweensCapacity(1000, 250);
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private static void OnSceneUnloaded(Scene scene) => DOTween.Validate();

    /// <summary>Call right before loading another scene.</summary>
    public static void KillSceneTweens() => DOTween.KillAll(false, PersistentId);

    public static void LoadScene(string sceneName)
    {
        KillSceneTweens();
        SceneManager.LoadScene(sceneName);
    }

    public static void LoadScene(int buildIndex)
    {
        KillSceneTweens();
        SceneManager.LoadScene(buildIndex);
    }
}
