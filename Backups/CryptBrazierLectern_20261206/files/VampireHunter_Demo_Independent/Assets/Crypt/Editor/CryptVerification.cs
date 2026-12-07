using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptVerification
{
    const string Key="CryptVerification.Running";
    public const string Evidence="Evidence/crypt-operations-20261130";
    static CryptVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(Evidence);
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;
        SessionState.SetBool(Key,true);EditorApplication.isPlaying=true;
    }
    public static void BuildAndRun(){CryptBuilder.BuildMenu();Run();}
    public static void RunInfrastructure(){SessionState.SetBool("CryptVerification.InfrastructureOnly",true);Run();}
    public static void RunOperations(){SessionState.SetBool("CryptVerification.OperationsOnly",true);Run();}
    public static void RunAll(){SessionState.SetBool("CryptVerification.BuildPlayer",true);BuildAndRun();}
    public static void RunAndBuild(){SessionState.SetBool("CryptVerification.BuildPlayer",true);Run();}
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetBool("CryptVerification.BuildPlayer",false))
        {SessionState.SetBool("CryptVerification.BuildPlayer",false);EditorApplication.delayCall+=CryptBuilder.BuildPlayerBatch;return;}
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key,false))return;
        SessionState.SetBool(Key,false);new GameObject("Crypt verification (temporary)").AddComponent<CryptVerificationDriver>();
    }
}

public sealed partial class CryptVerificationDriver:MonoBehaviour
{
    readonly List<string> results=new List<string>();
    CryptChapter chapter;
    bool infrastructureOnly;
    bool operationsOnly;
    readonly List<string> runtimeErrors = new List<string>();
    void OnEnable(){Application.logMessageReceived+=OnLog;}
    void OnDisable(){Application.logMessageReceived-=OnLog;}
    void OnLog(string message,string stack,LogType type)
    {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)runtimeErrors.Add(message+"\n"+stack);}
    IEnumerator Start()
    {
        chapter=FindObjectOfType<CryptChapter>();
        chapter.saveDirectoryOverride=Path.GetFullPath(CryptVerification.Evidence+"/test-saves");
        yield return null;
        infrastructureOnly=SessionState.GetBool("CryptVerification.InfrastructureOnly",false);SessionState.SetBool("CryptVerification.InfrastructureOnly",false);
        operationsOnly=SessionState.GetBool("CryptVerification.OperationsOnly",false);SessionState.SetBool("CryptVerification.OperationsOnly",false);
        IEnumerator run=operationsOnly?OperationChecks():infrastructureOnly?InfrastructureChecks():Checks();
        while(true)
        {
            object next;
            try { if(!run.MoveNext())break;next=run.Current; }
            catch(Exception e){results.Add("FAIL "+e);Finish(1);yield break;}
            yield return next;
        }
        Finish(0);
    }
    void Check(bool value,string label){if(!value)throw new Exception(label);results.Add("PASS "+label);Debug.Log("CRYPT PASS "+label);}
    IEnumerator Checks()
    {
        var p=new CryptProgress();Check(!p.infected && p.bp==0 && !p.Fallen,"Human has no blood system / no Fallen transition");
        Check(p.Infect() && !p.Infect() && p.committedC==25,"infection commits exactly once and remains below threshold");
        Check(!p.BeginCombat(),"missing equipped Burst prevents combat lock");
        p.burstEquipped=true;p.bp=0;Check(p.BeginCombat() && p.bp==20,"zero BP entry supplies exactly one Burst");
        Check(!p.BeginCombat() && p.bp==20,"repeated start cannot stack blood supply");
        Check(p.PayBlood(20,5) && p.pendingC==5 && p.committedC==25,"successful release records pending battle corruption");
        p.potions--;p.Fail();Check(p.pendingC==0 && p.committedC==25 && p.potions==1 && p.infected,"failure retains infection / permanent consumption and discards pending corruption");
        p.committedC=75;p.BeginCombat();p.PayBlood(20,5);Check(p.TemporaryFallen && !p.permanentFallen,"battle threshold enters temporary Fallen");
        p.bp=115;p.Fail();Check(!p.Fallen && p.bp<=100,"failed battle removes temporary state and excess blood capacity");
        p.BeginCombat();p.PayBlood(20,5);p.Win();Check(p.permanentFallen && p.committedC==100,"victory commits corruption and locks permanent Fallen");
        p.Fail();Check(p.permanentFallen,"permanent Fallen survives failure");
        Check(p.TakeFragment() && !p.TakeFragment(),"main fragment can be collected once only");
        int rewardBP=p.bp;p.Win();Check(p.bp==rewardBP,"repeated victory does not award more kill blood");
        chapter.SetPreset(0);Check(chapter.GetComponent<Animator>()==null && chapter.GetComponentInChildren<Animator>().isHuman,"original hunter Humanoid model is present");
        var movement=chapter.GetComponent<DemoMovement>();var agent=chapter.GetComponent<NavMeshAgent>();var health=chapter.GetComponent<DemoHealth>();
        Check(FindObjectsOfType<DemoMovement>().Length==1 && movement.viewCamera!=null,"only player owns movement and its camera is bound");
        Check(FindObjectsOfType<AudioListener>().Length==1,"scene has exactly one audio listener");
        Check(FindObjectsOfType<Camera>().Length==1 && Camera.main.GetComponent<CryptCameraCutaway>()!=null,"chapter has a single camera with foreground cutaway");
        var profile=GameObject.Find("Crypt post-processing").GetComponent<UnityEngine.Rendering.Volume>().sharedProfile;
        File.WriteAllText(Path.Combine(CryptVerification.Evidence,"profile-diagnostics.txt"),"Profile="+(profile?profile.name:"null")+" Path="+AssetDatabase.GetAssetPath(profile)+" Components="+(profile?profile.components.Count:-1)+"\n"+(profile?string.Join("\n",profile.components.ConvertAll(c=>c?c.name+" Path="+AssetDatabase.GetAssetPath(c)+" Persistent="+EditorUtility.IsPersistent(c)+" SubAsset="+AssetDatabase.IsSubAsset(c):"null")):""));
        Check(profile && profile.components.Count==6 && profile.components.TrueForAll(c=>c && EditorUtility.IsPersistent(c) && AssetDatabase.GetAssetPath(c)==AssetDatabase.GetAssetPath(profile)),"saved crypt post-processing keeps all six components persistently inside the profile asset");
        var profileText=File.ReadAllText(CryptBuilder.Root+"CryptVolume.asset");
        Check(!System.Text.RegularExpressions.Regex.IsMatch(profileText,@"(?m)^  - \{fileID: 0\}"),"serialized post-processing component references survive scene reload without null entries");
        Check(profile.TryGet<UnityEngine.Rendering.Universal.Bloom>(out var bloom) && bloom.intensity.overrideState && Mathf.Approximately(bloom.intensity.value,.58f) && bloom.threshold.overrideState && Mathf.Approximately(bloom.threshold.value,.78f) && profile.TryGet<UnityEngine.Rendering.Universal.Vignette>(out var vignette) && vignette.intensity.overrideState && Mathf.Approximately(vignette.intensity.value,.27f) && profile.TryGet<UnityEngine.Rendering.Universal.Tonemapping>(out var tone) && tone.mode.value==UnityEngine.Rendering.Universal.TonemappingMode.ACES,"reloaded profile retains the upgraded Bloom, vignette and ACES tone mapping");
        Check(profile.TryGet<UnityEngine.Rendering.Universal.ColorAdjustments>(out var color) && color.postExposure.overrideState && Mathf.Approximately(color.postExposure.value,.22f) && profile.TryGet<UnityEngine.Rendering.Universal.SplitToning>(out var split) && split.balance.overrideState && Mathf.Approximately(split.balance.value,-14f) && profile.TryGet<UnityEngine.Rendering.Universal.FilmGrain>(out var grain) && grain.intensity.overrideState && Mathf.Approximately(grain.intensity.value,.14f),"reloaded profile retains upgraded exposure, split toning and grain");
        Check(chapter.telegraphMaterial && chapter.telegraphMaterial.shader.name=="VampireHunter/CryptTelegraph" && Array.IndexOf(AssetDatabase.GetDependencies(CryptBuilder.ScenePath,true),AssetDatabase.GetAssetPath(chapter.telegraphMaterial.shader))>=0,"danger telegraph shader is explicitly included in scene build dependencies");
        Check(chapter.pulseMaterial && chapter.pulseMaterial.shader.isSupported,"blood effects use an explicitly referenced supported energy shader");
        foreach(var attachment in chapter.elite.GetComponentsInChildren<MeshRenderer>())
        {if(!attachment.enabled)continue;
        Check(attachment.bounds.size.magnitude<7,"guardian attachment has sane world dimensions: "+attachment.name);}
        yield return new WaitForSeconds(.4f);
        Check(chapter.echoGate.activeSelf && !chapter.perception.BloodSightVisible,"Human sees no blood veins and the northern passage is sealed");
        var sealedPath=new NavMeshPath();Check(!agent.CalculatePath(new Vector3(0,0,28),sealedPath)||sealedPath.status!=NavMeshPathStatus.PathComplete,"sealed passage cannot be bypassed by navigation");
        foreach(var target in new[]{new Vector3(0,0,19),new Vector3(-2.4f,0,10),new Vector3(5.4f,0,16.2f)})
        {var path=new NavMeshPath();Check(agent.CalculatePath(target,path)&&path.status==NavMeshPathStatus.PathComplete,"connected navigation to z="+target.z);}
        chapter.Interact("cloth");Check(chapter.progress.foundCloth && chapter.ModalOpen && Time.timeScale==0,"hunter cloth provides a persistent clue and pauses the world");chapter.CloseModal();
        chapter.Interact("chains");Check(chapter.progress.foundChains && chapter.ModalOpen,"empty chains establish the villagers' route");chapter.CloseModal();
        Check(Time.timeScale==1,"closing narrative restores the previous time scale");
        agent.SetDestination(new Vector3(0,0,18.8f));yield return new WaitForSeconds(7);
        Check(chapter.transform.position.z>16,"shared navigation moves the original hunter through room 04");
        Screenshot("04-crypt.png");
        chapter.Interact("seal");yield return new WaitForSeconds(5);
        Check(chapter.progress.infected && chapter.progress.committedC==25,"live seal interaction completes infection");
        Check(chapter.ObjectiveText.Contains("old hunter seal"),"infection objective directs the player back to the old seal");
        Check(chapter.perception.BloodSightVisible && chapter.echoGate.activeSelf,"infection reveals veins while keeping the return-loop objective active");
        Screenshot("04-infected.png");
        chapter.Interact("seal");Check(chapter.progress.committedC==25,"repeated live seal interaction has no second infection cost");
        movement.BeginInteraction(chapter.perception.echoInteractable.GetComponent<DemoInteractable>());yield return new WaitForSeconds(4 + CryptSetPieces.PassageDuration);
        Check(chapter.progress.echoAttuned && !chapter.echoGate.activeSelf,"shared click-interaction walks back to the old seal and opens the passage");
        Check(chapter.ObjectiveText.Contains("Cross the north gate") && !chapter.ObjectiveText.Contains("Blood Burst"),"open gate objective guides the player into 05 before explaining combat");
        int attuneC=chapter.progress.committedC;chapter.Interact("echo");Check(chapter.progress.committedC==attuneC,"attuning the revealed seal has no extra mandatory blood cost");
        yield return new WaitForSeconds(.3f);
        foreach(var target in new[]{new Vector3(0,0,28),new Vector3(0,0,36),new Vector3(0,0,49),new Vector3(0,0,58)})
        {var path=new NavMeshPath();Check(agent.CalculatePath(target,path)&&path.status==NavMeshPathStatus.PathComplete,"awakened passage reconnects navigation to z="+target.z);}
        chapter.SetPreset(3);Check(!chapter.BeginBattle() && !chapter.arenaGate.activeSelf,"live missing-equipment entry leaves arena open");
        Check(chapter.ObjectiveText.Contains("Equip Blood Burst"),"the safe preparation area explains how to equip the required skill");
        chapter.Interact("exit");
        Check(!chapter.ModalOpen && chapter.Notice.Contains("Defeat the ritual guardian"),"the exit identifies the guardian when combat has not been cleared");
        chapter.SetPreset(2);Check(chapter.BeginBattle() && chapter.progress.bp==20 && chapter.arenaGate.activeSelf,"live zero BP starts battle with minimum supply");
        chapter.Warp(new Vector3(0,0,42.6f));yield return new WaitForSeconds(3.3f);
        Check(chapter.elite.transform.position.z<45 && health.Health<100,"independent elite AI approaches and lands a telegraphed heavy attack");
        health.RestoreChapterHealth(100);chapter.elite.enabled=false;
        var ritual=chapter.ritual;
        Check(ritual.BeginWarning(chapter.transform.position),"ritual pulse exposes a timed warning at the player's position");
        Check(ritual.CompletedPulses==0 && chapter.RitualHint != null && chapter.RitualHint.Contains("interrupt"),"the first pulse already teaches the optional conduit interrupt");
        yield return new WaitForSeconds(.6f);
        chapter.Interact("record");yield return new WaitForSecondsRealtime(.3f);Check(ritual.Warning && health.Health==100,"narrative pause freezes ritual warning and damage timers");chapter.CloseModal();
        Screenshot("05-pulse-warning.png");yield return new WaitForSeconds(1.3f);
        Check(health.Health==88 && ritual.CompletedPulses==1,"standing in warned ground takes exactly one ritual hit");yield return new WaitForSeconds(.3f);
        Check(health.Health==88,"ritual pulse does not repeat damage over subsequent frames");
        health.RestoreChapterHealth(100);ritual.BeginWarning(chapter.transform.position);chapter.Warp(new Vector3(-4,0,43));yield return new WaitForSeconds(1.9f);
        Check(health.Health==100,"leaving the marked area avoids the ritual pulse");
        ritual.BeginWarning(chapter.transform.position);yield return new WaitForSeconds(1.6f);Check(movement.TryDodge(Vector3.right),"Dodge remains available during the ritual warning");yield return new WaitForSeconds(.3f);
        Check(health.Health==100,"Dodge protection avoids pulse contact without mandatory blood use");yield return new WaitForSeconds(.6f);
        chapter.Warp(new Vector3(0,0,46));chapter.progress.bp=40;ritual.BeginWarning(chapter.transform.position);
        Check(chapter.TryBurst(ritual.transform.position),"Blood Burst can target the ritual supply source");yield return new WaitForSeconds(1);
        Check(!ritual.Warning && ritual.InterruptedPulses==1 && chapter.progress.bp==20 && chapter.progress.pendingC==5,"one paid Burst interrupts the source without a second resource charge");
        yield return new WaitForSeconds(.9f);Check(health.Health==100,"interrupted ritual warning never resolves damage");
        chapter.Retry();Check(!ritual.Warning && ritual.CompletedPulses==0 && !chapter.progress.InCombat,"checkpoint retry clears every transient ritual state");
        Check(chapter.progress.echoAttuned,"infection return-loop unlock survives checkpoint retry");
        Check(chapter.InBattlePreparationArea && chapter.BeginBattle(),"battle retry returns directly to the safe preparation area and permits another challenge");
        chapter.Warp(new Vector3(0,0,42.6f));chapter.elite.enabled=false;
        Check(chapter.TryBurst(new Vector3(5,0,42)),"Burst can target open ground away from the guardian");yield return new WaitForSeconds(1);
        Check(chapter.progress.bp==0 && chapter.elite.Shielded,"missed Burst pays its cost and leaves shield intact");
        for(int i=0;i<5;i++)chapter.elite.GetComponent<DemoEnemy>().TakeDamage(10);
        Check(chapter.progress.bp==20,"valid basic hits recover BP after a missed Burst, preventing resource deadlock");
        chapter.Retry();Check(chapter.BeginBattle(),"encounter remains retryable from the preparation area after missed skill");
        chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));yield return null;
        Screenshot("05-ritual.png");
        var enemy=chapter.elite.GetComponent<DemoEnemy>();int shieldHP=enemy.Health;
        enemy.TakeDamage(10);Check(enemy.Health==shieldHP && chapter.progress.bp==24,"shield blocks body damage while valid basic hit regenerates BP");
        int before=chapter.progress.bp;
        Check(chapter.TryBurst(chapter.elite.transform.position),"real Burst accepts visible in-range target");
        Check(chapter.progress.bp==before,"Burst windup does not pay before Release");
        yield return new WaitForSeconds(.18f);health.TakeDamage(1);yield return new WaitForSeconds(.6f);
        Check(chapter.progress.bp==before && chapter.progress.pendingC==0 && chapter.BurstReady,"interrupted windup has no BP / corruption / cooldown cost");
        Check(chapter.TryBurst(chapter.elite.transform.position),"Burst can be retried after interruption");yield return new WaitForSeconds(.62f);Screenshot("05-blood-burst.png");yield return new WaitForSeconds(.38f);
        Check(chapter.progress.bp==before-20 && chapter.progress.pendingC==5 && !chapter.elite.Shielded && enemy.Health==90,"Burst Release pays once, breaks shield and damages elite");
        Screenshot("05-shield-broken.png");
        health.RestoreChapterHealth(50);yield return new WaitForSeconds(.1f);
        Check(chapter.TryHeal(false),"potion starts through chapter action arbitration");
        Check(!movement.TryDodge(Vector3.right),"Dodge cannot cancel an active healing channel");
        int potionCount=chapter.progress.potions;health.TakeDamage(1);yield return new WaitForSeconds(1.5f);
        Check(chapter.progress.potions==potionCount && health.Health==49,"interrupted potion neither consumes inventory nor heals");
        health.TakeDamage(1000);chapter.Retry();Check(health.Health==100 && chapter.progress.pendingC==0 && chapter.progress.committedC==25 && !chapter.arenaGate.activeSelf,"live checkpoint retry restores HP and rolls back battle only");
        Check(Vector3.Distance(chapter.transform.position,chapter.preparationSpawn.position)<.2f &&
            chapter.progress.resumeRoom==5 && chapter.BeginBattle(),"lethal damage and retry record room 05 and allow immediate re-entry without walking back");
        chapter.Warp(new Vector3(0,0,42.8f));chapter.elite.enabled=false;chapter.elite.ReceiveBurst(30);
        for(int i=0;i<9;i++)enemy.TakeDamage(10);
        Check(chapter.progress.cleared && !chapter.arenaGate.activeSelf && chapter.fragmentObject.activeSelf && !health.Victory,"elite death clears its room without prologue victory coupling");
        chapter.Interact("exit");
        Check(!chapter.CompletionOpen && chapter.Notice.Contains("fragment"),"the exit identifies the missing fragment after combat");
        chapter.Interact("fragment");chapter.CloseModal();chapter.Interact("fragment");
        Check(chapter.progress.fragment && chapter.progress.committedC==25,"fragment pickup is persistent, unique and does not cure infection");
        chapter.Interact("exit");
        Check(!chapter.CompletionOpen && chapter.Notice.Contains("survivor"),"the exit identifies the missing testimony after the fragment is saved");
        chapter.Interact("survivor");Check(chapter.ModalOpen && chapter.BlocksActions,"survivor testimony opens modal and blocks world actions");chapter.CloseModal();
        chapter.Interact("exit");
        Check(chapter.CompletionOpen && chapter.BlocksActions && Time.timeScale==0,"the exit opens the paused completion summary after both rewards");
        chapter.InputOverride=()=>new CryptInputFrame{Escape=true};
        yield return null;
        chapter.InputOverride=null;
        Check(!chapter.CompletionOpen && !chapter.ModalOpen && Time.timeScale==1 &&
            chapter.progress.fragment && chapter.progress.survivorHeard,"continue exploring resumes gameplay and preserves both saved rewards");
        Check(!ritual.Warning && !ritual.gameObject.activeSelf,"clearing the room stops ritual hazards and extinguishes the supply source");
        chapter.Warp(chapter.essencePoint.position+Vector3.left);
        int essenceC=chapter.progress.committedC;
        Check(chapter.essenceVisual.activeSelf && chapter.TryAbsorb(),"cleared guardian exposes absorbable essence");yield return new WaitForSeconds(1.6f);
        Check(chapter.progress.essenceConsumed && !chapter.essenceVisual.activeSelf && chapter.progress.committedC==essenceC && !chapter.TryAbsorb(),"essence absorbs once without corruption and disappears");
        chapter.Save();chapter.progress.fragment=false;
        Check(chapter.Load() && chapter.progress.fragment && chapter.progress.survivorHeard,"JSON reload restores permanent room / story rewards");
        var legacy=JsonUtility.FromJson<CryptProgress>(JsonUtility.ToJson(chapter.progress));legacy.schemaVersion=1;legacy.echoAttuned=false;
        File.WriteAllText(Path.Combine(chapter.saveDirectoryOverride,"crypt-v1.json"),JsonUtility.ToJson(legacy));
        Check(chapter.Load() && chapter.progress.schemaVersion==3 && chapter.progress.echoAttuned,"completed version-one saves migrate without losing their unlocked passage");
        File.WriteAllText(Path.Combine(chapter.saveDirectoryOverride,"crypt-v1.json"),"{broken save");
        Check(chapter.Load() && chapter.progress.cleared,"corrupt current JSON recovers coherent backup");
        Check(chapter.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.LeftHand)!=null,"original skeletal hand / torch binding remains available");
        var fixes=FourFixChecks();while(fixes.MoveNext())yield return fixes.Current;
        var polish=PolishChecks();while(polish.MoveNext())yield return polish.Current;
        var visual=VisualChecks();while(visual.MoveNext())yield return visual.Current;
        var inputs=InputChecks();while(inputs.MoveNext())yield return inputs.Current;
        var feedback=FeedbackChecks();while(feedback.MoveNext())yield return feedback.Current;
        var balance=BalanceChecks();while(balance.MoveNext())yield return balance.Current;
        var infrastructure=InfrastructureChecks();while(infrastructure.MoveNext())yield return infrastructure.Current;
        var operations=OperationChecks();while(operations.MoveNext())yield return operations.Current;
        yield return null;
    }
    void Screenshot(string name)
    {
        var camera=Camera.main;camera.GetComponent<DemoCamera>().SendMessage("LateUpdate");camera.GetComponent<CryptCameraCutaway>().SendMessage("LateUpdate");
        var rt=new RenderTexture(1600,1000,24);var old=camera.targetTexture;var active=RenderTexture.active;
        camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var image=new Texture2D(1600,1000,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,1000),0,0);image.Apply();
        File.WriteAllBytes(Path.Combine(CryptVerification.Evidence,name),image.EncodeToPNG());
        camera.targetTexture=old;RenderTexture.active=active;Destroy(image);rt.Release();Destroy(rt);
    }
    void Finish(int code)
    {
        if(runtimeErrors.Count>0){code=1;results.Add("FAIL Runtime errors: "+string.Join("\n",runtimeErrors));}
        else if(code==0)results.Add("PASS no runtime errors during the complete regression");
        File.WriteAllText(Path.Combine(CryptVerification.Evidence,operationsOnly?"playmode-operations.txt":infrastructureOnly?"playmode-infrastructure.txt":"playmode.txt"),"Unity "+Application.unityVersion+" / "+Application.platform+"\nAPI-driven real Play Mode; no synthetic keyboard/mouse.\n"+string.Join("\n",results)+"\nExit="+code);
        if(code==0 && SessionState.GetBool("CryptVerification.BuildPlayer",false))EditorApplication.isPlaying=false;
        else EditorApplication.Exit(code);
    }
}
