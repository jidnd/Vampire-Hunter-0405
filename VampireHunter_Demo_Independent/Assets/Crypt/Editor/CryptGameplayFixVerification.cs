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
public static class CryptGameplayFixVerification
{
    public static string Evidence
    {
        get
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-crypt-evidence");
            return index>=0 && index+1<args.Length?args[index+1]:"Evidence/gameplay-fix-20261206";
        }
    }
    const string Key="CryptGameplayFix.Verify";
    static CryptGameplayFixVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var c=UnityEngine.Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;
        c.saveDirectoryOverride=Path.GetFullPath(Evidence+"/isolated-saves/"+Guid.NewGuid().ToString("N"));
        c.GetComponent<CryptCombatDriver>().Automated=true;
        SessionState.SetBool(Key,true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key,false))
        {SessionState.SetBool(Key,false);new GameObject("Gameplay repair checks").AddComponent<CryptGameplayFixDriver>();}
    }
}
public sealed class CryptGameplayFixDriver:MonoBehaviour
{
    readonly List<string> results=new List<string>(),errors=new List<string>();
    CryptChapter c;CryptCombatDriver d;CombatFighter f;DemoHealth hp;CryptInputFrame frame;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string message,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void Check(bool pass,string detail)
    {results.Add((pass?"PASS ":"FAIL ")+detail);Debug.Log("GAMEPLAY FIX "+results[results.Count-1]);if(!pass)throw new Exception(detail);}
    IEnumerator Start()
    {
        c=FindObjectOfType<CryptChapter>();d=c.GetComponent<CryptCombatDriver>();f=d.Fighter;hp=c.GetComponent<DemoHealth>();c.InputOverride=()=>frame;
        yield return null;yield return null;
        var run=Cases();
        while(true){object next;try{if(!run.MoveNext())break;next=run.Current;}catch(Exception error){results.Add("FAIL "+error);Finish(1);yield break;}yield return next;}
        Finish(0);
    }
    IEnumerator Cases()
    {
        c.SetPreset(0);c.elite.enabled=false;c.Warp(new Vector3(2.5f,0,1.2f));d.Arena.yaw=0;d.Capture(true);
        frame=new CryptInputFrame{Move=Vector2.down};yield return new WaitForSeconds(4);frame=default;
        Check(c.transform.position.y>-1 && c.transform.position.z>.2f && hp.Health==100,"04 south entrance blocks the original four-second walk-off reproduction; position="+c.transform.position);
        f.CancelForChapter();c.Warp(new Vector3(2.5f,0,.9f));
        frame=new CryptInputFrame{Move=Vector2.down,Dodge=true};yield return null;frame=new CryptInputFrame{Move=Vector2.down};
        yield return new WaitForSeconds(1.5f);frame=default;
        Check(c.transform.position.y>-1 && c.transform.position.z>.2f,"a real roll cannot cross the entrance boundary");
        f.CancelForChapter();c.Warp(new Vector3(2.5f,0,3));yield return new WaitForSeconds(.2f);
        Vector3 safe=c.transform.position;d.Teleport(new Vector3(2.5f,-4,-8));yield return null;yield return null;
        Check(c.transform.position.y>-1 && Vector3.Distance(c.transform.position,safe)<.7f && hp.Health==100,"forced fall returns to last safe ground without consuming HP or changing progress");

        c.SetPreset(1);f.weapon.equipped=true;c.elite.enabled=false;c.BeginBattle();c.Warp(new Vector3(0,0,43.85f));c.transform.rotation=Quaternion.identity;d.Arena.yaw=0;d.Capture(true);
        Check(c.TryBurst(c.elite.transform.position),"attack fixture uses a paid chapter shield break");yield return new WaitForSeconds(1);
        int before=c.elite.GetComponent<DemoEnemy>().Health;
        Check(f.Request(CombatCommand.Light),"actual sword attack begins");float until=Time.time+2;
        while(c.elite.GetComponent<DemoEnemy>().Health==before && Time.time<until)yield return null;
        Check(f.State==CombatState.Attack && !f.CanCancel() && c.elite.GetComponent<DemoEnemy>().Health==before-32,"actual 32-damage contact is committed outside cancellation windows");
        float phase=f.motion.Phase,stamina=f.stamina;var attack=f.Attack;
        frame=new CryptInputFrame{Escape=true};yield return null;frame=default;
        phase=f.motion.Phase; // Sample after the production Update has processed the injected Esc.
        yield return new WaitForSecondsRealtime(.25f);
        Check(c.PreparationOpen && Time.timeScale==0 && f.State==CombatState.Attack && f.Attack==attack && Mathf.Abs(f.motion.Phase-phase)<.001f,"Esc freezes the current attack rather than resetting it; phase="+phase+" -> "+f.motion.Phase+" state="+f.State);
        frame=new CryptInputFrame{Inspect=true};yield return null;frame=default;
        Check(c.PreparationOpen && !d.Inspecting,"F8 is ignored behind preparation");
        frame=new CryptInputFrame{Escape=true};yield return null;frame=default;
        Check(!c.PreparationOpen && !d.Inspecting && Time.timeScale==1,"Esc still closes preparation after the rejected F8");
        Check(!f.Request(CombatCommand.Light) && f.Attack==attack && Mathf.Abs(f.stamina-stamina)<.1f,"reopening control cannot buy another attack before the committed swing ends");
        yield return new WaitForSeconds(.1f);
        Check(c.elite.GetComponent<DemoEnemy>().Health==before-32,"pause/resume preserves contact de-duplication");
        frame=new CryptInputFrame{Inspect=true};yield return null;frame=default;
        Check(!d.Inspecting && f.State==CombatState.Attack,"F8 cannot cancel a committed attack");
        c.OpenModal("REPAIR TEST","Story pause");phase=f.motion.Phase;yield return new WaitForSecondsRealtime(.15f);
        Check(f.State==CombatState.Attack && Mathf.Abs(f.motion.Phase-phase)<.001f,"story modal also preserves committed combat motion");c.CloseModal();
        yield return new WaitForSeconds(2.5f);f.CancelForChapter();yield return null;
        frame=new CryptInputFrame{Inspect=true};yield return null;frame=default;
        Check(d.Inspecting && Time.timeScale==0,"F8 remains available while idle");
        f.motion.Play("Sword Block");yield return new WaitForSecondsRealtime(.15f);
        Check(f.motion.Phase>0,"idle inspection still previews real animation while combat is paused");
        frame=new CryptInputFrame{Escape=true};yield return null;frame=default;
        Check(!d.Inspecting && Time.timeScale==1 && f.State==CombatState.Free,"Esc closes inspection and restores normal combat state");
        frame=new CryptInputFrame{Inspect=true};yield return null;frame=default;c.OpenModal("MUTUAL EXCLUSION","Story replaces motion inspection");
        Check(!d.Inspecting && c.ModalOpen && Time.timeScale==0,"opening a story modal closes inspection instead of stacking it");c.CloseModal();

        c.SetPreset(1);c.elite.enabled=false;c.BeginBattle();c.elite.GetComponent<NavMeshAgent>().Warp(new Vector3(0,0,50.4f));
        c.elite.ReceiveBurst(1000); // Fixture establishes a valid corpse location; this is not a balance trial.
        c.Warp(new Vector3(0,0,49));yield return null;
        Check(d.NearestInteraction()==null && d.EssenceNearby && d.InteractionHint=="Hold E / Absorb guardian essence","original overlap position selects the closer essence and explicitly shows hold-E");
        frame=new CryptInputFrame{Interact=true,Absorb=true};yield return null;frame=default;yield return new WaitForSeconds(.5f);
        Check(!c.progress.essenceConsumed && !c.progress.fragment,"a tap at the original overlap position neither absorbs essence nor activates an undisplayed fragment");
        c.Warp(new Vector3(0,0,51.9f));yield return null;
        var target=d.NearestInteraction();
        Check(target && target.action=="fragment" && d.EssenceNearby && d.InteractionHint.Contains(target.GetComponent<DemoInteractable>().evidenceText),"overlap fixture displays the fragment target with essence also in range");
        frame=new CryptInputFrame{Interact=true,Absorb=true};yield return null;frame=new CryptInputFrame{Absorb=true};yield return new WaitForSecondsRealtime(.5f);
        Check(c.progress.fragment && c.ModalOpen && !c.progress.essenceConsumed,"E investigates the displayed fragment without consuming nearby essence");
        c.CloseModal();yield return new WaitForSeconds(.5f);
        Check(!c.progress.essenceConsumed && c.Action!="Essence","keeping E held after investigation cannot silently start absorption");
        frame=default;yield return null;yield return null;
        Check(d.NearestInteraction()==null && d.InteractionHint=="Hold E / Absorb guardian essence","after fragment collection the shared prompt explicitly selects hold-E essence");
        frame=new CryptInputFrame{Interact=true,Absorb=true};yield return null;frame=default;yield return new WaitForSeconds(.5f);
        Check(!c.progress.essenceConsumed && c.Action!="Essence","tapping E at essence does not consume it");
        var persistent=new GameObject("Nearby persistent investigation fixture");persistent.transform.position=c.essencePoint.position+Vector3.up;
        persistent.AddComponent<DemoInteractable>().range=5;persistent.AddComponent<CryptInteractable>().action="record";
        c.Warp(c.essencePoint.position);yield return null;
        Check(d.NearestInteraction()==null && d.InteractionHint=="Hold E / Absorb guardian essence","closer essence remains selectable inside a persistent investigation object's larger range");
        frame=new CryptInputFrame{Absorb=true};yield return new WaitForSeconds(.5f);
        Check(c.Action=="Essence" && !c.progress.essenceConsumed,"deliberate hold starts the original non-instant absorption channel");
        frame=new CryptInputFrame{Escape=true,Inspect=true,Move=Vector2.right,Dodge=true};yield return null;frame=default;
        Check(c.Action=="Essence" && !c.PreparationOpen && !d.Inspecting,"Esc/F8/move/roll do not cancel or hide a running essence channel");
        yield return new WaitForSeconds(1.6f);
        Check(c.progress.essenceConsumed && c.progress.fragment,"the completed essence channel commits once and retains the investigated fragment");
        Destroy(persistent);
        Check(errors.Count==0,"no runtime Error/Exception/Assert in gameplay repair checks");
    }
    void Finish(int code)
    {
        frame=default;if(errors.Count>0)code=1;
        File.WriteAllText(Path.Combine(CryptGameplayFixVerification.Evidence,"targeted.txt"),"Unity "+Application.unityVersion+" / "+Application.platform+"\nActual chapter input frames, motion, blade collision, CharacterController and save APIs; no OS keyboard/mouse.\n"+string.Join("\n",results)+"\nRuntimeErrors="+errors.Count+"\n"+string.Join("\n",errors)+"\nExit="+code);
        EditorApplication.Exit(code);
    }
}
