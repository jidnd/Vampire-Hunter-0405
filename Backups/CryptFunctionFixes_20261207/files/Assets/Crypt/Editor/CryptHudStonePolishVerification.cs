using System.IO;
using UnityEditor;
using UnityEngine;
using VampireHunter.Crypt;
[InitializeOnLoad]
public static class CryptHudStonePolishVerification
{
    static CryptHudStonePolishVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        CryptHudStonePolishPass.ApplyMenu();CryptHudStonePolishPass.ApplyToOpenScene();
        var chapter=Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;chapter.saveDirectoryOverride=Path.GetFullPath(CryptHudStonePolishPass.Evidence+"/editor-saves");chapter.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("Crypt.HudStone.Verify",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.HudStone.Verify",false))return;
        SessionState.SetBool("Crypt.HudStone.Verify",false);new GameObject("HUD and stone verification").AddComponent<CryptHudStonePolishReview>().Output=Path.GetFullPath(CryptHudStonePolishPass.Evidence+"/editor");
    }
}
