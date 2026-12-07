using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Profiling;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptScopedSoak
{
    static CryptScopedSoak(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;
        chapter.saveDirectoryOverride=Path.GetFullPath(CryptVerification.Evidence+"/soak-saves");
        SessionState.SetBool("Crypt.ScopedSoak",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.ScopedSoak",false))return;
        SessionState.SetBool("Crypt.ScopedSoak",false);new GameObject("Scoped stability verification").AddComponent<CryptScopedSoakDriver>();
    }
}
public sealed class CryptScopedSoakDriver:MonoBehaviour
{
    IEnumerator Start()
    {
        yield return null;var run=Sample();
        while(true)
        {
            object next;
            try{if(!run.MoveNext())break;next=run.Current;}
            catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);yield break;}
            yield return next;
        }
        EditorApplication.Exit(0);
    }
    IEnumerator Sample()
    {
        var chapter=FindObjectOfType<CryptChapter>();var camera=Camera.main;
        chapter.GetComponent<SharedPlayerChapterBinding>().Bind(camera);
        var agent=chapter.GetComponent<NavMeshAgent>();var health=chapter.GetComponent<DemoHealth>();
        int[,] sizes={{1280,720},{1440,900},{1920,1080}};
        var report=new List<string>{"Unity "+Application.unityVersion+" / "+Application.platform,
            "GPU="+SystemInfo.graphicsDeviceName,"CPU="+SystemInfo.processorType,
            "Three 45-second real-time samples, rendering the live follow camera once per frame at the stated texture size.",
            "04 exploration then 05 AI / ritual. Health and BP replenished in the performance harness only; not a difficulty test.",
            "Editor/offscreen workload; not standalone FPS, native HUD verification or long-duration endurance certification."};
        float previousLimit=Application.targetFrameRate;int oldVsync=QualitySettings.vSyncCount;QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
        try
        {
            for(int section=0;section<3;section++)
            {
                chapter.SetPreset(section==0?0:1);chapter.elite.enabled=section!=0;
                if(section!=0)chapter.BeginBattle();
                var route=section==0?new[]{new Vector3(-2.4f,0,10),new Vector3(0,0,18.5f),new Vector3(3,0,22)}
                    :new[]{new Vector3(-6,0,39),new Vector3(0,0,43),new Vector3(6,0,49),new Vector3(0,0,50)};
                chapter.Warp(route[0]);chapter.GetComponent<DemoMovement>().SelectEnemy(null);
                var target=new RenderTexture(sizes[section,0],sizes[section,1],24);var old=camera.targetTexture;bool wasEnabled=camera.enabled;
                camera.targetTexture=target;camera.enabled=false;
                long memoryBefore=Profiler.GetTotalAllocatedMemoryLong();int waypoint=1;agent.SetDestination(route[waypoint]);
                var intervals=new List<double>();double start=Time.realtimeSinceStartupAsDouble,last=start;int bursts=0,pathFailures=0;
                try
                {
                    while(Time.realtimeSinceStartupAsDouble-start<45)
                    {
                        if(!agent.isOnNavMesh)throw new Exception("Player left its navigation surface during soak");
                        health.RestoreChapterHealth(100);
                        if(!agent.pathPending && agent.remainingDistance<.5f)
                        {
                            waypoint=(waypoint+1)%route.Length;
                            if(!agent.SetDestination(route[waypoint]))pathFailures++;
                        }
                        if(section!=0 && chapter.BurstReady && string.IsNullOrEmpty(chapter.Action))
                        {chapter.progress.bp=100;if(chapter.TryBurst(chapter.ritual.transform.position))bursts++;}
                        camera.Render();yield return null;double now=Time.realtimeSinceStartupAsDouble;intervals.Add((now-last)*1000);last=now;
                    }
                    intervals.Sort();
                    report.Add(string.Format(CultureInfo.InvariantCulture,"{0}x{1} duration_s={2:F2} frames={3} mean_ms={4:F2} p95_ms={5:F2} allocated_before={6} allocated_after={7} path_failures={8} bursts={9} pulses={10}",
                        sizes[section,0],sizes[section,1],Time.realtimeSinceStartupAsDouble-start,intervals.Count,intervals.Average(),intervals[(int)((intervals.Count-1)*.95)],
                        memoryBefore,Profiler.GetTotalAllocatedMemoryLong(),pathFailures,bursts,chapter.ritual.CompletedPulses));
                }
                finally{camera.targetTexture=old;camera.enabled=wasEnabled;target.Release();Destroy(target);}
            }
        }
        finally{QualitySettings.vSyncCount=oldVsync;Application.targetFrameRate=(int)previousLimit;}
        report.Add("Exit=0");File.WriteAllLines(Path.Combine(CryptVerification.Evidence,"scoped-soak.txt"),report);
    }
}
