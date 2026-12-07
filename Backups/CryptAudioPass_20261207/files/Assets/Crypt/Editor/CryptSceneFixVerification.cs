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
public static class CryptSceneFixVerification
{
    public static string Evidence
    {
        get
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-crypt-evidence");
            return index>=0 && index+1<args.Length?args[index+1]:"Evidence/scene-fix-20261206";
        }
    }
    const string Key="CryptSceneFix.Verify";
    static CryptSceneFixVerification(){EditorApplication.playModeStateChanged+=Changed;}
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
        {SessionState.SetBool(Key,false);new GameObject("Scene repair verification").AddComponent<CryptSceneFixDriver>();}
    }
}
public sealed class CryptSceneFixDriver:MonoBehaviour
{
    readonly List<string> results=new List<string>(),errors=new List<string>();
    CryptChapter c;CryptCombatDriver d;CombatFighter f;DemoHealth hp;CryptCameraVisibility visibility;CryptInputFrame frame;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string message,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void Check(bool pass,string text){results.Add((pass?"PASS ":"FAIL ")+text);Debug.Log("SCENE FIX "+results[results.Count-1]);if(!pass)throw new Exception(text);}
    IEnumerator Start()
    {
        c=FindObjectOfType<CryptChapter>();d=c.GetComponent<CryptCombatDriver>();f=d.Fighter;hp=c.GetComponent<DemoHealth>();c.InputOverride=()=>frame;
        yield return null;yield return null;visibility=d.Arena.view.GetComponent<CryptCameraVisibility>();
        var run=Cases();
        while(true){object next;try{if(!run.MoveNext())break;next=run.Current;}catch(Exception error){results.Add("FAIL "+error);Finish(1);yield break;}yield return next;}
        Finish(0);
    }
    IEnumerator Cases()
    {
        Check(visibility!=null,"the current saved scene installs chapter visibility without regenerating geometry");
        c.SetPreset(0);c.elite.enabled=false;c.Warp(new Vector3(-3.55f,0,5));yield return View(90,30);
        Check(visibility.HeroHidden && !f.motion.actor.GetComponentsInChildren<Renderer>().Any(r=>r.enabled),"04 west-wall reproduction hides the close-up body instead of filling the view");
        Check(!Physics.CheckSphere(d.Arena.view.transform.position,.08f,1<<8,QueryTriggerInteraction.Ignore),"west-wall camera remains outside physical wall geometry");Capture("04-west-wall-fixed.png");
        c.Warp(new Vector3(3.55f,0,5));yield return View(270,30);
        Check(visibility.HeroHidden,"04 east-wall reproduction also hides body surfaces behind the near plane");
        Check(!Physics.CheckSphere(d.Arena.view.transform.position,.08f,1<<8,QueryTriggerInteraction.Ignore),"east-wall repair does not push the camera through the wall");Capture("04-east-wall-fixed.png");
        c.SetPreset(1);c.elite.enabled=false;c.Warp(new Vector3(-3.8f,0,41));yield return View(90,12);
        Check(visibility.HeroHidden,"05 column close-up uses the same safe near-body visibility");Capture("05-column-fixed.png");
        c.Warp(new Vector3(0,0,41));yield return View(0,30);
        Check(!visibility.HeroHidden && f.motion.actor.GetComponentsInChildren<Renderer>().Any(r=>r.enabled),"moving away restores the original character renderers automatically");

        c.SetPreset(0);c.Warp(new Vector3(0,0,3));yield return View(0,30);
        var entry=GameObject.Find("Return to library");var entryRenderer=entry.GetComponent<Renderer>();
        Check(visibility.EntryHidden && !entryRenderer.enabled,"default 04 entry no longer renders the obstructing foreground block");Capture("04-entry-fixed.png");
        Check(entry.activeInHierarchy && entry.GetComponent<Collider>().enabled && entry.GetComponent<DemoInteractable>().enabled && GameObject.Find("Crypt entrance safety boundary").GetComponent<Collider>().enabled,"return interaction and solid entrance safety boundary remain active");
        frame=new CryptInputFrame{Interact=true};yield return null;frame=default;
        Check(c.Notice.Contains("Library is not included"),"E still activates the visually hidden return trigger");
        var cinema=d.Arena.view.GetComponent<CryptCinematics>();var presentation=d.Arena.view.GetComponent<DemoPresentation>();
        Check(cinema.PlayEntrance(true),"the real entrance cinematic can start with entry visibility active");yield return new WaitForSecondsRealtime(.2f);
        Check(!visibility.HeroHidden && entryRenderer.enabled && entryRenderer.forceRenderingOff,"cinematic owns its cutaway while chapter visibility restores only its own renderer flags");
        presentation.Skip();yield return null;yield return null;yield return View(0,30);
        Check(visibility.EntryHidden && !entryRenderer.enabled && !entryRenderer.forceRenderingOff,"gameplay occlusion resumes after the entrance cinematic without leaking its cutaway state");
        c.Warp(new Vector3(0,0,6));yield return View(180,30);
        Check(!visibility.EntryHidden && entryRenderer.enabled,"entry block renders normally again when it is outside the actor sightline");

        c.SetPreset(1);c.progress.BeginCombat();c.progress.Win();c.ApplyWorld();c.elite.enabled=false;
        c.Warp(new Vector3(8.2f,0,49));yield return View(270,12);
        var npc=GameObject.Find("Survivor — original villager");var npcRenderers=npc.GetComponentsInChildren<Renderer>(true);
        Check(visibility.SurvivorHidden && !npcRenderers.Any(r=>r.gameObject.activeInHierarchy && r.enabled),"survivor behind-camera reproduction no longer covers the player with NPC mesh");Capture("05-survivor-fixed.png");
        Check(!visibility.HeroHidden && f.motion.actor.GetComponentsInChildren<Renderer>().Any(r=>r.enabled),"the main character remains visible at the survivor's normal camera distance");
        Check(d.NearestInteraction() && d.NearestInteraction().action=="survivor","visual hiding leaves the survivor interaction target selectable");
        frame=new CryptInputFrame{Interact=true};yield return null;frame=default;
        Check(c.progress.survivorHeard && c.ModalOpen,"actual E investigation still records survivor testimony");c.CloseModal();
        yield return View(90,12);
        Check(!visibility.SurvivorHidden && npcRenderers.Any(r=>r.gameObject.activeInHierarchy && r.enabled),"rotating off the NPC restores its original visible modules");Capture("05-survivor-restored.png");
        yield return View(270,12);visibility.enabled=false;
        Check(entryRenderer.enabled && npcRenderers.Any(r=>r.gameObject.activeInHierarchy && r.enabled),"disabling visibility restores every renderer it owns");visibility.enabled=true;yield return null;

        c.SetPreset(1);c.elite.enabled=false;c.BeginBattle();c.elite.GetComponent<NavMeshAgent>().Warp(new Vector3(-5.8f,0,41));c.elite.ReceiveBurst(1000);
        c.Warp(new Vector3(-3.8f,0,41));hp.RestoreChapterHealth(60);yield return View(0,30);
        int blood=c.progress.bp;
        Check(c.EssenceInRange && !c.EssenceVisible && !d.EssenceNearby && d.InteractionHint.Contains("blocked"),"original stone-column fixture gives a blocked hint instead of a hold-E target");
        Check(!c.TryAbsorb() && string.IsNullOrEmpty(c.Action),"the public absorption entry also rejects a solid obstacle");
        frame=new CryptInputFrame{Absorb=true};yield return new WaitForSeconds(2);frame=default;
        Check(!c.progress.essenceConsumed && c.progress.bp==blood && hp.Health==60,"holding E through the column neither consumes essence nor grants HP/BP");
        c.Warp(new Vector3(-5.83f,0,39.8f));yield return null;yield return null;
        Check(c.EssenceVisible && d.InteractionHint=="Hold E / Absorb guardian essence","walking around the actual column restores the correct essence target");
        frame=new CryptInputFrame{Absorb=true};yield return new WaitForSeconds(.5f);
        Check(c.Action=="Essence" && !c.progress.essenceConsumed,"a visible essence starts its normal delayed channel");
        frame=new CryptInputFrame{Escape=true,Inspect=true,Move=Vector2.right,Dodge=true};yield return null;frame=default;
        Check(c.Action=="Essence" && !c.PreparationOpen && !d.Inspecting,"visibility checks do not introduce manual cancellation of a started heal");
        yield return new WaitForSeconds(1.6f);
        Check(c.progress.essenceConsumed && hp.Health==95 && c.progress.bp==Mathf.Min(c.progress.MaxBP,blood+8),"visible essence commits the original 35 HP and 8 BP exactly once");
        Check(!c.TryAbsorb() && c.progress.bp==Mathf.Min(c.progress.MaxBP,blood+8),"consumed essence remains unavailable");

        c.SetPreset(1);f.weapon.equipped=true;c.elite.enabled=false;c.BeginBattle();c.elite.GetComponent<NavMeshAgent>().Warp(new Vector3(9.25f,0,43));c.Warp(new Vector3(10.45f,0,43));
        c.transform.rotation=Quaternion.Euler(0,270,0);d.Arena.yaw=270;
        Check(c.TryBurst(c.elite.transform.position),"near-wall combat fixture uses a paid chapter shield break");yield return new WaitForSeconds(1);
        yield return View(270,30);
        Check(visibility.HeroHidden,"actual battle fixture is inside the near-wall visibility range");int enemyHP=c.elite.GetComponent<DemoEnemy>().Health;
        Check(f.Request(CombatCommand.Light),"hidden body still accepts a real sword attack");yield return new WaitForSeconds(1.5f);
        Check(c.elite.GetComponent<DemoEnemy>().Health==enemyHP-32,"hiding renderers preserves animation-driven blade contact and the original 32 damage");
        Check(errors.Count==0,"no runtime Error/Exception/Assert in scene repair verification");
    }
    IEnumerator View(float yaw,float pitch)
    {
        frame=default;d.Arena.yaw=yaw;d.Arena.pitch=pitch;d.Arena.distance=5;d.Arena.CameraRig.Reset();
        for(int i=0;i<16;i++){d.Arena.TickChapterCamera(.03f);yield return null;}
    }
    void Capture(string name)
    {
        var cam=d.Arena.view;var rt=new RenderTexture(1280,800,24);var previous=cam.targetTexture;var active=RenderTexture.active;
        cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var image=new Texture2D(1280,800,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,1280,800),0,0);image.Apply();File.WriteAllBytes(Path.Combine(CryptSceneFixVerification.Evidence,name),image.EncodeToPNG());
        cam.targetTexture=previous;RenderTexture.active=active;Destroy(image);rt.Release();Destroy(rt);
    }
    void Finish(int code)
    {
        frame=default;if(errors.Count>0)code=1;
        File.WriteAllText(Path.Combine(CryptSceneFixVerification.Evidence,"targeted.txt"),"Unity "+Application.unityVersion+" / "+Application.platform+"\nReal camera, renderer visibility, chapter input, animation, blade collision and isolated saves; no OS input playthrough.\n"+string.Join("\n",results)+"\nRuntimeErrors="+errors.Count+"\n"+string.Join("\n",errors)+"\nExit="+code);
        EditorApplication.Exit(code);
    }
}
