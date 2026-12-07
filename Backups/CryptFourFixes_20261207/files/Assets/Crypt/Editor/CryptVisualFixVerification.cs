using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VampireHunter.Crypt;

public static class CryptVisualFixVerification
{
    // Upgrade the existing authored scene without regenerating its world or resource GUIDs.
    public static void PrepareAndRun()
    {
        var scene = EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        CryptBuilder.ConfigureTelegraphMaterial(Object.FindObjectOfType<CryptChapter>());
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        SessionState.SetBool("CryptVerification.BuildPlayer", true);
        CryptVerification.Run();
    }
}
