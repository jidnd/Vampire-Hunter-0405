using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptPlaytestAuditTemporary
{
    public static string Output {get{var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-audit-output");return a[i+1];}}
    static CryptPlaytestAuditTemporary(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(Output+"/images");EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var c=UnityEngine.Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;c.saveDirectoryOverride=Path.Combine(Output,"probe-saves");c.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("CryptAudit.Run",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange s){if(s==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("CryptAudit.Run",false)){SessionState.SetBool("CryptAudit.Run",false);new GameObject("Read only playtest audit").AddComponent<CryptPlaytestAuditDriver>();}}
}
public sealed class CryptPlaytestAuditDriver:MonoBehaviour
{
    [Serializable] public sealed class Record {public string name,detail;public float value;public Vector3 player,camera;}
    [Serializable] public sealed class Report {public string unity,platform,method;public Record[] records;public string[] errors;}
    readonly List<Record> records=new List<Record>();readonly List<string> errors=new List<string>();CryptChapter c;CryptCombatDriver d;CryptInputFrame input;CryptUtilityPropSet props;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string message,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void RecordResult(string name,string detail,float value=0){records.Add(new Record{name=name,detail=detail,value=value,player=c.transform.position,camera=d.Arena.view.transform.position});Debug.Log("AUDIT "+name+": "+detail+" / "+value);}
    IEnumerator Start()
    {
        yield return null;yield return null;c=FindObjectOfType<CryptChapter>();d=c.GetComponent<CryptCombatDriver>();props=FindObjectOfType<CryptUtilityPropSet>();c.InputOverride=()=>input;
        var stack=new Stack<IEnumerator>();stack.Push(Cases());int code=0;
        while(stack.Count>0){object next;try{var run=stack.Peek();if(!run.MoveNext()){stack.Pop();continue;}next=run.Current;if(next is IEnumerator nested){stack.Push(nested);continue;}}catch(Exception e){errors.Add(e.ToString());code=1;break;}yield return next;}
        if(errors.Count>0)code=1;var report=new Report{unity=Application.unityVersion,platform=Application.platform.ToString(),method="Actual current chapter, controller, camera, physics and AI. Scripted input frames and explicit fixtures; not a native keyboard/mouse full playthrough. No scene/material saves.",records=records.ToArray(),errors=errors.ToArray()};
        File.WriteAllText(CryptPlaytestAuditTemporary.Output+"/runtime-findings.json",JsonUtility.ToJson(report,true));File.WriteAllText(CryptPlaytestAuditTemporary.Output+"/run-result.txt","Records="+records.Count+"\nRuntimeErrors="+errors.Count+"\nExit="+code);EditorApplication.Exit(code);
    }
    void Reset(int preset){input=default;c.CloseModal();c.SetPreset(preset);c.elite.enabled=false;d.Capture(false);d.Arena.yaw=0;d.Arena.pitch=28;d.Arena.distance=5.2f;d.Arena.CameraRig.Reset();}
    static Bounds BoundsOf(GameObject go){var r=go.GetComponentsInChildren<MeshRenderer>(true);var b=r[0].bounds;foreach(var x in r)b.Encapsulate(x.bounds);return b;}
    IEnumerator Pose(Vector3 hero,float yaw,float pitch,float distance)
    {
        c.Warp(hero);d.Arena.yaw=yaw;d.Arena.pitch=pitch;d.Arena.distance=distance;d.Arena.CameraRig.Reset();
        for(int i=0;i<24;i++){d.Arena.TickChapterCamera(.03f);yield return null;}
    }
    void Photo(string name){var t=CryptUtilityPropBuildReview.Render(d.Arena.view);File.WriteAllBytes(CryptPlaytestAuditTemporary.Output+"/images/"+name+".png",t.EncodeToPNG());Destroy(t);}
    IEnumerator WalkThrough(string name,GameObject model,Vector3 start,float seconds,float sampleHeight)
    {
        Reset(start.z<20?0:1);yield return new WaitForSeconds(.35f);c.Warp(start);yield return null;var bounds=BoundsOf(model);float began=Time.time;Vector3 before=c.transform.position;int inside=0;bool photo=false;
        while(Time.time-began<seconds)
        {
            input=new CryptInputFrame{Move=Vector2.up};yield return null;
            if(bounds.Contains(c.transform.position+Vector3.up*sampleHeight)){inside++;if(!photo){Photo(name+"-overlap");photo=true;}}
        }
        input=default;yield return new WaitForSeconds(.12f);
        var ownColliders=model.GetComponentsInChildren<Collider>(true);RecordResult(name,"Sustained controller movement from "+before+" to "+c.transform.position+"; frames inside supplied visual bounds="+inside+"; replacement non-trigger colliders="+ownColliders.Count(x=>!x.isTrigger),inside);
        Photo(name+"-after");
    }
    IEnumerator Cases()
    {
        yield return WalkThrough("C1-solid-stone",props.runeStone,new Vector3(2,0,34.45f),1.25f,.7f);
        yield return WalkThrough("D1-book-lectern",props.preparationLectern,new Vector3(-2,0,33.65f),1.1f,.85f);
        yield return WalkThrough("B1-stone-base",props.checkpoints[0],new Vector3(2,0,3.6f),1.0f,.2f);

        Reset(1);yield return new WaitForSeconds(.35f);yield return Pose(new Vector3(-.2f,0,35.5f),77,24,3.6f);
        var nearby=props.originalTargets.Where(x=>Vector3.Distance(c.transform.position,x.transform.position)<=x.GetComponent<DemoInteractable>().range+.3f).Select(x=>x.action+"="+Vector3.Distance(c.transform.position,x.transform.position).ToString("F2")).ToArray();
        string first=d.NearestInteraction()?.action;var facing=new List<string>();foreach(float yaw in new[]{0f,90,180,270}){c.transform.rotation=Quaternion.Euler(0,yaw,0);facing.Add(yaw+":"+d.NearestInteraction()?.action);}
        RecordResult("E-overlapping-targets","Nearby="+string.Join(",",nearby)+"; selection by hero facing="+string.Join(",",facing));
        input=new CryptInputFrame{Interact=true};yield return null;input=default;yield return null;RecordResult("E-menu-result","At common approach point: selected="+first+"; preparation opened="+c.PreparationOpen+"; combat="+c.progress.InCombat);if(c.PreparationOpen)c.TogglePreparation();
        Photo("05-overlapping-interaction-zone");

        Reset(1);c.progress.BeginCombat();c.progress.Win();c.progress.fragment=true;c.progress.survivorHeard=true;c.ApplyWorld();c.elite.enabled=false;yield return new WaitForSeconds(.35f);yield return Pose(new Vector3(0,0,56.2f),0,24,4.5f);
        var door=BoundsOf(props.exitDoor);float distance=Vector3.Distance(c.transform.position,door.ClosestPoint(c.transform.position+Vector3.up));RecordResult("E-exit-before-reaching-door","Nearest="+d.NearestInteraction()?.action+"; distance from hero to visible door surround="+distance.ToString("F2"),distance);
        input=new CryptInputFrame{Interact=true};yield return null;input=default;yield return null;RecordResult("E-exit-completion","Original completion modal opens="+c.CompletionOpen+" at this earlier position",c.CompletionOpen?1:0);c.CloseModal();Photo("05-exit-early-trigger-position");

        Reset(1);c.progress.BeginCombat();c.progress.Win();c.ApplyWorld();c.elite.enabled=false;yield return new WaitForSeconds(.35f);
        yield return Pose(new Vector3(7,0,47.5f),90,24,4.5f);RecordResult("camera-east-pier","Requested reach=4.5; actual="+d.Arena.CameraRig.Reach.ToString("F3")+"; hero hidden="+d.Arena.view.GetComponent<CryptCameraVisibility>().HeroHidden,d.Arena.CameraRig.Reach);Photo("05-camera-east-pier-compression");
        yield return Pose(new Vector3(9.8f,0,43),270,24,4.5f);RecordResult("camera-near-wall","Requested reach=4.5; actual="+d.Arena.CameraRig.Reach.ToString("F3")+"; hero hidden="+d.Arena.view.GetComponent<CryptCameraVisibility>().HeroHidden,d.Arena.CameraRig.Reach);Photo("05-camera-side-wall-compression");

        Reset(1);yield return new WaitForSeconds(.35f);c.Warp(new Vector3(0,0,43.2f));yield return null;d.Capture(false);
        input=new CryptInputFrame{Click=true,Pointer=new Vector2(Screen.width*.5f,Screen.height*.5f)};yield return null;input=default;yield return new WaitForSeconds(.08f);RecordResult("first-attack-click","First click from free cursor; fighter state="+d.Fighter.State+"; chapter action="+c.Action);

        // Actual unmodified guardian AI. No forced damage, healing or invulnerability.
        Reset(1);yield return new WaitForSeconds(.35f);bool started=c.BeginBattle();c.elite.enabled=true;c.Warp(new Vector3(0,0,42.4f));yield return null;
        input=new CryptInputFrame{Lock=true};yield return null;input=default;yield return new WaitForSeconds(.3f);Photo("05-combat-shield-readability");
        var health=c.GetComponent<DemoHealth>();var enemy=c.elite.GetComponent<DemoEnemy>();float beganBattle=Time.time,nextClick=0,nextDodge=0;bool brokenPhoto=false,warningPhoto=false;int clicks=0,casts=0,dodges=0;
        while(started && !health.IsDead && !c.progress.cleared && Time.time-beganBattle<20)
        {
            input=default;Vector3 delta=c.elite.transform.position-c.transform.position;delta.y=0;
            bool act=c.CanBeginAction;
            if(c.elite.PreparingHeavyStrike && c.elite.HeavyWindupProgress>.7f && Time.time>nextDodge && act)
            {input=new CryptInputFrame{Dodge=true,Move=Vector2.right};nextDodge=Time.time+1;dodges++;}
            else if(act && c.elite.Shielded && c.GetSkillStatus(CryptSkill.BloodBurst).Available)
            {
                d.Capture(false);Vector3 pointer=d.Arena.view.WorldToScreenPoint(c.elite.transform.position);input=new CryptInputFrame{Burst=true,Pointer=new Vector2(pointer.x,pointer.y)};casts++;
            }
            else if(delta.magnitude>1.65f)
            {var local=Quaternion.Euler(0,-d.Arena.CameraYaw,0)*delta.normalized;input.Move=new Vector2(local.x,local.z);}
            else if(act && Time.time>nextClick){d.Capture(true);input.Click=true;nextClick=Time.time+.7f;clicks++;}
            yield return null;
            if(!c.elite.Shielded && !brokenPhoto){Photo("05-combat-after-burst");brokenPhoto=true;}
            if(c.elite.PreparingHeavyStrike && c.elite.HeavyWindupProgress>.3f && !warningPhoto){Photo("05-heavy-warning-readability");warningPhoto=true;}
        }
        input=default;RecordResult("real-AI-combat-sample","Seconds="+(Time.time-beganBattle).ToString("F2")+"; cleared="+c.progress.cleared+"; player HP="+health.Health+"; enemy HP="+enemy.Health+"; attack clicks="+clicks+"; burst input frames="+casts+"; dodge inputs="+dodges+"; shield broken observed="+brokenPhoto,Time.time-beganBattle);Photo("05-combat-sample-end");
        Reset(1);yield return new WaitForSeconds(.35f);yield return Pose(new Vector3(0,0,35.1f),0,28,5.5f);Photo("05-preparation-affordance");
    }
}
