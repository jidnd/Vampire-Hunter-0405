using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireCombatTest;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptGameplayAuditTemporary
{
    public const string Evidence="Evidence/gameplay-review-20261206";
    static CryptGameplayAuditTemporary(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var c=UnityEngine.Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;
        c.saveDirectoryOverride=Path.GetFullPath(Evidence+"/isolated-saves");
        c.GetComponent<CryptCombatDriver>().Automated=true;
        SessionState.SetBool("CryptGameplayAudit",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("CryptGameplayAudit",false))
        {SessionState.SetBool("CryptGameplayAudit",false);new GameObject("Temporary gameplay review").AddComponent<CryptGameplayAuditDriver>();}
    }
}
public sealed class CryptGameplayAuditDriver:MonoBehaviour
{
    readonly List<string> notes=new List<string>(),errors=new List<string>();
    CryptChapter c;CryptCombatDriver d;CombatFighter f;DemoHealth hp;CryptInputFrame frame;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string message,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void Note(string label,string detail){notes.Add(label+" / "+detail);Debug.Log("GAMEPLAY AUDIT "+label+" / "+detail);}
    IEnumerator Start()
    {
        c=FindObjectOfType<CryptChapter>();d=c.GetComponent<CryptCombatDriver>();f=d.Fighter;hp=c.GetComponent<DemoHealth>();c.InputOverride=()=>frame;
        yield return null;yield return null;
        var run=Cases();
        while(true){object next;try{if(!run.MoveNext())break;next=run.Current;}catch(Exception error){notes.Add("PROBE ERROR "+error);Finish(1);yield break;}yield return next;}
        Finish(0);
    }
    IEnumerator Cases()
    {
        c.SetPreset(0);c.elite.enabled=false;c.Warp(new Vector3(2.5f,0,1.2f));d.Arena.yaw=0;d.Capture(true);
        Vector3 start=c.transform.position;frame=new CryptInputFrame{Move=Vector2.down};yield return new WaitForSeconds(4);frame=default;
        Note(c.transform.position.y<-3 && !hp.IsDead?"BUG BOUNDARY_FALL":"NOT_REPRODUCED BOUNDARY_FALL","start="+start+" end="+c.transform.position+" HP="+hp.Health+" alive="+f.Alive);

        c.SetPreset(1);f.weapon.equipped=true;c.elite.enabled=false;c.BeginBattle();c.Warp(new Vector3(0,0,43.85f));c.transform.rotation=Quaternion.identity;d.Arena.yaw=0;d.Capture(true);
        if(!c.TryBurst(c.elite.transform.position))throw new Exception("Cannot prepare paid shield-break fixture");yield return new WaitForSeconds(1);
        int before=c.elite.GetComponent<DemoEnemy>().Health;
        f.Request(CombatCommand.Light);float until=Time.time+2;
        while(c.elite.GetComponent<DemoEnemy>().Health==before && Time.time<until)yield return null;
        float phase=f.motion.Phase;bool committed=f.State==CombatState.Attack && !f.CanCancel();int after=c.elite.GetComponent<DemoEnemy>().Health;
        frame=new CryptInputFrame{Escape=true};yield return null;frame=default;
        CombatState menuState=f.State;
        frame=new CryptInputFrame{Escape=true};yield return null;frame=default;
        bool immediate=f.Request(CombatCommand.Light);
        Note(committed && after==before-32 && menuState==CombatState.Free && immediate?"BUG MENU_CANCEL_RECOVERY":"NOT_REPRODUCED MENU_CANCEL_RECOVERY","firstDamage="+(before-after)+" committedPhase="+phase+" menuState="+menuState+" immediateNextAttack="+immediate+" stamina="+f.stamina);
        f.CancelForChapter();

        frame=new CryptInputFrame{Escape=true};yield return null;frame=default;
        frame=new CryptInputFrame{Inspect=true};yield return null;frame=default;
        bool hidden=c.PreparationOpen && d.Inspecting;
        frame=new CryptInputFrame{Escape=true};yield return null;frame=default;
        Note(hidden && c.PreparationOpen && d.Inspecting?"BUG HIDDEN_F8_MENU":"NOT_REPRODUCED HIDDEN_F8_MENU","preparation="+c.PreparationOpen+" inspection="+d.Inspecting+" timeScale="+Time.timeScale+"; Esc ignored while the inspection UI is hidden behind preparation");
        if(d.Inspecting){frame=new CryptInputFrame{Inspect=true};yield return null;frame=default;}
        if(c.PreparationOpen){frame=new CryptInputFrame{Escape=true};yield return null;frame=default;}

        c.SetPreset(1);c.elite.enabled=false;c.BeginBattle();c.elite.GetComponent<NavMeshAgent>().Warp(new Vector3(0,0,50.4f));
        c.elite.ReceiveBurst(1000); // Fixture: one legal guardian-death position, not a difficulty test.
        var fragment=c.fragmentObject.transform.position;var essence=c.essencePoint.position;
        bool found=false;
        for(float z=49;z<=51.2f && !found;z+=.35f)
        {
            c.Warp(new Vector3(0,0,z));yield return null;
            var nearby=d.NearestInteraction();
            found=nearby && nearby.action=="fragment" && Vector3.Distance(c.transform.position,essence)<2.5f;
        }
        var target=d.NearestInteraction();
        if(found)
        {
            frame=new CryptInputFrame{Interact=true};yield return null;frame=default;
            string action=c.Action;yield return new WaitForSeconds(1.6f);
            Note(c.progress.essenceConsumed && !c.progress.fragment?"BUG E_PROMPT_ESSENCE_PRIORITY":"NOT_REPRODUCED E_PROMPT_ESSENCE_PRIORITY","prompt="+target.action+" actualAction="+action+" essenceConsumed="+c.progress.essenceConsumed+" fragment="+c.progress.fragment+" player="+c.transform.position+" corpse="+essence+" fragmentPosition="+fragment);
        }
        else Note("NOT_REPRODUCED E_PROMPT_ESSENCE_PRIORITY","No sampled position simultaneously met the prompt/range conditions. Corpse="+essence);
    }
    void Finish(int code)
    {
        frame=default;
        File.WriteAllText(Path.Combine(CryptGameplayAuditTemporary.Evidence,"results.txt"),"Unity "+Application.unityVersion+" / "+Application.platform+"\nReview probes; BUG denotes a reproduced defect, not a passing acceptance test. Independent saves; no OS input simulation.\n"+string.Join("\n",notes)+"\nRuntimeErrors="+errors.Count+"\n"+string.Join("\n",errors)+"\nProbeExit="+code);
        EditorApplication.Exit(code);
    }
}
