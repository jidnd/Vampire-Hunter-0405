using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VampireHunter.Crypt;
[InitializeOnLoad]
public static class CryptFunctionalFixVerification
{
    public const string Evidence="Evidence/functional-fixes-20261207";
    static CryptFunctionalFixVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var c=UnityEngine.Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;c.saveDirectoryOverride=Path.GetFullPath(Evidence+"/editor/isolated-saves");c.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("Crypt.FunctionalFix.Verify",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.FunctionalFix.Verify",false))return;
        SessionState.SetBool("Crypt.FunctionalFix.Verify",false);new GameObject("Functional fix verification").AddComponent<CryptFunctionalFixReview>().Output=Path.GetFullPath(Evidence+"/editor");
    }
    public static void BuildPlayerBatch()
    {
        try
        {
            string output=Path.GetFullPath("Builds/CryptFunctionalFixes_20261207/VampireHunter_Crypt.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));Directory.CreateDirectory(Evidence);CryptBuildProfile.Validate();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{CryptBuilder.ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            File.WriteAllText(Evidence+"/build-player.txt",report.summary.result+"\nErrors="+report.summary.totalErrors+"\nWarnings="+report.summary.totalWarnings+"\nOutput="+output);EditorApplication.Exit(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded?0:1);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
