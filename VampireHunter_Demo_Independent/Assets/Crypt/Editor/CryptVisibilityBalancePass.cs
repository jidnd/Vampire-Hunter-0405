using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using VampireHunter.Crypt;
[InitializeOnLoad]
public static class CryptVisibilityBalancePass
{
    public const string Evidence="Evidence/visibility-balance-20261207";
    static CryptVisibilityBalancePass(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);var c=UnityEngine.Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;c.saveDirectoryOverride=Path.GetFullPath(Evidence+"/editor/isolated-saves");c.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("Crypt.VisibilityBalance.Verify",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("Crypt.VisibilityBalance.Traversal",false))
        {SessionState.SetBool("Crypt.VisibilityBalance.Traversal",false);new GameObject("Camera and battle regression").AddComponent<CryptTraversalRepairReview>().Output=Path.GetFullPath(Evidence+"/editor-traversal");return;}
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.VisibilityBalance.Verify",false))return;
        SessionState.SetBool("Crypt.VisibilityBalance.Verify",false);new GameObject("Visibility and guardian balance verification").AddComponent<CryptVisibilityBalanceReview>().Output=Path.GetFullPath(Evidence+"/editor");
    }
    public static void RunTraversal()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);var c=UnityEngine.Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;c.saveDirectoryOverride=Path.GetFullPath(Evidence+"/editor-traversal/isolated-saves");c.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("Crypt.VisibilityBalance.Traversal",true);EditorApplication.isPlaying=true;
    }
    public static void BuildPlayerBatch()
    {
        try
        {
            string output=Path.GetFullPath("Builds/CryptVisibilityBalance_20261207/VampireHunter_Crypt.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));CryptBuildProfile.Validate();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{CryptBuilder.ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            File.WriteAllText(Evidence+"/build-player.txt",report.summary.result+"\nErrors="+report.summary.totalErrors+"\nWarnings="+report.summary.totalWarnings+"\nOutput="+output);EditorApplication.Exit(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded?0:1);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
