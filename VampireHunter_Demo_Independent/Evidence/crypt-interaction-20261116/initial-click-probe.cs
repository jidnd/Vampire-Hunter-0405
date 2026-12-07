using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;
[InitializeOnLoad]
public static class CryptClickProbe
{
    public const string Root="Evidence/crypt-interaction-20261116";
    static CryptClickProbe(){EditorApplication.playModeStateChanged+=State;}
    public static void Run(){EditorSceneManager.OpenScene(CryptBuilder.ScenePath);UnityEngine.Object.FindObjectOfType<CryptChapter>().autoLoad=false;SessionState.SetBool("Crypt.ClickProbe",true);EditorApplication.isPlaying=true;}
    static void State(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.ClickProbe",false))return;SessionState.SetBool("Crypt.ClickProbe",false);new GameObject("Temporary click diagnosis").AddComponent<CryptClickProbeDriver>();}
}
public sealed class CryptClickProbeDriver:MonoBehaviour
{
    CryptChapter chapter;DemoMovement movement;List<string> rows=new List<string>();
    IEnumerator Start()
    {
        yield return null;chapter=FindObjectOfType<CryptChapter>();movement=chapter.GetComponent<DemoMovement>();Directory.CreateDirectory(CryptClickProbe.Root);chapter.saveDirectoryOverride=Path.GetFullPath(CryptClickProbe.Root+"/probe-save");
        var run=Run();while(true){object next;try{if(!run.MoveNext())break;next=run.Current;}catch(Exception e){rows.Add("ERROR "+e);Finish(1);yield break;}yield return next;}Finish(0);
    }
    IEnumerator Run()
    {
        int index=0;foreach(var sample in new[]{
            new[]{new Vector3(0,0,18.8f),new Vector3(0,.4f,21)},
            new[]{new Vector3(0,0,16),new Vector3(0,.4f,21)},
            new[]{new Vector3(0,0,18.8f),new Vector3(1.9f,.055f,21)},
            new[]{new Vector3(-2.4f,0,8),new Vector3(-2.4f,.24f,10)},
            new[]{new Vector3(-2.4f,0,5),new Vector3(-2.4f,.24f,10)},
            new[]{new Vector3(-2.4f,0,8),new Vector3(-1.55f,.16f,10)}})
        {
            chapter.SetPreset(index<3?0:1);if(index>=3){chapter.progress.echoAttuned=false;chapter.ApplyWorld();}chapter.Warp(sample[0]);yield return null;yield return null;Physics.SyncTransforms();
            var camera=Camera.main;camera.transform.position=chapter.transform.position+camera.GetComponent<DemoCamera>().offset;camera.transform.LookAt(chapter.transform.position);
            Vector2 pointer=camera.WorldToScreenPoint(sample[1]);var ray=camera.ScreenPointToRay(pointer);var hits=Physics.RaycastAll(ray,200).OrderBy(x=>x.distance).ToArray();
            rows.Add("SAMPLE "+index+" actor="+chapter.transform.position+" target="+sample[1]+" hud="+chapter.IsHudPoint(pointer)+" hits="+string.Join(" -> ",hits.Select(h=>h.collider.name+"["+(h.collider.GetComponent<DemoInteractable>()?"interactable":"solid")+"]")));
            bool accepted=movement.TryWorldClick(pointer);var pending=typeof(DemoMovement).GetField("interaction",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(movement) as DemoInteractable;
            rows.Add("selected="+(pending?pending.name:"none")+" accepted="+accepted+" nav="+chapter.GetComponent<NavMeshAgent>().pathStatus);
            yield return new WaitForSecondsRealtime(1.5f);rows.Add("after action="+chapter.Action+" infected="+chapter.progress.infected+" attuned="+chapter.progress.echoAttuned+" message="+movement.message);
            var presentation=camera.GetComponent<DemoPresentation>();if(presentation.IsPlaying){presentation.Cancel();yield return null;yield return null;yield return null;}index++;
        }
    }
    void Finish(int exit){File.WriteAllText(CryptClickProbe.Root+"/click-probe.txt",string.Join("\n",rows)+"\nExit="+exit);EditorApplication.Exit(exit);}
}
