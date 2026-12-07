using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public sealed partial class CryptVerificationDriver
{
    IEnumerator InfrastructureChecks()
    {
        CryptBuildProfile.Validate();
        chapter.SetPreset(1);yield return null;
        Check(EditorBuildSettings.scenes.Length==1 && EditorBuildSettings.scenes[0].enabled && EditorBuildSettings.scenes[0].path==CryptBuilder.ScenePath,
            "both the default build profile and explicit build target the current 04 / 05 scene");
        Check(chapter.GetComponent<DemoNavMeshActivation>().Ready && chapter.GetComponent<NavMeshAgent>().isOnNavMesh,
            "player agent registers after the baked surface becomes available");
        Check(chapter.elite.GetComponent<DemoNavMeshActivation>().Ready && chapter.elite.GetComponent<NavMeshAgent>().isOnNavMesh,
            "guardian agent registers after the baked surface becomes available");

        chapter.SetPreset(1);chapter.elite.enabled=false;
        int bp=chapter.progress.bp,c=chapter.progress.committedC,potions=chapter.progress.potions;
        var agent=chapter.GetComponent<NavMeshAgent>();
        chapter.Warp(chapter.postInfectionSpawn.position);yield return null;
        var route=new NavMeshPath();
        Check(agent.CalculatePath(chapter.preparationSpawn.position,route) && route.status==NavMeshPathStatus.PathComplete,
            "unlocked 04 to 05 passage has a complete real navigation path");
        chapter.Warp(chapter.preparationSpawn.position);yield return null;yield return null;
        Check(chapter.progress.resumeRoom==5 && chapter.Load() && chapter.progress.resumeRoom==5,
            "safe 05 arrival persists across JSON reload");
        chapter.RestoreSavedLocation();
        Check(Vector3.Distance(chapter.transform.position,chapter.preparationSpawn.position)<.2f,
            "continuing an exploratory 05 save uses its safe preparation entry");
        Check(agent.CalculatePath(chapter.postInfectionSpawn.position,route) && route.status==NavMeshPathStatus.PathComplete,
            "05 to 04 return path stays physically navigable outside combat");
        chapter.Warp(chapter.postInfectionSpawn.position);yield return null;yield return null;
        Check(chapter.progress.resumeRoom==4 && chapter.progress.bp==bp && chapter.progress.committedC==c && chapter.progress.potions==potions,
            "walking back into 04 preserves the same player's resources and records its room");
        chapter.Retry();
        Check(Vector3.Distance(chapter.transform.position,chapter.postInfectionSpawn.position)<.2f && chapter.progress.resumeRoom==4,
            "an infected 04 retry still uses the 04 checkpoint even with the north gate unlocked");

        chapter.Warp(chapter.preparationSpawn.position);
        Check(chapter.BeginBattle(),"combat save fixture starts from the actual 05 preparation position");
        chapter.progress.resumeRoom=4;
        chapter.progress.pendingC=5;
        chapter.progress.potions=1;
        chapter.Save();
        Check(chapter.Load(),"older encounter save with a stale 04 room marker loads");
        chapter.ApplyWorld();
        chapter.RestoreSavedLocation();
        Check(chapter.progress.resumeRoom==5 && chapter.InBattlePreparationArea &&
            !chapter.progress.InCombat && !chapter.arenaGate.activeSelf && chapter.progress.pendingC==0 &&
            chapter.progress.committedC==c && chapter.progress.potions==1 && chapter.progress.savedHP==100,
            "combat reload restores the 05 preparation area, clears transient combat and retains used supplies");

        string oldOverride=chapter.saveDirectoryOverride,oldRoot=chapter.saveRootOverride;
        chapter.ReturnToNormalSave();
        chapter.saveDirectoryOverride=null;chapter.saveRootOverride=Path.GetFullPath(CryptVerification.Evidence+"/slot-isolation");
        chapter.progress=CryptProgress.Preset(1);chapter.GetComponent<DemoHealth>().RestoreChapterHealth(73);chapter.Save();
        string normal=Path.Combine(chapter.SaveDirectory,"crypt-v1.json");string normalBytes=File.ReadAllText(normal);
        chapter.SetPreset(0);
        Check(chapter.DevelopmentSession && File.ReadAllText(normal)==normalBytes && chapter.SaveDirectory.EndsWith("Development"),
            "loading a development preset does not overwrite the normal save");
        Check(File.Exists(Path.Combine(chapter.SaveDirectory,"crypt-v1.json")),"development progress is saved to its isolated slot");
        chapter.ReturnToNormalSave();
        Check(!chapter.DevelopmentSession && chapter.progress.infected && chapter.progress.burstEquipped && chapter.GetComponent<DemoHealth>().Health==73,
            "normal progress and health can be restored after a destructive test preset");
        chapter.saveDirectoryOverride=oldOverride;chapter.saveRootOverride=oldRoot;

        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,40));
        var presentation=Camera.main.GetComponent<DemoPresentation>();
        presentation.SaveDirectoryOverride=Path.GetFullPath(CryptVerification.Evidence+"/presentation-saves");
        string key="test-"+DateTime.UtcNow.Ticks;int committed=0;
        var health=chapter.GetComponent<DemoHealth>();int hp=health.Health;
        var follow=Camera.main.GetComponent<DemoCamera>();float oldScale=Time.timeScale;float oldFov=Camera.main.fieldOfView;
        Vector3 playerBefore=chapter.transform.position,enemyBefore=chapter.elite.transform.position;
        float gameTime=Time.time;int pulses=chapter.ritual.CompletedPulses;
        Check(presentation.Play(key,2,t=>Camera.main.fieldOfView=oldFov+t,()=>committed++),"presentation can take control without a second camera");
        Check(!follow.enabled && DemoGameplayGate.WorldBlocked && Time.timeScale==0,"presentation owns follow camera and freezes gameplay time");
        health.TakeDamage(18);
        Check(health.Health==hp && !chapter.TryBurst(chapter.elite.transform.position) && !chapter.GetComponent<DemoMovement>().TryDodge(Vector3.forward),
            "damage, skills and dodging are blocked during a presentation");
        yield return new WaitForSecondsRealtime(.12f);
        Check(Vector3.Distance(playerBefore,chapter.transform.position)<.01f && Vector3.Distance(enemyBefore,chapter.elite.transform.position)<.01f
            && Mathf.Approximately(Time.time,gameTime) && chapter.ritual.CompletedPulses==pulses,"AI movement and ritual deadlines do not advance while control is withheld");
        presentation.SetPaused(true);float progress=presentation.Progress;
        yield return new WaitForSecondsRealtime(.08f);
        Check(Mathf.Approximately(progress,presentation.Progress),"pausing also suspends the unscaled presentation clock");
        presentation.Skip();presentation.Skip();
        Check(committed==1 && presentation.HasSeen(key),"skip commits exactly once and persists the watched marker");
        Check(!DemoPresentation.Active && follow.enabled && Mathf.Approximately(Time.timeScale,oldScale) && Mathf.Approximately(Camera.main.fieldOfView,oldFov),
            "skip restores camera ownership, FOV and the original gameplay clock");
        Check(DemoGameplayGate.InputBlocked,"the frame returning control drains presentation input");
        Check(!presentation.Play(key,.1f,null),"an already watched presentation is not replayed on the same save");
        yield return null;yield return null;yield return null;
        Check(!DemoGameplayGate.InputBlocked,"input becomes usable after the release frames");
        string canceled=key+"-cancel";
        Check(presentation.Play(canceled,2,null,()=>committed++),"a new presentation can be started after the previous one ends");
        presentation.enabled=false;
        Check(!DemoPresentation.Active && !presentation.HasSeen(canceled) && committed==1 && follow.enabled && Time.timeScale==oldScale,
            "disabling a presenter restores the world without committing an unfinished event");
        presentation.enabled=true;
        Check(presentation.Play(key+"-finish",.06f,null,()=>committed++),"natural completion uses the same event path as skipping");
        yield return new WaitForSecondsRealtime(.1f);
        Check(committed==2 && presentation.HasSeen(key+"-finish") && !DemoPresentation.Active,
            "natural completion persists exactly one event and releases control");
        yield return null;yield return null;yield return null;
        chapter.SetPreset(0);chapter.Interact("seal");
        Check(DemoPresentation.Active && chapter.Action=="Infection","existing infection uses the common presentation controls without adding an opening scene");
        presentation.Skip();yield return null;yield return null;yield return null;
        Check(chapter.progress.infected && chapter.progress.bp==20 && chapter.progress.committedC==25 && string.IsNullOrEmpty(chapter.Action),
            "skipping the real infection commits its original resources and clears the action");
        chapter.Interact("seal");
        Check(chapter.progress.committedC==25 && !DemoPresentation.Active,"reinvestigating an infected seal cannot repeat its event or cost");
        chapter.SetPreset(1);chapter.elite.enabled=true;
    }
}
