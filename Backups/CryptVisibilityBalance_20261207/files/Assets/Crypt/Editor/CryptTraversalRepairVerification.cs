using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using VampireHunter.Crypt;
[InitializeOnLoad]
public static class CryptTraversalRepairVerification
{
    static CryptTraversalRepairVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        CryptTraversalRepairPass.ApplyMenu();
        var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;
        chapter.saveDirectoryOverride=Path.GetFullPath(CryptTraversalRepairPass.Evidence+"/editor-saves");chapter.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("Crypt.TraversalRepair.Verify",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.TraversalRepair.Verify",false))return;
        SessionState.SetBool("Crypt.TraversalRepair.Verify",false);
        new GameObject("Four playtest repairs runtime verification").AddComponent<CryptTraversalRepairReview>().Output=Path.GetFullPath(CryptTraversalRepairPass.Evidence+"/editor");
    }
}
