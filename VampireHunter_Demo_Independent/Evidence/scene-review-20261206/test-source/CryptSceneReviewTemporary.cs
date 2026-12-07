using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireCombatTest;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptSceneReviewTemporary
{
    public const string Evidence="Evidence/scene-review-20261206";
    const string Key="CryptSceneReview.Run";
    static CryptSceneReviewTemporary(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var c=UnityEngine.Object.FindObjectOfType<CryptChapter>();c.autoLoad=false;
        c.saveDirectoryOverride=Path.GetFullPath(Evidence+"/probe-saves");c.GetComponent<CryptCombatDriver>().Automated=true;
        Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool(Key,true);EditorApplication.isPlaying=true;
    }
    public static void RunFocused(){SessionState.SetBool("CryptSceneReview.Focused",true);Run();}
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key,false))
        {SessionState.SetBool(Key,false);new GameObject("Temporary scene review").AddComponent<CryptSceneReviewDriver>();}
    }
}
public sealed class CryptSceneReviewDriver:MonoBehaviour
{
    readonly List<string> notes=new List<string>(),errors=new List<string>();
    CryptChapter c;CryptCombatDriver d;CombatFighter f;DemoHealth hp;CryptInputFrame frame;
    bool focused;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string message,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void Note(string label,string detail){notes.Add(label+" / "+detail);Debug.Log("SCENE REVIEW "+label+" / "+detail);}
    IEnumerator Start()
    {
        c=FindObjectOfType<CryptChapter>();d=c.GetComponent<CryptCombatDriver>();f=d.Fighter;hp=c.GetComponent<DemoHealth>();c.InputOverride=()=>frame;
        yield return null;yield return null;
        focused=SessionState.GetBool("CryptSceneReview.Focused",false);SessionState.SetBool("CryptSceneReview.Focused",false);
        var run=focused?FocusedCases():Cases();
        while(true){object next;try{if(!run.MoveNext())break;next=run.Current;}catch(Exception error){notes.Add("PROBE ERROR "+error);Finish(1);yield break;}yield return next;}
        Finish(0);
    }
    IEnumerator FocusedCases()
    {
        c.SetPreset(0);c.elite.enabled=false;c.Warp(new Vector3(0,0,3));yield return new WaitForSeconds(.2f);
        yield return View("focused-04-entry-before",0,30,true);
        var entry=GameObject.Find("Return to library").GetComponent<Renderer>();
        Vector3 foot=c.transform.position+Vector3.up*.25f;
        var hits=Physics.RaycastAll(d.Arena.view.transform.position,(foot-d.Arena.view.transform.position).normalized,Vector3.Distance(foot,d.Arena.view.transform.position),~0,QueryTriggerInteraction.Ignore)
            .Where(h=>!h.collider.transform.IsChildOf(c.transform)).OrderBy(h=>h.distance).ToArray();
        Note("ENTRY_FOREGROUND","footObstruction="+(hits.Length>0?hits[0].collider.name:"none")+" cameraMask=layer8 entryLayer="+entry.gameObject.layer+" entryBounds="+entry.bounds);
        bool entryHidden=entry.forceRenderingOff;entry.forceRenderingOff=true;Capture("focused-04-entry-hidden.png");entry.forceRenderingOff=entryHidden;

        c.SetPreset(1);c.progress.BeginCombat();c.progress.Win();c.ApplyWorld();c.elite.enabled=false;c.Warp(new Vector3(8.2f,0,49));
        yield return new WaitForSeconds(.3f);yield return View("focused-05-survivor-before",270,12,true);
        var npc=GameObject.Find("Survivor — original villager");var renderers=npc.GetComponentsInChildren<Renderer>(true);
        bool[] hidden=renderers.Select(r=>r.forceRenderingOff).ToArray();
        Note("SURVIVOR_FOREGROUND","NPC="+npc.transform.position+" actor="+c.transform.position+" camera="+d.Arena.view.transform.position+" enabledNpcColliders="+npc.GetComponentsInChildren<Collider>(true).Count(x=>x.enabled)+" renderers="+renderers.Length);
        foreach(var r in renderers)r.forceRenderingOff=true;Capture("focused-05-survivor-hidden.png");
        for(int i=0;i<renderers.Length;i++)renderers[i].forceRenderingOff=hidden[i];
    }
    IEnumerator Cases()
    {
        int missing=FindObjectsOfType<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
        var badMaterials=FindObjectsOfType<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>!m || !m.shader || !m.shader.isSupported).Distinct().ToArray();
        Note("INVENTORY","missingScripts="+missing+" unsupportedOrNullMaterials="+badMaterials.Length+" renderers="+FindObjectsOfType<Renderer>(true).Length+" controllers="+f.body.stepOffset+" navStep="+NavMesh.GetSettingsByIndex(0).agentClimb);

        c.SetPreset(0);c.elite.enabled=false;c.Warp(new Vector3(0,0,3));
        yield return new WaitForSeconds(.3f);
        yield return View("04-spawn",0,30,true);
        yield return WalkTo("04 entrance to seal approach",new Vector3(0,0,19.2f),20);
        yield return View("04-seal-approach",0,30,true);
        // Physical route checks use the chapter's ordinary legal progress fixtures, not a claimed playthrough.
        c.progress.infected=true;c.progress.committedC=25;c.ApplyWorld();
        yield return WalkTo("04 seal approach to old seal",new Vector3(-2.4f,0,10),15);
        c.progress.echoAttuned=true;c.ApplyWorld();yield return new WaitForSeconds(1);
        yield return WalkTo("04 old seal to north gate",new Vector3(0,0,28.5f),20);
        yield return WalkTo("04 gate to 05 preparation",new Vector3(0,0,35.5f),12);

        c.SetPreset(1);c.progress.BeginCombat();c.progress.Win();c.ApplyWorld();c.elite.enabled=false;
        yield return new WaitForSeconds(.4f);
        yield return WalkTo("05 preparation to fragment approach",new Vector3(0,0,50.7f),18);
        yield return WalkTo("05 fragment approach to survivor",new Vector3(8,0,49),15);
        yield return WalkTo("05 survivor to exit passage",new Vector3(0,0,58),18);

        var points=new[]{new Vector3(-3.55f,0,5),new Vector3(3.55f,0,5),new Vector3(-6,0,17),new Vector3(0,0,30),new Vector3(-4,0,41),new Vector3(8.2f,0,49),new Vector3(0,0,50.2f)};
        var names=new[]{"04-west-wall","04-east-wall","04-coffin","04-passage","05-column","05-survivor","05-altar"};
        for(int p=0;p<points.Length;p++)
        {
            c.Warp(points[p]);f.CancelForChapter();yield return null;
            for(int yaw=0;yaw<360;yaw+=45)
                yield return View(names[p]+"-yaw"+yaw,yaw,p<2?30:12,(p<2 && (yaw==90 || yaw==270)) || p==4 && yaw==90 || p==5 && yaw==270);
        }

        // Actual column separates a legal guardian-death location and a standing player position.
        c.SetPreset(1);c.elite.enabled=false;c.BeginBattle();
        c.elite.GetComponent<NavMeshAgent>().Warp(new Vector3(-5.8f,0,41));c.elite.ReceiveBurst(1000);
        c.Warp(new Vector3(-3.8f,0,41));f.CancelForChapter();yield return null;
        bool wall=Physics.Linecast(c.transform.position+Vector3.up,c.essencePoint.position+Vector3.up,out var obstruction,1<<8,QueryTriggerInteraction.Ignore);
        string hint=d.InteractionHint;bool nearby=d.EssenceNearby;
        frame=new CryptInputFrame{Absorb=true};yield return new WaitForSeconds(.5f);frame=default;string action=c.Action;
        yield return new WaitForSeconds(1.6f);
        Note(wall && c.progress.essenceConsumed?"BUG ESSENCE_THROUGH_COLUMN":"ESSENCE_COLUMN_RESULT","wall="+wall+" collider="+(wall?obstruction.collider.name:"none")+" prompt="+hint+" range="+nearby+" action="+action+" consumed="+c.progress.essenceConsumed+" player="+c.transform.position+" corpse="+c.essencePoint.position);
        yield return View("05-column-essence",90,12,true);
    }
    IEnumerator WalkTo(string label,Vector3 requested,float timeout)
    {
        frame=default;f.CancelForChapter();d.Arena.yaw=0;d.Arena.CameraRig.Reset();
        if(!NavMesh.SamplePosition(requested,out var end,2,NavMesh.AllAreas)){Note("ROUTE_NO_SAMPLE",label);yield break;}
        var path=new NavMeshPath();bool exists=NavMesh.CalculatePath(c.transform.position,end.position,NavMesh.AllAreas,path);
        if(!exists || path.status!=NavMeshPathStatus.PathComplete){Note("ROUTE_INCOMPLETE",label+" status="+path.status);yield break;}
        int corner=1;float until=Time.time+timeout;Vector3 start=c.transform.position;
        while(corner<path.corners.Length && Time.time<until)
        {
            var delta=path.corners[corner]-c.transform.position;delta.y=0;
            if(delta.magnitude<.35f){corner++;continue;}
            var local=Quaternion.Inverse(Quaternion.Euler(0,d.Arena.CameraYaw,0))*delta.normalized;
            frame=new CryptInputFrame{Move=new Vector2(local.x,local.z)};yield return null;
        }
        frame=default;yield return new WaitForSeconds(.15f);
        var remaining=end.position-c.transform.position;remaining.y=0;
        Note(remaining.magnitude<.65f?"ROUTE_REACHED":"ROUTE_STUCK",label+" start="+start+" end="+c.transform.position+" target="+end.position+" remaining="+remaining.magnitude+" corners="+corner+"/"+path.corners.Length+" state="+f.State);
    }
    IEnumerator View(string label,float yaw,float pitch,bool capture)
    {
        frame=default;d.Arena.yaw=yaw;d.Arena.pitch=pitch;d.Arena.distance=5;d.Arena.CameraRig.Reset();
        for(int i=0;i<16;i++){d.Arena.TickChapterCamera(.03f);yield return null;}
        var cam=d.Arena.view;Vector3 chest=c.transform.position+Vector3.up*1.2f;
        var hits=Physics.RaycastAll(cam.transform.position,(chest-cam.transform.position).normalized,Vector3.Distance(cam.transform.position,chest),~0,QueryTriggerInteraction.Ignore)
            .Where(h=>!h.collider.transform.IsChildOf(c.transform)).OrderBy(h=>h.distance).ToArray();
        bool inside=Physics.CheckSphere(cam.transform.position,.08f,1<<8,QueryTriggerInteraction.Ignore);
        var root=cam.WorldToViewportPoint(c.transform.position);var head=cam.WorldToViewportPoint(c.transform.position+Vector3.up*1.75f);
        Note("CAMERA",label+" actor="+c.transform.position+" camera="+cam.transform.position+" reach="+d.Arena.CameraRig.Reach+" headViewport="+head+" feetViewport="+root+" inside8="+inside+" chestObstruction="+(hits.Length>0?hits[0].collider.name+"(layer"+hits[0].collider.gameObject.layer+")":"none"));
        if(capture)Capture(label+".png");
    }
    void Capture(string name)
    {
        var cam=d.Arena.view;var rt=new RenderTexture(1280,800,24);var old=cam.targetTexture;var active=RenderTexture.active;
        cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
        var tex=new Texture2D(1280,800,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,800),0,0);tex.Apply();
        File.WriteAllBytes(Path.Combine(CryptSceneReviewTemporary.Evidence,name),tex.EncodeToPNG());cam.targetTexture=old;RenderTexture.active=active;Destroy(tex);rt.Release();Destroy(rt);
    }
    void Finish(int code)
    {
        frame=default;
        File.WriteAllText(Path.Combine(CryptSceneReviewTemporary.Evidence,focused?"focused-results.txt":"results.txt"),"Unity "+Application.unityVersion+" / "+Application.platform+"\nScene review probes: route fixtures and camera renders are not a full OS-input playthrough.\n"+string.Join("\n",notes)+"\nRuntimeErrors="+errors.Count+"\n"+string.Join("\n",errors)+"\nProbeExit="+code);
        EditorApplication.Exit(code);
    }
}
