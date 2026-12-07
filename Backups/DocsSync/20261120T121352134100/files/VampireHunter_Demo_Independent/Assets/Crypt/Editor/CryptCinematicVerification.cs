using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptCinematicVerification
{
    public const string Evidence="Evidence/crypt-ritual-echo-20261119";
    static CryptCinematicVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        CryptBuilder.BuildMenu();var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;
        SessionState.SetBool("Crypt.Cinematics.Verify",true);EditorApplication.isPlaying=true;
    }
    public static void RunFinal(){SessionState.SetBool("Crypt.Cinematics.FinalPipeline",true);Run();}
    public static void RunInteractions(){SessionState.SetBool("Crypt.Cinematics.InteractionsOnly",true);Run();}
    public static void RunSetPieces(){SessionState.SetBool("Crypt.Cinematics.SetPiecesOnly",true);Run();}
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetBool("Crypt.Cinematics.FinalPipeline",false))
        {SessionState.SetBool("Crypt.Cinematics.FinalPipeline",false);EditorApplication.delayCall+=CryptVerification.RunAll;return;}
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("Crypt.Cinematics.Verify",false))return;
        SessionState.SetBool("Crypt.Cinematics.Verify",false);new GameObject("Cinematic verification").AddComponent<CryptCinematicVerificationDriver>();
    }
}
public sealed partial class CryptCinematicVerificationDriver:MonoBehaviour
{
    readonly List<string> results=new List<string>();
    CryptChapter chapter;CryptCinematics sequence;DemoPresentation presentation;string root;bool interactionsOnly,setPiecesOnly;
    IEnumerator Start()
    {
        yield return null;chapter=FindObjectOfType<CryptChapter>();sequence=Camera.main.GetComponent<CryptCinematics>();presentation=Camera.main.GetComponent<DemoPresentation>();
        root=Path.GetFullPath(CryptCinematicVerification.Evidence);Directory.CreateDirectory(root);
        chapter.saveDirectoryOverride=Path.Combine(root,"test-saves",DateTime.UtcNow.Ticks.ToString());
        interactionsOnly=SessionState.GetBool("Crypt.Cinematics.InteractionsOnly",false);SessionState.SetBool("Crypt.Cinematics.InteractionsOnly",false);
        setPiecesOnly = SessionState.GetBool("Crypt.Cinematics.SetPiecesOnly", false);
        SessionState.SetBool("Crypt.Cinematics.SetPiecesOnly", false);
        var checks = setPiecesOnly ? SetPieceChecks() : interactionsOnly ? InteractionChecks() : Checks();
        while(true)
        {
            object next;
            try{if(!checks.MoveNext())break;next=checks.Current;}
            catch(Exception e){results.Add("FAIL "+e);Finish(1);yield break;}
            yield return next;
        }
        Finish(0);
    }
    void Check(bool yes,string label){if(!yes)throw new Exception(label);results.Add("PASS "+label);Debug.Log("CINEMATIC PASS "+label);}
    IEnumerator Watch(string name,bool checkCommit=false,bool checkPause=false)
    {
        int frame=0;float next=0;bool committedChecked=false,pauseChecked=false;
        string folder=Path.Combine(root,"frames",name);Directory.CreateDirectory(folder);
        while(presentation.IsPlaying)
        {
            if(checkPause && !pauseChecked && sequence.Seconds>=.6f)
            {
                pauseChecked=true;presentation.SetPaused(true);float progress=presentation.Progress;Vector3 pose=Camera.main.transform.position;
                yield return null;
                var animator=chapter.GetComponentInChildren<Animator>();float animationTime=animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                yield return new WaitForSecondsRealtime(.12f);
                Check(presentation.Progress==progress && Camera.main.transform.position==pose,"pause suspends the authored camera motion");presentation.SetPaused(false);
                Check(Mathf.Approximately(animationTime,animator.GetCurrentAnimatorStateInfo(0).normalizedTime) && chapter.GetComponentsInChildren<ParticleSystem>().All(p=>p.main.simulationSpeed==0),"pause also freezes the actor animation and carried flame simulation");
            }
            if(checkCommit && !committedChecked && sequence.Seconds>=3.2f)
            {committedChecked=true;Check(!chapter.progress.infected && chapter.progress.bp==0,"infection resources remain uncommitted during the initial response and pain");}
            if(sequence.Seconds>=next)
            {
                float pitch=Camera.main.transform.eulerAngles.x;
                if(pitch<40 || pitch>50)throw new Exception("Cinematic left the agreed isometric angle: "+pitch);
                Shot(Path.Combine(folder,frame.ToString("D3")+".png"));frame++;next+=.5f;
            }
            yield return null;
        }
        yield return null;yield return null;yield return null;
        Check(frame>5,name+" runs its natural camera timeline and captures real rendered frames");
    }
    void Fresh(int index,string label)
    {
        chapter.SetPreset(index);presentation.SaveDirectoryOverride=Path.Combine(root,"watched",label+"-"+DateTime.UtcNow.Ticks);
    }
    IEnumerator Checks()
    {
        Check(sequence && presentation && Camera.allCamerasCount==1 && FindObjectsOfType<AudioListener>().Length==1,"scene binds one chapter director, camera and audio listener");
        Fresh(0,"entrance");Vector3 spawn=chapter.transform.position;
        Check(sequence.PlayEntrance(),"04 entrance can begin in Human state");
        yield return Watch("04-entrance",false,true);
        Check(!chapter.progress.infected && chapter.progress.bp==0 && chapter.progress.committedC==10,"04 entrance reveals no blood system and cannot infect the player");
        Check(Vector3.Distance(spawn,chapter.transform.position)<.05f && !DemoGameplayGate.InputBlocked,"04 walk-in returns to the safe original spawn and hands back input");
        Check(presentation.HasSeen(CryptCinematics.EntranceId) && !sequence.PlayEntrance(),"completed 04 opening is remembered and does not replay on a return visit");

        chapter.Warp(new Vector3(0,0,18.8f));chapter.Interact("seal");
        Check(sequence.Current==CryptSequence.Infection,"investigating the seal starts the 13-second infection sequence");
        yield return Watch("04-infection",true);
        Check(chapter.progress.infected && chapter.progress.bp==20 && chapter.progress.committedC==25 && string.IsNullOrEmpty(chapter.Action),"natural infection commits the original result exactly once and ends the action");
        Check(chapter.perception.BloodSightVisible && Camera.main.GetComponent<CryptCameraCutaway>().target==chapter.transform,"infection restores blood sight and the gameplay occlusion target");
        Check(chapter.GetComponentInChildren<Animator>().updateMode==AnimatorUpdateMode.Normal,"infection restores the actor animation clock");

        Fresh(1,"guardian");yield return null;spawn=chapter.transform.position;Vector3 enemy=chapter.elite.transform.position;
        Check(sequence.PlayGuardian(),"05 guardian reveal begins in the safe preparation state");
        yield return Watch("05-guardian");
        Check(!chapter.progress.InCombat && !chapter.arenaGate.activeSelf && !chapter.ritual.Warning,"05 reveal neither locks the arena nor starts combat or ritual hazards");
        Check(chapter.progress.bp==20 && chapter.progress.committedC==25 && chapter.GetComponent<DemoHealth>().Health==100,"05 reveal spends no resources and deals no damage");
        var enemyDelta=chapter.elite.transform.position-enemy;
        Check(Vector3.Distance(chapter.transform.position,spawn)<.05f && Vector3.ProjectOnPlane(enemyDelta,Vector3.up).magnitude<.05f && Mathf.Abs(enemyDelta.y)<.1f,"05 reveal leaves player and guardian in their original safe positions / guardian delta="+enemyDelta.ToString("F5"));
        Check(presentation.HasSeen(CryptCinematics.GuardianId) && !sequence.PlayGuardian(),"05 arrival is remembered and does not replay on revisits");
        Check(Vector3.Dot(chapter.elite.transform.forward,(spawn-enemy).normalized)>.98f,"guardian turns toward the arriving player without starting its AI encounter");

        Fresh(0,"skip-04");spawn=chapter.transform.position;
        Check(sequence.PlayEntrance(),"a new profile can watch 04 independently");presentation.Skip();yield return null;yield return null;yield return null;
        Check(!chapter.progress.infected && chapter.progress.bp==0 && chapter.transform.position==spawn,"skipping 04 has the same safe Human result as watching");
        Fresh(0,"skip-infection");chapter.Warp(new Vector3(0,0,18.8f));chapter.Interact("seal");presentation.Skip();yield return null;yield return null;yield return null;
        Check(chapter.progress.infected && chapter.progress.bp==20 && chapter.progress.committedC==25,"skipping the new infection still commits its fixed result once");
        chapter.Interact("seal");Check(chapter.progress.committedC==25 && !presentation.IsPlaying,"the infected seal cannot replay or charge again");

        Fresh(1,"cancel-05");spawn=chapter.transform.position;sequence.PlayGuardian();presentation.Cancel();yield return null;yield return null;yield return null;
        Check(!presentation.HasSeen(CryptCinematics.GuardianId) && sequence.Current==CryptSequence.None,"an interrupted 05 reveal stays unwatched and releases the content owner");
        Check(chapter.transform.position==spawn && Camera.main.GetComponent<DemoCamera>().enabled && Time.timeScale==1,"cancel restores gameplay camera and time");
        Fresh(0,"cancel-infection");chapter.Warp(new Vector3(0,0,18.8f));chapter.Interact("seal");presentation.Cancel();yield return null;yield return null;yield return null;
        Check(!chapter.progress.infected && string.IsNullOrEmpty(chapter.Action),"cancel before infection commit does not fabricate a story result");
        Fresh(0,"cancel-after-commit");chapter.Warp(new Vector3(0,0,18.8f));chapter.Interact("seal");
        yield return new WaitForSecondsRealtime(7.2f);presentation.Cancel();yield return null;yield return null;yield return null;
        Check(chapter.Load() && chapter.progress.infected && chapter.progress.bp==20 && chapter.progress.committedC==25 && string.IsNullOrEmpty(chapter.Action),"cancel after infection commit retains exactly one permanent event through JSON reload");

        Fresh(0,"automatic-04");chapter.autoLoad=true;yield return null;yield return null;
        Check(sequence.Current==CryptSequence.Entrance,"fresh normal entry automatically starts 04 rather than relying on a test menu");
        presentation.Skip();yield return null;yield return null;yield return null;
        Check(!chapter.progress.infected && !presentation.IsPlaying,"automatic 04 entry ends without starting infection");
        Fresh(1,"automatic-05");yield return null;yield return null;
        Check(sequence.Current==CryptSequence.Guardian,"first arrival in 05 automatically reveals the guardian");
        presentation.Skip();yield return null;yield return null;yield return null;
        Check(!chapter.progress.InCombat && chapter.BeginBattle(),"05 still waits for an explicit player battle request after its reveal");
        chapter.autoLoad=false;chapter.SetPreset(0);
        // Flatten the helper so its failures use the driver's fail/exit path rather than
        // leaving a failed Unity nested coroutine running in batch mode.
        var flow=FlowFixChecks();while(flow.MoveNext())yield return flow.Current;
        var polish=Polish456Checks();while(polish.MoveNext())yield return polish.Current;
        var interactions=InteractionChecks();while(interactions.MoveNext())yield return interactions.Current;
        var setPieces=SetPieceChecks();while(setPieces.MoveNext())yield return setPieces.Current;
    }
    static void Shot(string path)
    {
        var view=Camera.main;view.GetComponent<CryptCameraCutaway>().SendMessage("LateUpdate");
        var target=new RenderTexture(960,600,24);var old=view.targetTexture;var active=RenderTexture.active;Texture2D image=null;
        try
        {
            view.targetTexture=target;view.Render();RenderTexture.active=target;image=new Texture2D(960,600,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,960,600),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());
        }
        finally{view.targetTexture=old;RenderTexture.active=active;if(image)UnityEngine.Object.Destroy(image);target.Release();UnityEngine.Object.Destroy(target);}
    }
    void Finish(int code)
    {
        string output = setPiecesOnly ? "set-piece-checks.txt" : interactionsOnly ? "interaction-only-checks.txt" : "cinematic-checks.txt";
        File.WriteAllText(Path.Combine(root,output),"Real Unity Play Mode; authored natural camera captures exclude IMGUI overlays.\n"+string.Join("\n",results)+"\nExit="+code);
        if(code==0 && SessionState.GetBool("Crypt.Cinematics.FinalPipeline",false))EditorApplication.isPlaying=false;
        else EditorApplication.Exit(code);
    }
}
