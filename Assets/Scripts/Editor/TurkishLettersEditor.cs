using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>Shows ş, ğ and İ correctly in the Scene and Game views while editing, too.</summary>
[InitializeOnLoad]
public static class TurkishLettersEditor
{
    static TurkishLettersEditor()
    {
        EditorSceneManager.sceneOpened += (_, _) => EditorApplication.delayCall += TurkishLetters.AttachAll;
        EditorApplication.hierarchyChanged += TurkishLetters.AttachAll;
        EditorApplication.delayCall += TurkishLetters.AttachAll;
    }
}
