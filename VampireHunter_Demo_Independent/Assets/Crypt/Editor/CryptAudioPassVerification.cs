using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VampireHunter.Crypt;
[InitializeOnLoad]
public static class CryptAudioPassVerification
{
    static CryptAudioPassVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);var c=Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;c.saveDirectoryOverride=Path.GetFullPath(CryptAudioPass.Evidence+"/editor/isolated-saves");c.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("Crypt.AudioPass.Verify",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.AudioPass.Verify",false))return;
        SessionState.SetBool("Crypt.AudioPass.Verify",false);new GameObject("Audio integration verification").AddComponent<CryptAudioPassReview>().Output=Path.GetFullPath(CryptAudioPass.Evidence+"/editor");
    }
}
