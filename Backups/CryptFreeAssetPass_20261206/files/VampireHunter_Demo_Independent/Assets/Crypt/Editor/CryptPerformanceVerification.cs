using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptPerformanceVerification
{
    public const string Evidence="Evidence/crypt-visual-20261108";
    static CryptPerformanceVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void RunBaseline()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        UnityEngine.Object.FindObjectOfType<CryptChapter>().autoLoad=false;
        SessionState.SetBool("CryptPerformance.Baseline",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("CryptPerformance.Baseline",false))return;
        SessionState.SetBool("CryptPerformance.Baseline",false);
        new GameObject("Performance baseline").AddComponent<CryptPerformanceBaselineDriver>();
    }
    public static IEnumerator Sample(string version)
    {
        Directory.CreateDirectory(Evidence);
        var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();
        chapter.saveDirectoryOverride=Path.GetFullPath(Evidence+"/performance-saves");
        var movement=chapter.GetComponent<DemoMovement>();var agent=chapter.GetComponent<NavMeshAgent>();
        chapter.GetComponent<SharedPlayerChapterBinding>().Bind(Camera.main);
        var camera=Camera.main;var old=camera.targetTexture;bool oldEnabled=camera.enabled;var rt=new RenderTexture(1440,900,24);camera.targetTexture=rt;camera.enabled=false;
        int oldVsync=QualitySettings.vSyncCount,oldLimit=Application.targetFrameRate;QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
        var report=new List<string>{"Unity "+Application.unityVersion+" / "+Application.platform,"GPU="+SystemInfo.graphicsDeviceName,"CPU="+SystemInfo.processorType,"1440x900 explicit Camera.Render once per sampled frame; uncapped WindowsEditor batch D3D11. Render-driven frame interval, not GPU-only time or standalone benchmark.","ActiveMeshRenderers="+UnityEngine.Object.FindObjectsOfType<MeshRenderer>().Count(r=>r.enabled),"Lights="+UnityEngine.Object.FindObjectsOfType<Light>().Length};
        try
        {
            for(int section=0;section<3;section++)
            {
                chapter.SetPreset(section==0?0:1);chapter.elite.enabled=false;
                if(section==1){chapter.progress.echoAttuned=false;chapter.ApplyWorld();}
                if(section==2){chapter.BeginBattle();chapter.elite.enabled=true;chapter.progress.bp=100;}
                Vector3[] route=section<2?new[]{new Vector3(-2.4f,0,10),new Vector3(0,0,18.5f),new Vector3(3,0,22)}:new[]{new Vector3(-6,0,39),new Vector3(0,0,43),new Vector3(6,0,49),new Vector3(0,0,50)};
                chapter.Warp(route[0]);movement.SelectEnemy(null);
                yield return new WaitForSecondsRealtime(1);
                var samples=new List<double>();int point=1;double start=Time.realtimeSinceStartupAsDouble,last=start;
                agent.SetDestination(route[point]);
                while(Time.realtimeSinceStartupAsDouble-start<8 || samples.Count<120)
                {
                    camera.Render();yield return null;double now=Time.realtimeSinceStartupAsDouble;samples.Add((now-last)*1000);last=now;
                    chapter.GetComponent<DemoHealth>().RestoreChapterHealth(100);
                    if(!agent.pathPending && agent.remainingDistance<.5f){point=(point+1)%route.Length;agent.SetDestination(route[point]);}
                    if(section==2 && chapter.BurstReady && string.IsNullOrEmpty(chapter.Action))
                    {chapter.progress.bp=100;chapter.TryBurst(chapter.ritual.transform.position);}
                }
                samples.Sort();double sum=samples.Sum();
                report.Add((section==0?"04-human":section==1?"04-infected":"05-AI-pulse-effects")+" frames="+samples.Count+" mean_ms="+(sum/samples.Count).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" median_ms="+samples[samples.Count/2].ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" p95_ms="+samples[(int)((samples.Count-1)*.95)].ToString("F2",System.Globalization.CultureInfo.InvariantCulture));
            }
        }
        finally{camera.targetTexture=old;camera.enabled=oldEnabled;rt.Release();UnityEngine.Object.Destroy(rt);QualitySettings.vSyncCount=oldVsync;Application.targetFrameRate=oldLimit;}
        // Reload the already-imported scene: this is a warm scene load, not application startup.
        double loadStart=Time.realtimeSinceStartupAsDouble;
        UnityEngine.Events.UnityAction<Scene,LoadSceneMode> isolateSave=(_,__)=>
        {
            var reloaded=UnityEngine.Object.FindObjectOfType<CryptChapter>();
            reloaded.autoLoad=false;reloaded.saveDirectoryOverride=Path.GetFullPath(Evidence+"/performance-saves");
        };
        SceneManager.sceneLoaded+=isolateSave;
        try{var reload=SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);while(!reload.isDone)yield return null;}
        finally{SceneManager.sceneLoaded-=isolateSave;}
        report.Add("WarmSceneReload_ms="+((Time.realtimeSinceStartupAsDouble-loadStart)*1000).ToString("F2",System.Globalization.CultureInfo.InvariantCulture));
        File.WriteAllLines(Path.Combine(Evidence,"performance-"+version+".txt"),report);
    }
}
public sealed class CryptPerformanceBaselineDriver:MonoBehaviour
{
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);yield return null;
        var sample=CryptPerformanceVerification.Sample("before");while(sample.MoveNext())yield return sample.Current;
        EditorApplication.Exit(0);
    }
}
