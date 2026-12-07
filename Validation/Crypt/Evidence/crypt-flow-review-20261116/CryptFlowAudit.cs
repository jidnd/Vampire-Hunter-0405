using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptFlowAudit
{
    public const string Root="Evidence/crypt-flow-review-20261116";
    static CryptFlowAudit(){EditorApplication.playModeStateChanged+=State;}
    public static void Run()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        UnityEngine.Object.FindObjectOfType<CryptChapter>().autoLoad=false;
        SessionState.SetBool("Crypt.FlowAudit",true);EditorApplication.isPlaying=true;
    }
    static void State(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.FlowAudit",false))return;
        SessionState.SetBool("Crypt.FlowAudit",false);new GameObject("Read-only flow audit").AddComponent<CryptFlowAuditDriver>();
    }
}
public sealed class CryptFlowAuditDriver:MonoBehaviour
{
    List<string> rows=new List<string>();CryptChapter chapter;DemoPresentation presentation;CryptCinematics sequence;
    void Record(string label,string value){rows.Add(label+"="+value);Debug.Log("FLOW AUDIT "+label+"="+value);}
    IEnumerator Start()
    {
        yield return null;chapter=FindObjectOfType<CryptChapter>();presentation=Camera.main.GetComponent<DemoPresentation>();sequence=Camera.main.GetComponent<CryptCinematics>();
        Directory.CreateDirectory(CryptFlowAudit.Root);chapter.saveDirectoryOverride=Path.GetFullPath(CryptFlowAudit.Root+"/isolated-save");
        var checks=Checks();while(true){object next;try{if(!checks.MoveNext())break;next=checks.Current;}catch(Exception e){rows.Add("AUDIT ERROR "+e);Finish(1);yield break;}yield return next;}
        Finish(0);
    }
    IEnumerator Checks()
    {
        chapter.SetPreset(1);yield return null;chapter.Warp(new Vector3(0,0,31));yield return null;
        chapter.autoLoad=true;chapter.TogglePreparation();
        Record("MenuStartVisibleOutsideArena",(!chapter.progress.InCombat && chapter.progress.infected && !chapter.progress.cleared && Vector3.Distance(chapter.transform.position,chapter.preparationSpawn.position)<7).ToString());
        Record("OutsidePlayerZ",chapter.transform.position.z.ToString("F3"));Record("ArenaGateZ",chapter.arenaGate.transform.position.z.ToString("F3"));
        Record("FirstStartPlaysReveal",(!chapter.BeginBattle() && sequence.Current==CryptSequence.Guardian).ToString());
        presentation.Skip();yield return null;yield return null;yield return null;
        chapter.TogglePreparation();Record("SecondStartAcceptedOutsideArena",chapter.BeginBattle().ToString());
        yield return new WaitForSeconds(1);
        var route=new NavMeshPath();bool calculated=chapter.GetComponent<NavMeshAgent>().CalculatePath(chapter.preparationSpawn.position,route);
        Record("OutsideToPreparationAfterGateClosed",calculated+" / "+route.status);
        Record("GateActiveWhilePlayerOutside",(chapter.progress.InCombat && chapter.arenaGate.activeSelf && chapter.transform.position.z<33.4f).ToString());
        var start=chapter.transform.position+Vector3.up;var end=chapter.preparationSpawn.position+Vector3.up;
        Record("PhysicalBlockingObject",Physics.Linecast(start,end,out var hit)?hit.collider.name:"none");
        chapter.autoLoad=false;chapter.SetPreset(0);chapter.Warp(new Vector3(0,0,18.8f));chapter.Interact("seal");
        yield return new WaitForSecondsRealtime(3.5f);presentation.SetPaused(true);yield return null;yield return null;
        var sound=chapter.GetComponent<CryptSoundscape>();var field=typeof(CryptSoundscape).GetField("heart",BindingFlags.Instance|BindingFlags.NonPublic);var heart=(AudioSource)field.GetValue(sound);
        int before=heart.timeSamples;yield return new WaitForSecondsRealtime(.2f);
        Record("PresentationPaused",presentation.Paused.ToString());Record("ExistingHeartbeatIsPlayingWhilePaused",heart.isPlaying.ToString());
        Record("ExistingHeartbeatSamplesAdvancedWhilePaused",(heart.timeSamples!=before).ToString());
        Record("OwnCinematicSourcesPaused",(!Array.Exists(Camera.main.GetComponents<AudioSource>(),x=>x.isPlaying)).ToString());
        presentation.Cancel();yield return null;yield return null;yield return null;
        chapter.SetPreset(1);chapter.elite.enabled=false;chapter.autoLoad=false;
        // Exercise the production interaction range on the clear-to-altar route without modifying world data.
        chapter.progress.cleared=true;chapter.progress.phase="Cleared";chapter.ApplyWorld();
        var fragment=chapter.fragmentObject.GetComponent<DemoInteractable>();
        chapter.Warp(new Vector3(0,0,50));yield return null;
        Record("FragmentInteractionRange",fragment.range.ToString("F3"));Record("FragmentHeight",fragment.transform.position.y.ToString("F3"));
        chapter.SetPreset(0);
    }
    void Finish(int code){File.WriteAllText(CryptFlowAudit.Root+"/audit.txt",string.Join("\n",rows)+"\nExit="+code);EditorApplication.Exit(code);}
}
