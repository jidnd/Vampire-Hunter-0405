using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using VampireHunter.Crypt;
using VampireCombatTest;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class CryptPremergeAuditTemporary
{
    public const string Output="Evidence/premerge-review-20261207";
    public const string Other="Assets/Demo/Scenes/PrologueSettlement.unity";
    static CryptPremergeAuditTemporary(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(Output);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        string settingsPath="ProjectSettings/EditorBuildSettings.asset";byte[] settings=File.ReadAllBytes(settingsPath);var scenes=EditorBuildSettings.scenes;
        try
        {
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Other,true),new EditorBuildSettingsScene(CryptBuilder.ScenePath,true)};
            CryptBuildProfile.Validate();
            File.WriteAllText(Output+"/build-profile-probe.txt","Before: legacy prologue + crypt (2 enabled scenes)\nAfter Validate: "+string.Join(", ",EditorBuildSettings.scenes.Select(x=>x.path))+"\nCount="+EditorBuildSettings.scenes.Length+"\nOriginal build settings restored after probe.\n");
        }
        finally{EditorBuildSettings.scenes=scenes;File.WriteAllBytes(settingsPath,settings);}
        var dependencies=AssetDatabase.GetDependencies(new[]{CryptBuilder.ScenePath,CryptAudioPass.BankPath},true);
        var pointers=dependencies.Where(x=>File.Exists(x) && new FileInfo(x).Length<1024 && File.ReadAllText(x).StartsWith("version https://git-lfs.github.com/spec/v1")).ToArray();
        var guids=Regex.Matches(File.ReadAllText(CryptBuilder.ScenePath),@"guid: ([0-9a-f]{32})").Cast<Match>().Select(x=>x.Groups[1].Value).Distinct().Where(x=>!x.StartsWith("0000000000000000"));
        var missing=guids.Where(x=>string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(x))).ToArray();
        File.WriteAllText(Output+"/asset-audit.txt","Scene+audio-bank dependencies="+dependencies.Length+"\nUnrestored LFS pointers="+pointers.Length+"\nUnresolved scene GUIDs="+missing.Length+"\n"+string.Join("\n",pointers.Concat(missing)));
        var c=Object.FindObjectOfType<CryptChapter>();c.autoLoad=true;c.saveDirectoryOverride=Path.GetFullPath(Output+"/isolated-normal-save/"+Guid.NewGuid().ToString("N"));c.GetComponent<CryptCombatDriver>().Automated=true;c.InputOverride=()=>default;
        SessionState.SetBool("Crypt.Premerge.Audit",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("Crypt.Premerge.Audit",false)){SessionState.SetBool("Crypt.Premerge.Audit",false);new GameObject("Temporary premerge audit").AddComponent<CryptPremergeAuditDriver>();}}
}
public sealed class CryptPremergeAuditDriver:MonoBehaviour
{
    [Serializable] public sealed class Observation{public string id,detail;public bool issue;}
    [Serializable] public sealed class Report{public string unity,method;public Observation[] observations;public string[] errors;}
    readonly List<Observation> observations=new List<Observation>();readonly List<string> errors=new List<string>();
    CryptChapter c;CryptCombatDriver d;CombatFighter f;DemoHealth hp;string isolated;
    void OnEnable(){Application.logMessageReceived+=Logged;SceneManager.sceneLoaded+=Loaded;}
    void OnDisable(){Application.logMessageReceived-=Logged;SceneManager.sceneLoaded-=Loaded;}
    void Logged(string text,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(text+"\n"+stack);}
    void Loaded(Scene scene,LoadSceneMode mode)
    {
        if(scene.path!=CryptBuilder.ScenePath || string.IsNullOrEmpty(isolated))return;
        var chapter=Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=true;chapter.saveDirectoryOverride=isolated;chapter.GetComponent<CryptCombatDriver>().Automated=true;chapter.InputOverride=()=>default;
    }
    void Record(string id,string detail,bool issue=false){observations.Add(new Observation{id=id,detail=detail,issue=issue});Debug.Log("PREMERGE "+id+" / issue="+issue+" / "+detail);}
    void Require(bool pass,string text){if(!pass)throw new Exception("Fixture: "+text);}
    void Bind(){c=Object.FindObjectOfType<CryptChapter>();d=c.GetComponent<CryptCombatDriver>();f=d.Fighter;hp=c.GetComponent<DemoHealth>();}
    IEnumerator Frames(){yield return null;yield return null;yield return null;}
    IEnumerator Skip()
    {
        var presenter=Camera.main.GetComponent<DemoPresentation>();if(presenter && presenter.IsPlaying)presenter.Skip();yield return Frames();
    }
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);Application.runInBackground=true;Application.targetFrameRate=60;yield return Frames();Bind();isolated=c.saveDirectoryOverride;
        int code=0;var stack=new Stack<IEnumerator>();stack.Push(Cases());
        while(stack.Count>0){object next;try{var run=stack.Peek();if(!run.MoveNext()){stack.Pop();continue;}next=run.Current;if(next is IEnumerator nested){stack.Push(nested);continue;}}catch(Exception e){errors.Add(e.ToString());code=1;break;}yield return next;}
        if(errors.Count>0)code=1;
        var report=new Report{unity=Application.unityVersion,method="Read-only production audit using temporary editor probe. Normal fresh Crypt startup, real story/skill APIs and legacy prologue scene-switch fixtures. Isolated save, no saved scene or production source edits. Not full OS keyboard playthrough or integration with unavailable remote chapters.",observations=observations.ToArray(),errors=errors.ToArray()};
        File.WriteAllText(CryptPremergeAuditTemporary.Output+"/runtime-observations.json",JsonUtility.ToJson(report,true));File.WriteAllText(CryptPremergeAuditTemporary.Output+"/run-result.txt","Observations="+observations.Count+"\nIssue observations="+observations.Count(x=>x.issue)+"\nRuntimeErrors="+errors.Count+"\nExit="+code);EditorApplication.Exit(code);
    }
    IEnumerator Cases()
    {
        var presenter=Camera.main.GetComponent<DemoPresentation>();bool intro=presenter.IsPlaying;yield return Skip();
        int missing=Object.FindObjectsOfType<Transform>(true).Where(x=>x.gameObject.scene==c.gameObject.scene).Sum(x=>x.GetComponents<Component>().Count(y=>!y));
        Record("missing-scripts","Missing scene components="+missing,missing>0);
        Record("normal-start","AutoLoad="+c.autoLoad+", Development="+c.DevelopmentSession+", fresh entrance played="+intro+", HP="+hp.Health+", FighterHP="+f.health+", infected="+c.progress.infected+", gate="+DemoGameplayGate.WorldBlocked,!c.autoLoad || c.DevelopmentSession || hp.Health!=100 || f.health!=100 || c.progress.infected || DemoGameplayGate.WorldBlocked);
        c.Warp(new Vector3(0,0,18.8f));c.Interact("seal");yield return Frames();Require(presenter.IsPlaying,"normal infection presentation starts");yield return Skip();
        Record("normal-infection","infected="+c.progress.infected+", C="+c.progress.committedC+", BP="+c.progress.bp+", Action="+c.Action,!c.progress.infected || c.progress.committedC!=25 || c.progress.bp!=20 || c.Action!=null);
        c.Interact("echo");yield return new WaitForSeconds(3);Record("normal-echo","Echo attuned="+c.progress.echoAttuned+", passageOpening="+c.setPieces.PassageOpening,!c.progress.echoAttuned);
        c.Interact("preparation");Require(c.PreparationOpen,"normal preparation menu available");
        // Same state change as the existing menu's Equip Blood Burst button; no OS GUI click claimed.
        c.progress.burstEquipped=true;c.Save();c.TogglePreparation();yield return Frames();
        c.Warp(c.preparationSpawn.position);yield return Frames();if(!presenter.IsPlaying)c.BeginBattle();yield return Frames();bool reveal=presenter.IsPlaying;yield return Skip();
        if(!c.progress.InCombat)Require(c.BeginBattle(),"normal explicit battle starts after reveal / "+c.Notice+" / ready="+c.CombatActionReady+" / prep="+c.InBattlePreparationArea+" / pos="+c.transform.position+" / equipped="+c.progress.burstEquipped);
        Record("normal-guardian-start","Reveal="+reveal+", combat="+c.progress.InCombat+", guardianSeen="+Camera.main.GetComponent<CryptCinematics>().GuardianSeen,!c.progress.InCombat);
        c.elite.enabled=false;c.ritual.enabled=false;c.Warp(new Vector3(0,0,43.2f));yield return Frames();
        bool line=Physics.Linecast(c.transform.position+Vector3.up,c.elite.transform.position+Vector3.up*.2f,out var obstruction);
        bool cast=c.TryBurst(c.elite.transform.position);
        Record("normal-burst-start-probe","Cast="+cast+", notice="+c.Notice+", state="+f.State+", guard="+f.GuardHeld+", pos="+c.transform.position+", enemy="+c.elite.transform.position+", collider="+(line?obstruction.collider.name:"none")+", trigger="+(line && obstruction.collider.isTrigger));
        if(!cast)
        {
            float drawDuration=f.motion.Duration;Record("normal-auto-draw-busy","State="+f.State+", motion="+f.motion.Key+", duration="+drawDuration+", phase="+f.motion.Phase);
            yield return new WaitForSeconds(Mathf.Max(1,drawDuration+.3f));cast=c.TryBurst(c.elite.transform.position);
            Record("normal-burst-after-draw","Cast="+cast+", notice="+c.Notice+", state="+f.State+", motion="+f.motion.Key+", phase="+f.motion.Phase,!cast);
        }
        yield return new WaitForSeconds(1);
        if(!cast){f.ResetForChapter(hp.Health);c.elite.ReceiveBurst(30);Record("controlled-continuation","Reset fighter and applied direct burst only to complete independent integration probes after failed cast.");}
        Record("normal-burst","BP="+c.progress.bp+", pendingC="+c.progress.pendingC+", shielded="+c.elite.Shielded+", guardianHP="+c.elite.GetComponent<DemoEnemy>().Health,cast && (c.progress.bp!=0 || c.progress.pendingC!=5 || c.elite.Shielded));
        c.elite.ReceiveBurst(1000);yield return Frames();Require(c.progress.cleared,"controlled guardian completion fixture");c.Interact("fragment");c.CloseModal();yield return Frames();c.Interact("survivor");c.CloseModal();yield return Frames();
        Record("normal-settlement","Cleared="+c.progress.cleared+", fragment="+c.progress.fragment+", survivor="+c.progress.survivorHeard+", C="+c.progress.committedC+", pending="+c.progress.pendingC,!c.progress.fragment || !c.progress.survivorHeard || c.progress.committedC!=(cast?30:25) || c.progress.pendingC!=0);
        c.Warp(new Vector3(0,0,59.1f));yield return new WaitForSeconds(.25f);var active=SceneManager.GetActiveScene();c.Interact("exit");yield return Frames();
        Record("exit-does-not-transition","CompletionOpen="+c.CompletionOpen+", active scene remains="+SceneManager.GetActiveScene().path+", next chapter loaded="+(SceneManager.GetActiveScene()!=active),c.CompletionOpen && SceneManager.GetActiveScene()==active);c.CloseModal();yield return Frames();c.Interact("return");
        Record("library-return-unwired","Notice="+c.Notice+", same scene="+(SceneManager.GetActiveScene()==active),SceneManager.GetActiveScene()==active);
        // Separate controlled carry-over fixture, not claimed as a natural exit to a shipped next chapter.
        hp.RestoreChapterHealth(67);c.progress.committedC=45;c.progress.bp=37;c.progress.potions=1;c.Save();
        Record("handoff-source-fixture","Saved valid cleared state: HP67/C45/BP37/potions1 at "+isolated);
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(CryptPremergeAuditTemporary.Other,new LoadSceneParameters(LoadSceneMode.Single));yield return Frames();yield return new WaitForSecondsRealtime(.3f);
        var other=Object.FindObjectsOfType<DemoHealth>().FirstOrDefault();
        Record("cross-chapter-state","Loaded legacy existing "+SceneManager.GetActiveScene().path+", health component="+(other?other.name:"none")+", HP="+(other?other.Health:-1)+"; no Crypt BP/C/potion import adapter",other && other.Health!=67);
        int voices=Object.FindObjectsOfType<AudioSource>(true).Count(x=>x.name.StartsWith("Crypt sound voice") || x.name=="Local flame sound");int listeners=Object.FindObjectsOfType<AudioListener>().Count(x=>x.enabled);
        Record("unload-cleanup","Remaining Crypt audio voices="+voices+", active listeners="+listeners+", timeScale="+Time.timeScale+", WorldBlocked="+DemoGameplayGate.WorldBlocked+", cursor="+Cursor.lockState,voices!=0 || listeners!=1 || Time.timeScale!=1 || DemoGameplayGate.WorldBlocked);
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(CryptBuilder.ScenePath,new LoadSceneParameters(LoadSceneMode.Single));yield return Frames();yield return new WaitForSecondsRealtime(.3f);Bind();
        Record("crypt-save-reentry","Restored HP="+hp.Health+", FighterHP="+f.health+", C="+c.progress.committedC+", BP="+c.progress.bp+", potions="+c.progress.potions+", cleared="+c.progress.cleared,hp.Health!=67 || f.health!=67 || c.progress.committedC!=45 || c.progress.bp!=37 || c.progress.potions!=1 || !c.progress.cleared);
        Require(c.TogglePreparation(),"pause-unload fixture opens preparation");Require(Time.timeScale==0,"menu paused");
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(CryptPremergeAuditTemporary.Other,new LoadSceneParameters(LoadSceneMode.Single));yield return Frames();yield return new WaitForSecondsRealtime(.2f);
        Record("paused-unload-cleanup","TimeScale="+Time.timeScale+", WorldBlocked="+DemoGameplayGate.WorldBlocked+", stale Crypt voices="+Object.FindObjectsOfType<AudioSource>(true).Count(x=>x.name.StartsWith("Crypt sound voice")),Time.timeScale!=1 || DemoGameplayGate.WorldBlocked);
    }
}
