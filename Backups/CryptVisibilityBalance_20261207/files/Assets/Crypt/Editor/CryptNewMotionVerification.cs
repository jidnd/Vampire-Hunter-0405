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
public static class CryptNewMotionVerification
{
    const string Key="CryptNewMotion.Verify";
    static CryptNewMotionVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(CryptCombatIntegration.Evidence);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;chapter.progress.savedHP=73;
        chapter.GetComponent<CryptCombatDriver>().Automated=true;
        SessionState.SetBool(Key,true);EditorApplication.isPlaying=true;
    }
    public static void RunAndBuild(){SessionState.SetBool("CryptNewMotion.Build",true);Run();}
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetBool("CryptNewMotion.Build",false))
        {SessionState.SetBool("CryptNewMotion.Build",false);EditorApplication.delayCall+=CryptCombatIntegration.BuildPlayer;return;}
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key,false))
        {SessionState.SetBool(Key,false);new GameObject("New combat integration checks").AddComponent<CryptNewMotionDriver>();}
    }
}

public sealed class CryptNewMotionDriver:MonoBehaviour
{
    readonly List<string> results=new List<string>(),errors=new List<string>();
    CryptChapter chapter;CryptCombatDriver driver;CombatFighter fighter;DemoHealth hp;CryptInputFrame frame;
    void OnEnable(){Application.logMessageReceived+=Log;}
    void OnDisable(){Application.logMessageReceived-=Log;}
    void Log(string message,string stack,LogType kind){if(kind==LogType.Error || kind==LogType.Exception || kind==LogType.Assert)errors.Add(message+"\n"+stack);}
    void Check(bool pass,string label){results.Add((pass?"PASS ":"FAIL ")+label);if(!pass)throw new Exception(label);Debug.Log("NEW COMBAT PASS "+label);}
    IEnumerator Start()
    {
        chapter=FindObjectOfType<CryptChapter>();driver=chapter.GetComponent<CryptCombatDriver>();fighter=driver.Fighter;hp=chapter.GetComponent<DemoHealth>();
        chapter.saveDirectoryOverride=Path.GetFullPath(CryptCombatIntegration.Evidence+"/saves/"+Guid.NewGuid().ToString("N").Substring(0,8));
        chapter.InputOverride=()=>frame;
        yield return null;yield return null;
        var checks=Checks();
        while(true)
        {
            object next;try{if(!checks.MoveNext())break;next=checks.Current;}catch(Exception e){results.Add("FAIL "+e);Finish(1);yield break;}
            yield return next;
        }
        Finish(0);
    }
    IEnumerator Checks()
    {
        Check(fighter.motion.actor.isHuman && fighter.motion.actor.avatar.isValid,"imported Hooded Rogue has a valid Humanoid and real animation graph");
        Check(hp.Health==73 && fighter.health==73,"saved chapter HP survives imported fighter initialization");
        Check(!chapter.GetComponent<DemoMovement>().enabled && !chapter.GetComponent<NavMeshAgent>().updatePosition && fighter.body.enabled,"only CharacterController owns physical movement; legacy motor is disabled");
        Check(fighter.attacks[0].speed==1.35f && CombatFighter.RollPlaybackSpeed==1.25f && fighter.guardStyle==GuardStyle.Held,"P14/P16/P17 attack, guard and roll settings are installed");
        Check(fighter.motion.Find("Mixamo Sword Combo")!=null && fighter.motion.Find("Mixamo Draw Sword")!=null && fighter.motion.Find("Mixamo Sheathe Sword")!=null,"the original combo and complete draw/sheathe clips resolve");
        chapter.SetPreset(0);chapter.Warp(new Vector3(0,0,15));
        var start=chapter.transform.position;
        frame=new CryptInputFrame{Move=Vector2.up};yield return new WaitForSeconds(.9f);frame=default;
        Check(Vector3.Distance(start,chapter.transform.position)>1,"sampled WASD moves the imported body through actual 04 geometry");
        yield return new WaitForSeconds(.4f);
        Check(fighter.Request(CombatCommand.Equip),"F command starts drawing the original sword");yield return new WaitForSeconds(2.3f);
        Check(fighter.weapon.equipped && fighter.weapon.sword.gameObject.activeSelf,"draw completes and the sword is visible");
        Check(fighter.Request(CombatCommand.Equip),"F command starts complete sheathing away from enemies");yield return new WaitForSeconds(2.3f);
        Check(!fighter.weapon.equipped && !fighter.weapon.sword.gameObject.activeSelf,"sheathe completes and hides the sword mesh");
        driver.Capture(false);frame=new CryptInputFrame{Click=true,Pointer=new Vector2(Screen.width*.5f,Screen.height*.5f)};yield return null;frame=default;
        Check(fighter.State!=CombatState.Attack,"the first uncaptured click captures the cursor without attacking");

        chapter.SetPreset(1);fighter.weapon.equipped=true;chapter.elite.enabled=false;
        chapter.Warp(new Vector3(3,0,41));driver.Capture(true);start=chapter.transform.position;int hp0=chapter.elite.GetComponent<DemoEnemy>().Health;
        frame=new CryptInputFrame{Click=true};yield return null;frame=new CryptInputFrame{Move=Vector2.right};
        yield return new WaitForSeconds(.4f);
        Check(fighter.State==CombatState.Attack && Vector3.Distance(start,chapter.transform.position)>.1f && fighter.AttackMovementSpeed<=CombatFighter.AttackMoveSpeed+.01f,"a discrete attack continues while WASD moves at the imported reduced speed");
        float yaw=chapter.transform.eulerAngles.y;driver.Arena.yaw=60;yield return new WaitForSeconds(.2f);
        Check(Mathf.Abs(Mathf.DeltaAngle(yaw,chapter.transform.eulerAngles.y))>10,"ongoing normal attack steers toward the live camera/mouse heading");
        frame=default;yield return new WaitForSeconds(1.1f);
        Check(!chapter.progress.InCombat && chapter.elite.GetComponent<DemoEnemy>().Health==hp0,"practice swings do not auto-start the ritual or damage its inactive guardian");

        chapter.SetPreset(1);fighter.weapon.equipped=true;chapter.Warp(chapter.preparationSpawn.position);
        Check(chapter.BeginBattle(),"the existing required-skill preparation starts the battle");
        chapter.Warp(new Vector3(0,0,43.85f));chapter.transform.rotation=Quaternion.identity;driver.Arena.yaw=0;
        int bp=chapter.progress.bp;frame=new CryptInputFrame{Click=true};yield return null;frame=default;yield return new WaitForSeconds(1.5f);
        Check(chapter.progress.bp==bp+4 && chapter.elite.GetComponent<DemoEnemy>().Health==hp0,"one actual blade contact against the shield grants BP once with no body damage");
        Check(chapter.TryBurst(chapter.elite.transform.position),"Blood Burst still casts through the chapter action gate");yield return new WaitForSeconds(1);
        Check(!chapter.elite.Shielded && chapter.elite.GetComponent<DemoEnemy>().Health==hp0-30 && chapter.progress.pendingC==5,"Blood Burst breaks the original shield and commits the original BP/C transaction");
        bp=chapter.progress.bp;hp0=chapter.elite.GetComponent<DemoEnemy>().Health;
        frame=new CryptInputFrame{Click=true};yield return null;frame=default;yield return new WaitForSeconds(1.5f);
        Check(chapter.elite.GetComponent<DemoEnemy>().Health==hp0-32 && chapter.progress.bp==bp+4,"unshielded damage uses imported 32-damage blade contact with no duplicate reward");
        driver.Arena.ToggleTargetLock();Check(driver.Arena.Locked!=null,"middle-button lock resolves the existing ritual guardian");

        chapter.SetPreset(1);fighter.weapon.equipped=true;chapter.elite.enabled=false;chapter.BeginBattle();chapter.Warp(new Vector3(0,0,43.85f));chapter.transform.rotation=Quaternion.identity;driver.Arena.yaw=0;driver.Capture(true);
        Check(chapter.TryBurst(chapter.elite.transform.position),"combo contact fixture uses a paid real shield break");yield return new WaitForSeconds(1);
        hp0=chapter.elite.GetComponent<DemoEnemy>().Health;bp=chapter.progress.bp;frame=new CryptInputFrame{Combo=true};yield return null;frame=default;
        yield return new WaitForSeconds(fighter.motion.Duration+.5f);
        Check(chapter.elite.GetComponent<DemoEnemy>().Health==hp0-72 && chapter.progress.bp==bp+12,"all three real R blade contacts deal 72 total and award BP exactly once per strike");

        chapter.SetPreset(1);fighter.weapon.equipped=true;chapter.elite.enabled=true;chapter.BeginBattle();chapter.Warp(new Vector3(0,0,43.2f));chapter.transform.rotation=Quaternion.identity;driver.Arena.yaw=0;driver.Capture(true);
        int aiBlocks=fighter.Blocks;
        frame=new CryptInputFrame{Guard=true};yield return new WaitForSeconds(2.7f);frame=default;
        Check(fighter.Blocks>aiBlocks && hp.Health==100,"live guardian AI heavy strikes are parried through the integrated guard without injected damage");
        yield return new WaitForSeconds(.3f);

        chapter.SetPreset(1);fighter.weapon.equipped=true;chapter.elite.enabled=false;chapter.BeginBattle();chapter.Warp(new Vector3(0,0,43.85f));chapter.transform.rotation=Quaternion.identity;driver.Arena.yaw=0;driver.Capture(true);
        frame=new CryptInputFrame{Guard=true};yield return new WaitForSeconds(.4f);
        Check(fighter.GuardActive && fighter.stamina<100 && fighter.stamina>95,"held guard raises and drains stamina at the imported rate");
        float stamina=fighter.stamina;int blocks=fighter.Blocks;hp0=hp.Health;hp.TakeDamage(18);
        Check(hp.Health==hp0 && fighter.Blocks==blocks+1 && fighter.stamina<=stamina-18+.01f && chapter.elite.AttackState=="Parried","frontal guardian damage is blocked, spends impact stamina and staggers the actual elite");
        yield return new WaitForSeconds(.45f);Check(fighter.GuardActive,"the guard push returns to held readiness");
        hp.TakeDamage(12,true);frame=default;
        Check(hp.Health==hp0-12 && fighter.health==hp.Health,"ritual area damage bypasses sword guard and synchronizes chapter HP");
        yield return new WaitForSeconds(1);
        chapter.SetPreset(1);fighter.weapon.equipped=true;chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(3,0,41));driver.Capture(true);
        frame=new CryptInputFrame{Move=Vector2.right,Dodge=true};yield return null;frame=default;yield return new WaitForSeconds(.3f);
        Check(fighter.State==CombatState.Roll && fighter.RollingInvulnerable,"Space enters the imported roll and its animation-relative invulnerability window");
        hp0=hp.Health;hp.TakeDamage(18);Check(hp.Health==hp0,"old guardian damage respects the imported roll invulnerability");
        yield return new WaitForSeconds(1.2f);hp.TakeDamage(18);
        Check(hp.Health==hp0-18,"damage resumes after the imported roll window");yield return new WaitForSeconds(1);

        chapter.SetPreset(1);fighter.weapon.equipped=true;chapter.elite.enabled=false;chapter.Warp(new Vector3(3,0,41));driver.Capture(true);
        frame=new CryptInputFrame{Combo=true};yield return null;frame=default;yield return new WaitForSeconds(.2f);
        Check(fighter.SteeringCombo && fighter.Attack.windows.Length==3 && fighter.SpecialRemaining>0 && fighter.stamina<=64.1f,"R starts the original three-window combo, stamina cost and cooldown");
        driver.Arena.yaw=-55;yield return new WaitForSeconds(.25f);Check(Mathf.Abs(Mathf.DeltaAngle(chapter.transform.eulerAngles.y,-55))<15,"R steering uses the same imported camera-direction path");
        chapter.SetWindowFocus(false);float clock=Time.time;float phase=fighter.motion.Phase;yield return new WaitForSecondsRealtime(.2f);
        Check(Time.timeScale==0 && Time.time==clock && fighter.motion.Phase==phase && !fighter.GuardHeld,"focus pause freezes imported motion and releases held input");
        chapter.SetWindowFocus(true);Check(chapter.FocusPaused,"focus return still requires explicit resume");chapter.ResumeAfterFocus();yield return null;yield return null;yield return null;
        fighter.CancelForChapter();
        chapter.TogglePreparation();yield return new WaitForSecondsRealtime(.1f);Check(Time.timeScale==0 && !fighter.hasControl,"preparation pauses and blocks the new controller");chapter.TogglePreparation();
        chapter.OpenModal("NEW CONTROL TEST","Story still pauses.");Check(Time.timeScale==0,"story pages retain chapter pause ownership");chapter.CloseModal();
        yield return null;yield return null;yield return null;
        frame=new CryptInputFrame{Inspect=true};yield return null;frame=default;fighter.motion.Play("Sword Block");yield return new WaitForSecondsRealtime(.2f);
        Check(driver.Inspecting && Time.timeScale==0 && fighter.motion.Phase>0,"F8 library advances a real preview while pausing chapter combat");
        frame=new CryptInputFrame{Inspect=true};yield return null;frame=default;
        Check(!driver.Inspecting && Time.timeScale==1 && fighter.State==CombatState.Free,"leaving F8 clears preview motion and restores normal control");

        chapter.SetPreset(0);fighter.weapon.equipped=false;chapter.Warp(new Vector3(0,0,20));
        frame=new CryptInputFrame{Interact=true};yield return null;frame=default;
        var presentation=Camera.main.GetComponent<DemoPresentation>();Check(presentation.IsPlaying,"E investigation starts the original infection cinematic on the new character");
        yield return new WaitForSecondsRealtime(.25f);presentation.Skip();
        Check(chapter.progress.infected && chapter.progress.committedC==25 && Time.timeScale==1,"skipping infection commits once and restores the new character controls");
        yield return null;yield return null;yield return null;
        chapter.Interact("echo");yield return new WaitForSeconds(3);
        Check(chapter.progress.echoAttuned && !chapter.echoGate.activeSelf,"the investigation return-loop still opens the existing north gate");
        chapter.Warp(chapter.preparationSpawn.position);
        Check(!chapter.BeginBattle(),"the real infection loop still requires Blood Burst equipment before 05");
        chapter.progress.burstEquipped=true;chapter.Save();
        Check(chapter.BeginBattle(),"05 remains startable after equipping the required skill after infection");
        chapter.elite.enabled=false;chapter.progress.pendingC=5;chapter.progress.potions=1;hp.TakeDamage(1000,true);
        Check(hp.IsDead && !fighter.Alive && !fighter.body.enabled,"death synchronizes both state machines and disables physical movement");
        float deathPhase=fighter.motion.Phase;yield return new WaitForSeconds(.35f);
        Check(fighter.motion.Phase>deathPhase,"the full imported death animation continues after input is blocked");
        Check(!chapter.TogglePreparation(),"death still rejects preparation after the controller replacement");chapter.Retry();
        Check(hp.Health==100 && fighter.health==100 && fighter.Alive && fighter.body.enabled && chapter.progress.pendingC==0 && chapter.progress.potions==1 && chapter.InBattlePreparationArea,"retry restores imported control and 05 spawn while retaining permanent consumptions");
        chapter.progress.BeginCombat();chapter.progress.Win();chapter.ApplyWorld();chapter.progress.fragment=true;chapter.progress.survivorHeard=true;
        chapter.Warp(chapter.postInfectionSpawn.position);yield return null;yield return null;chapter.Save();
        Check(chapter.Load(),"the integrated controller keeps readable schema-3 saves");chapter.RestoreSavedLocation();
        Check(chapter.progress.resumeRoom==4 && chapter.progress.fragment && Vector3.Distance(chapter.transform.position,chapter.postInfectionSpawn.position)<.2f,"cleared-room exploration reload preserves current room and unique rewards");
        string save=Path.Combine(chapter.SaveDirectory,"crypt-v1.json");File.WriteAllText(save,"{bad");File.WriteAllText(save+".bak","{bad backup");
        Check(!chapter.Load() && chapter.SaveRecoveryRequired,"two corrupt saves still activate protection with the new controller");chapter.Save();yield return null;
        Check(File.ReadAllText(save)=="{bad" && !fighter.hasControl,"protected saves are not overwritten and the new controller is blocked");
        Check(chapter.StartNewGameKeepingSave(),"explicit recovery can create a new game with the new character");
        yield return null;yield return null;yield return null;
        string oldDirectory=chapter.saveDirectoryOverride,oldRoot=chapter.saveRootOverride;
        chapter.saveDirectoryOverride=null;chapter.saveRootOverride=Path.GetFullPath(CryptCombatIntegration.Evidence+"/slots/"+Guid.NewGuid().ToString("N").Substring(0,8));
        chapter.ReturnToNormalSave();chapter.progress=CryptProgress.Preset(1);hp.RestoreChapterHealth(73);chapter.ApplyWorld();chapter.Warp(chapter.preparationSpawn.position);chapter.Save();
        chapter.SetPreset(1);fighter.weapon.equipped=true;Check(fighter.Request(CombatCommand.Light),"development slot can enter a pending real sword action");
        chapter.ReturnToNormalSave();
        Check(!chapter.DevelopmentSession && hp.Health==73 && fighter.health==73 && fighter.State==CombatState.Free && fighter.Attack==null,"normal save restoration clears pending imported attacks and restores its own HP");
        chapter.saveDirectoryOverride=oldDirectory;chapter.saveRootOverride=oldRoot;
        chapter.SetPreset(1);chapter.elite.enabled=true;chapter.Warp(chapter.preparationSpawn.position);driver.Capture(false);
        yield return new WaitForSeconds(.4f);
        Capture("new-character-05.png");
        Check(errors.Count==0,"no runtime errors in controller, animation, chapter and save integration");
    }
    void Capture(string name)
    {
        var camera=Camera.main;var texture=new RenderTexture(1440,900,24);var previous=camera.targetTexture;var active=RenderTexture.active;
        driver.Arena.TickChapterCamera(.03f);camera.targetTexture=texture;camera.Render();RenderTexture.active=texture;
        var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();
        File.WriteAllBytes(Path.Combine(CryptCombatIntegration.Evidence,name),image.EncodeToPNG());camera.targetTexture=previous;RenderTexture.active=active;Destroy(image);texture.Release();Destroy(texture);
    }
    void Finish(int code)
    {
        if(errors.Count>0){code=1;results.Add("FAIL runtime errors\n"+string.Join("\n",errors));}
        File.WriteAllText(Path.Combine(CryptCombatIntegration.Evidence,"playmode.txt"),"Unity "+Application.unityVersion+" / "+Application.platform+"\nReal imported motion, CharacterController, blade collision, chapter and save APIs; no OS keyboard/mouse.\n"+string.Join("\n",results)+"\nExit="+code);
        if(code==0 && SessionState.GetBool("CryptNewMotion.Build",false))EditorApplication.isPlaying=false;else EditorApplication.Exit(code);
    }
}
