using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;
using VampireCombatTest;

[InitializeOnLoad]
public static class CryptFunctionalAuditTemporary
{
    public static string Output {get{var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-audit-functional-output");return i>=0 && i+1<args.Length?args[i+1]:"Evidence/functional-review-20261207";}}
    static CryptFunctionalAuditTemporary(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(Output);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var c=UnityEngine.Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;c.saveDirectoryOverride=Path.GetFullPath(Output+"/isolated-saves");c.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("Crypt.FunctionalAudit",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("Crypt.FunctionalAudit",false)){SessionState.SetBool("Crypt.FunctionalAudit",false);new GameObject("Read only functional audit").AddComponent<CryptFunctionalAuditDriver>();}}
}
public sealed class CryptFunctionalAuditDriver:MonoBehaviour
{
    [Serializable] public sealed class Observation {public string id,detail;public bool issue;public float a,b;}
    [Serializable] public sealed class Report {public string unity,platform,method;public Observation[] observations;public string[] errors;}
    readonly List<Observation> observations=new List<Observation>();readonly List<string> errors=new List<string>();
    CryptChapter c;CryptCombatDriver d;CombatFighter f;DemoHealth hp;CryptInputFrame input;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string text,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(text+"\n"+stack);}
    void Record(string id,string detail,bool issue=false,float a=0,float b=0)
    {observations.Add(new Observation{id=id,detail=detail,issue=issue,a=a,b=b});Debug.Log("FUNCTION AUDIT "+id+": "+detail+" / issue="+issue);}
    void Require(bool pass,string text){if(!pass)throw new Exception("Fixture failed: "+text);}
    IEnumerator Start()
    {
        yield return null;yield return null;c=FindObjectOfType<CryptChapter>();d=c.GetComponent<CryptCombatDriver>();f=d.Fighter;hp=c.GetComponent<DemoHealth>();c.InputOverride=()=>input;
        var stack=new Stack<IEnumerator>();stack.Push(Environment.GetCommandLineArgs().Contains("-audit-followup")?Followups():Cases());int code=0;
        while(stack.Count>0){object next;try{var run=stack.Peek();if(!run.MoveNext()){stack.Pop();continue;}next=run.Current;if(next is IEnumerator nested){stack.Push(nested);continue;}}catch(Exception e){errors.Add(e.ToString());code=1;break;}yield return next;}
        if(errors.Count>0)code=1;
        var report=new Report{unity=Application.unityVersion,platform=Application.platform.ToString(),method="Current scene and production controller, input path, physics, guardian AI and save APIs. Scripted inputs and explicit fixtures; isolated saves; no scene/material saves; not an OS keyboard full playthrough.",observations=observations.ToArray(),errors=errors.ToArray()};
        File.WriteAllText(CryptFunctionalAuditTemporary.Output+"/runtime-observations.json",JsonUtility.ToJson(report,true));File.WriteAllText(CryptFunctionalAuditTemporary.Output+"/run-result.txt","Observations="+observations.Count+"\nIssue observations="+observations.Count(x=>x.issue)+"\nRuntimeErrors="+errors.Count+"\nExit="+code);EditorApplication.Exit(code);
    }
    void Reset(int preset=1,bool sword=true)
    {
        input=default;c.CloseModal();if(c.PreparationOpen)c.TogglePreparation();c.SetPreset(preset);c.elite.enabled=false;c.ritual.enabled=false;
        f.weapon.equipped=sword;f.ResetForChapter(100);d.Capture(false);d.Arena.yaw=0;d.Arena.pitch=26;d.Arena.distance=4.5f;d.Arena.ClearChapterLock();
    }
    IEnumerator MoveSample(string id,Vector2 move,bool sprint,Action<float> result)
    {
        Reset(0,false);c.Warp(new Vector3(0,0,12));yield return new WaitForSeconds(.2f);
        input=new CryptInputFrame{Move=move,Sprint=sprint};yield return new WaitForSeconds(.35f);
        float start=Time.time;var previous=c.transform.position;float path=0;
        while(Time.time-start<.45f){yield return null;var delta=c.transform.position-previous;delta.y=0;path+=delta.magnitude;previous=c.transform.position;}
        float speed=path/(Time.time-start);input=default;result(speed);Record(id,"Raw input="+move+", sprint="+sprint+", measured horizontal speed="+speed.ToString("F3")+" m/s",false,speed);yield return new WaitForSeconds(.2f);
    }
    IEnumerator NPCStrike(bool triggerEnabled,Action<int> result)
    {
        Reset();yield return new WaitForSeconds(.2f);Require(c.BeginBattle(),"NPC-cover battle starts");
        var trigger=FindObjectsOfType<CryptInteractable>().Single(x=>x.action=="survivor").GetComponent<Collider>();trigger.enabled=triggerEnabled;
        c.elite.GetComponent<NavMeshAgent>().Warp(new Vector3(7.95f,0,49));c.Warp(new Vector3(10,0,49));c.elite.enabled=true;Physics.SyncTransforms();
        bool blocked=Physics.Linecast(c.elite.transform.position+Vector3.up,c.transform.position+Vector3.up,out var hit);
        Record("npc-linecast-"+triggerEnabled,"First linecast collider="+(blocked?hit.collider.name:"none")+", trigger="+(blocked && hit.collider.isTrigger));
        int before=hp.Health;yield return new WaitForSeconds(2.45f);result(before-hp.Health);Record("npc-heavy-"+triggerEnabled,"Actual guardian AI damage="+(before-hp.Health)+", state="+c.elite.AttackState+", player="+c.transform.position+", guardian="+c.elite.transform.position,false,before-hp.Health);
        trigger.enabled=true;c.elite.enabled=false;
    }
    IEnumerator Cases()
    {
        float straight=0,diagonal=0,runStraight=0,runDiagonal=0;
        yield return MoveSample("walk-straight",Vector2.up,false,x=>straight=x);
        yield return MoveSample("walk-diagonal",Vector2.one,false,x=>diagonal=x);
        yield return MoveSample("sprint-straight",Vector2.up,true,x=>runStraight=x);
        yield return MoveSample("sprint-diagonal",Vector2.one,true,x=>runDiagonal=x);
        Record("diagonal-speed","Walk ratio="+(diagonal/straight).ToString("F3")+", sprint ratio="+(runDiagonal/runStraight).ToString("F3"),diagonal>straight*1.2f && runDiagonal>runStraight*1.2f,diagonal/straight,runDiagonal/runStraight);

        Reset(0);c.Warp(new Vector3(0,0,14));yield return new WaitForSeconds(.25f);int actions=f.ActionsStarted;float stamina=f.stamina;
        input=new CryptInputFrame{Dodge=true};yield return null;input=default;yield return new WaitForSeconds(.12f);int freeActions=f.ActionsStarted-actions;string freeState=f.State.ToString();float freeStamina=f.stamina;
        d.Capture(true);input=new CryptInputFrame{Dodge=true};yield return null;input=default;yield return new WaitForSeconds(.12f);
        Record("free-cursor-dodge","Uncaptured: actions="+freeActions+", state="+freeState+", stamina="+freeStamina+"; captured: actions="+(f.ActionsStarted-actions)+", state="+f.State+", stamina="+f.stamina,freeActions==0 && f.State==CombatState.Roll,freeStamina,f.stamina);
        Reset(0);c.Warp(new Vector3(0,0,14));yield return new WaitForSeconds(.2f);actions=f.ActionsStarted;
        input=new CryptInputFrame{Equip=true,Combo=true};yield return null;input=default;yield return new WaitForSeconds(.12f);
        Record("free-cursor-other-keys","F/R from uncaptured mode: actions="+(f.ActionsStarted-actions)+", state="+f.State);

        Reset();yield return new WaitForSeconds(.25f);c.Warp(new Vector3(0,0,41.5f));yield return new WaitForSeconds(.2f);
        input=new CryptInputFrame{Lock=true,Pointer=new Vector2(Screen.width*.5f,Screen.height*.5f)};yield return null;input=default;yield return null;
        Record("prebattle-target-lock","InCombat="+c.progress.InCombat+", locked="+(d.Arena.Locked?d.Arena.Locked.name:"none")+", shielded="+c.elite.Shielded,!c.progress.InCombat && d.Arena.Locked);
        d.Capture(false);int bp=c.progress.bp,corruption=c.progress.committedC,enemyHP=c.elite.GetComponent<DemoEnemy>().Health;
        Require(d.ChapterActionReady,"free fighter for real Q input");var pointer=d.Arena.view.WorldToScreenPoint(c.elite.transform.position);
        input=new CryptInputFrame{Burst=true,Pointer=new Vector2(pointer.x,pointer.y)};yield return null;input=default;yield return new WaitForSeconds(1.05f);
        Record("prebattle-burst-cost","Before BP/C/enemyHP="+bp+"/"+corruption+"/"+enemyHP+"; after="+c.progress.bp+"/"+c.progress.committedC+"/"+c.elite.GetComponent<DemoEnemy>().Health+"; InCombat="+c.progress.InCombat+", shielded="+c.elite.Shielded+", notice="+c.Notice,!c.progress.InCombat && c.progress.bp<bp && c.progress.committedC>corruption && c.elite.GetComponent<DemoEnemy>().Health==enemyHP,bp-c.progress.bp,c.progress.committedC-corruption);

        int covered=0,open=0;yield return NPCStrike(true,x=>covered=x);yield return NPCStrike(false,x=>open=x);
        Record("npc-trigger-blocks-heavy","Same positions, survivor trigger enabled damage="+covered+", disabled damage="+open,covered==0 && open>0,covered,open);

        Reset();yield return new WaitForSeconds(.2f);Require(c.BeginBattle(),"menu-pause battle");c.Warp(new Vector3(0,0,43.2f));
        Require(c.TryBurst(c.elite.transform.position),"paid Q for pause/retry/save probes");yield return new WaitForSeconds(1.05f);
        float timeBefore=Time.time,cdBefore=c.GetSkillStatus(CryptSkill.BloodBurst).CooldownRemaining;c.TogglePreparation();yield return new WaitForSecondsRealtime(.35f);
        float cdAfter=c.GetSkillStatus(CryptSkill.BloodBurst).CooldownRemaining;Record("pause-cooldown","Menu="+c.PreparationOpen+", game-time delta="+(Time.time-timeBefore)+", Q cooldown="+cdBefore+" -> "+cdAfter,Mathf.Abs(cdAfter-cdBefore)>.03f);c.TogglePreparation();yield return null;
        int committed=c.progress.committedC,potions=c.progress.potions;hp.TakeDamage(1000,true);yield return null;Require(hp.IsDead,"death fixture");c.Retry();yield return null;
        Record("death-retry","HP="+hp.Health+", FighterHP="+f.health+", stamina="+f.stamina+", body="+f.body.enabled+", combat="+c.progress.InCombat+", pendingC="+c.progress.pendingC+", committedC="+c.progress.committedC+", potions="+c.progress.potions+", position="+c.transform.position,hp.Health!=100 || f.health!=100 || c.progress.InCombat || c.progress.pendingC!=0 || c.progress.committedC!=committed || c.progress.potions!=potions);
        c.progress.BeginCombat();c.progress.PayBlood(20,5);c.progress.potions=1;c.progress.resumeRoom=5;c.Save();
        bool loaded=c.Load();Record("combat-save-load","Loaded="+loaded+", combat="+c.progress.InCombat+", pendingC="+c.progress.pendingC+", committedC="+c.progress.committedC+", potions="+c.progress.potions+", resumeRoom="+c.progress.resumeRoom,!loaded || c.progress.InCombat || c.progress.pendingC!=0 || c.progress.potions!=1 || c.progress.resumeRoom!=5);
        c.ApplyWorld();c.RestoreSavedLocation();
        string save=Path.Combine(c.SaveDirectory,"crypt-v1.json");c.progress.foundCloth=true;c.Save();c.Save();string backup=File.ReadAllText(save+".bak");File.WriteAllText(save,"{broken");
        loaded=c.Load();Record("corrupt-primary-fallback","Loaded="+loaded+", foundCloth="+c.progress.foundCloth+", recoveryBlocked="+c.SaveRecoveryRequired+", backupNotice="+c.SaveNotice,!loaded || c.SaveRecoveryRequired || !c.progress.foundCloth);
        // Isolated adversarial save fixture: syntactically valid but impossible story state.
        var impossible=new CryptProgress{infected=false,cleared=true,fragment=true,survivorHeard=true,phase="Cleared",echoAttuned=true,resumeRoom=5,savedHP=100};
        string bad=JsonUtility.ToJson(impossible);File.WriteAllText(save,bad);File.WriteAllText(save+".bak",bad);loaded=c.Load();
        Record("invalid-logical-save","Loaded="+loaded+", recoveryBlocked="+c.SaveRecoveryRequired+", infected="+c.progress.infected+", cleared="+c.progress.cleared,loaded && !c.progress.infected && c.progress.cleared);
        File.WriteAllText(save,backup);File.WriteAllText(save+".bak",backup);c.Load();c.ApplyWorld();c.RestoreSavedLocation();
    }
    IEnumerator Followups()
    {
        float cardinal=0,diagonal=0;
        foreach(var move in new[]{Vector2.up,Vector2.one})
        {
            Reset(0,true);c.Warp(new Vector3(0,0,38));yield return new WaitForSeconds(.2f);input=new CryptInputFrame{Move=move,Sprint=true};yield return new WaitForSeconds(.75f);
            float began=Time.time,path=0;var previous=c.transform.position;
            while(Time.time-began<.25f){yield return null;var delta=c.transform.position-previous;delta.y=0;path+=delta.magnitude;previous=c.transform.position;}
            float speed=path/(Time.time-began);if(move==Vector2.up)cardinal=speed;else diagonal=speed;input=default;
            Record("steady-sprint-"+move,"Steady horizontal speed="+speed.ToString("F3")+" m/s; end="+c.transform.position,false,speed);yield return new WaitForSeconds(.2f);
        }
        Record("steady-sprint-diagonal","Steady straight="+cardinal.ToString("F3")+", diagonal="+diagonal.ToString("F3")+", ratio="+(diagonal/cardinal).ToString("F3"),diagonal>cardinal*1.2f,cardinal,diagonal);
        Reset();yield return new WaitForSeconds(.2f);Require(c.BeginBattle(),"natural chase starts");c.Warp(new Vector3(10,0,49.4f));c.elite.enabled=true;
        var npc=FindObjectsOfType<CryptInteractable>().Single(x=>x.action=="survivor");var npcPosition=npc.transform.position;npcPosition.y=0;
        var beganAt=c.elite.transform.position;int healthBefore=hp.Health;var goal=c.transform.position;bool aligned=false,recovered=false;float until=Time.time+16;
        while(Time.time<until && !hp.IsDead)
        {
            if(!aligned && c.elite.transform.position.x>6.6f)
            {var away=npcPosition-c.elite.transform.position;away.y=0;goal=npcPosition+away.normalized;aligned=true;}
            var delta=goal-c.transform.position;delta.y=0;
            if(delta.magnitude>.035f){var local=Quaternion.Euler(0,-d.Arena.CameraYaw,0)*delta.normalized;input=new CryptInputFrame{Move=new Vector2(local.x,local.z)*Mathf.Clamp01(delta.magnitude/.3f)};}else input=default;
            yield return null;
            if(c.elite.AttackState=="Recovery"){recovered=true;break;}
        }
        input=default;bool hit=Physics.Linecast(c.elite.transform.position+Vector3.up,c.transform.position+Vector3.up,out var obstruction);
        Record("natural-npc-cover","Guardian started="+beganAt+", chased to="+c.elite.transform.position+", player="+c.transform.position+", heavy completed="+recovered+", damage="+(healthBefore-hp.Health)+", first collider="+(hit?obstruction.collider.name:"none")+", trigger="+(hit && obstruction.collider.isTrigger),recovered && healthBefore==hp.Health && hit && obstruction.collider.isTrigger,healthBefore-hp.Health);
    }
}
