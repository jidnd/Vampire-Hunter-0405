using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public sealed partial class CryptVerificationDriver
{
    IEnumerator OperationChecks()
    {
        string originalDirectory=chapter.saveDirectoryOverride;
        string root=Path.GetFullPath(CryptVerification.Evidence+"/ops/"+Guid.NewGuid().ToString("N").Substring(0,8));
        var health=chapter.GetComponent<DemoHealth>();var movement=chapter.GetComponent<DemoMovement>();
        var agent=chapter.GetComponent<NavMeshAgent>();var presenter=Camera.main.GetComponent<DemoPresentation>();
        chapter.InputOverride=()=>scriptedInput;scriptedInput=default;
        try
        {
            chapter.SetPreset(0);chapter.saveDirectoryOverride=Path.Combine(root,"missing");
            Check(!chapter.Load() && !chapter.SaveRecoveryRequired && Time.timeScale==1,"first launch without save files remains a playable new game");
            chapter.Save();string path=Path.Combine(chapter.SaveDirectory,"crypt-v1.json");
            Check(File.Exists(path) && !chapter.SaveWriteFailed,"first save creates a readable primary");
            string good=File.ReadAllText(path);
            File.WriteAllText(path,"{broken primary");File.WriteAllText(path+".bak","{broken backup");
            Check(!chapter.Load() && chapter.SaveRecoveryRequired && chapter.SessionBlocked && Time.timeScale==0,"two unreadable saves stop gameplay and pause instead of silently starting over");
            chapter.Save();chapter.SendMessage("OnApplicationQuit");
            Check(File.ReadAllText(path)=="{broken primary" && File.ReadAllText(path+".bak")=="{broken backup","automatic and quit saves cannot overwrite unreadable originals");
            Check(!chapter.TogglePreparation() && !chapter.BeginBattle() && !chapter.TryHeal(false),"save recovery blocks menu, combat and healing input");
            Check(!chapter.RetrySaveRecovery() && chapter.SaveRecoveryRequired,"a failed recovery retry keeps the original files protected");
            File.WriteAllText(path,good);
            Check(chapter.RetrySaveRecovery() && !chapter.SaveRecoveryRequired && Time.timeScale==1,"repairing a save and retrying restores play without replacing its progress");
            yield return null;yield return null;yield return null;

            File.WriteAllText(path,"{primary lost");File.WriteAllText(path+".bak",good);
            Check(chapter.Load() && !string.IsNullOrEmpty(chapter.SaveNotice),"backup recovery is reported to the player");
            chapter.Save();
            Check(File.ReadAllText(path+".bak")==good && chapter.Load(),"saving recovered progress preserves the last valid backup instead of rotating corrupt bytes over it");

            File.WriteAllText(path,"{archive primary");File.WriteAllText(path+".bak","{archive backup");
            Check(!chapter.Load() && chapter.SaveRecoveryRequired,"new-game recovery fixture protects both unreadable files");
            Check(chapter.StartNewGameKeepingSave() && !chapter.SaveRecoveryRequired && !chapter.progress.infected,"explicit new game creates fresh progress only after preserving the old files");
            Check(File.ReadAllText(Path.Combine(chapter.RecoveryArchive,"crypt-v1.json"))=="{archive primary"
                && File.ReadAllText(Path.Combine(chapter.RecoveryArchive,"crypt-v1.json.bak"))=="{archive backup","recovery copies preserve exact primary and backup bytes");
            Check(chapter.Load() && !chapter.progress.infected && chapter.progress.savedHP==100,"the explicit new game persists and loads normally");
            yield return null;yield return null;yield return null;

            string blocked=Path.Combine(root,"not-a-directory");File.WriteAllText(blocked,"keep this file");
            chapter.saveDirectoryOverride=blocked;chapter.Save();
            Check(chapter.SaveWriteFailed && chapter.SaveNotice.Contains("NOT SAVED") && File.ReadAllText(blocked)=="keep this file","storage errors are caught and displayed without destroying the existing file");
            chapter.saveDirectoryOverride=Path.Combine(root,"writable");chapter.Save();
            Check(!chapter.SaveWriteFailed && chapter.SaveNotice==null && chapter.Load(),"retrying into writable storage saves current progress and clears the error");
            path=Path.Combine(chapter.SaveDirectory,"crypt-v1.json");chapter.Save();
            string primary=File.ReadAllText(path),backup=File.ReadAllText(path+".bak");
            using(var locked=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None))chapter.Save();
            Check(chapter.SaveWriteFailed && File.ReadAllText(path)==primary && File.ReadAllText(path+".bak")==backup,"a locked destination leaves primary and backup unchanged and reports the failed save");
            chapter.Save();Check(!chapter.SaveWriteFailed && chapter.Load(),"releasing a locked file allows a normal save retry");

            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;health.TakeDamage(1000);
            yield return Input(new CryptInputFrame{Escape=true});
            Check(health.IsDead && !chapter.PreparationOpen && !chapter.ModalOpen && chapter.Action==null && Time.timeScale==1,"Escape after death cannot open preparation or leave a hidden pause");
            Check(!chapter.TogglePreparation() && !chapter.TryHeal(false) && !chapter.TryBurst(chapter.transform.position),"death rejects direct preparation, healing and skill requests");
            chapter.Retry();yield return null;
            Check(!health.IsDead && health.Health==100 && !chapter.PreparationOpen && !chapter.ModalOpen && movement.Target==null && Time.timeScale==1,"death retry restores health, controls, selection and pause state together");

            chapter.SetPreset(1);chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,43.2f));
            var enemy=chapter.elite.GetComponent<DemoEnemy>();int bp=chapter.progress.bp,enemyHP=enemy.Health;
            Vector2 pointer=WorldPointer(enemy.transform.position+Vector3.up);
            yield return Input(new CryptInputFrame{Click=true,Pointer=pointer});
            Check(chapter.Notice.Contains("has not begun") && movement.Target==null && !agent.hasPath && chapter.Action==null,"a real screen ray on the unstarted guardian shows preparation guidance without chasing or swinging");
            yield return new WaitForSeconds(.8f);
            Check(!chapter.progress.InCombat && chapter.progress.bp==bp && enemy.Health==enemyHP,"preparation clicks neither start combat nor grant damage or blood");
            movement.SelectEnemy(enemy);yield return null;yield return null;
            Check(movement.Target==null && chapter.Action==null,"the timed attack entry also rejects an unstarted guardian selected through another caller");
            chapter.Warp(chapter.preparationSpawn.position);Check(chapter.BeginBattle(),"explicit start in preparation still begins the ritual normally");
            chapter.Warp(new Vector3(0,0,43.2f));movement.SelectEnemy(enemy);yield return new WaitForSeconds(1f);
            File.WriteAllText(Path.Combine(CryptVerification.Evidence,"operation-combat-state.txt"),"BP="+chapter.progress.bp+" / original="+bp+"\nEnemyHP="+enemy.Health+" / original="+enemyHP+"\nAction="+chapter.Action+"\nTarget="+movement.Target+"\nPlayer="+chapter.transform.position+"\nEnemy="+enemy.transform.position+"\nCanHit="+movement.CanHitTarget(enemy)+"\nNotice="+chapter.Notice);
            Check(chapter.progress.bp>bp && enemy.Health==enemyHP,"after explicit start shield hits still grant their original BP without body damage");

            chapter.SetPreset(1);chapter.progress.BeginCombat();chapter.progress.Win();
            chapter.progress.fragment=chapter.progress.survivorHeard=chapter.progress.essenceConsumed=true;
            chapter.progress.potions=1;chapter.progress.bp=31;health.RestoreChapterHealth(73);chapter.ApplyWorld();
            chapter.Warp(chapter.postInfectionSpawn.position);yield return null;yield return null;
            Check(chapter.progress.resumeRoom==4,"returning to 04 after clearing records room 04");
            chapter.Save();Check(chapter.Load(),"cleared 04 exploration save reloads");chapter.ApplyWorld();chapter.RestoreSavedLocation();
            Check(Vector3.Distance(chapter.transform.position,chapter.postInfectionSpawn.position)<.2f && chapter.progress.resumeRoom==4,"cleared exploration resumes in 04 instead of being forced to 05");
            Check(chapter.progress.cleared && chapter.progress.fragment && chapter.progress.survivorHeard && chapter.progress.essenceConsumed
                && chapter.progress.bp==31 && chapter.progress.potions==1 && chapter.progress.savedHP==73,"room restoration preserves completion, unique rewards and saved resources");
            chapter.Warp(chapter.preparationSpawn.position);yield return null;yield return null;
            chapter.Save();Check(chapter.Load(),"cleared 05 exploration save reloads");chapter.RestoreSavedLocation();
            Check(Vector3.Distance(chapter.transform.position,chapter.preparationSpawn.position)<.2f,"cleared exploration in 05 still resumes at its safe entry");
            chapter.Warp(chapter.postInfectionSpawn.position);chapter.Retry();
            Check(chapter.progress.resumeRoom==4 && Vector3.Distance(chapter.transform.position,chapter.postInfectionSpawn.position)<.2f,"an explicit retry while back in cleared 04 also keeps the correct checkpoint");

            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,42.6f));
            chapter.progress.pendingC=5;chapter.progress.potions=1;chapter.progress.resumeRoom=4;chapter.Save();
            Check(chapter.Load() && !chapter.progress.InCombat && chapter.progress.pendingC==0 && chapter.progress.resumeRoom==5
                && chapter.progress.potions==1 && chapter.progress.savedHP==100,"combat interruption still rolls back pending C and restores 05 while retaining used supplies");
            chapter.ApplyWorld();chapter.RestoreSavedLocation();chapter.BeginBattle();
            var ritual=chapter.ritual;ritual.BeginWarning(chapter.transform.position);
            chapter.SetWindowFocus(false);float time=Time.time;int hp=health.Health,pulses=ritual.CompletedPulses;
            yield return new WaitForSecondsRealtime(.25f);
            Check(chapter.FocusPaused && Time.timeScale==0 && Time.time==time && health.Health==hp && ritual.CompletedPulses==pulses && ritual.Warning,"window loss freezes the game clock, damage and a pending ritual warning");
            Check(!chapter.TryBurst(chapter.elite.transform.position) && !chapter.TogglePreparation() && !chapter.ResumeAfterFocus(),"unfocused play cannot cast, open preparation or resume itself");
            chapter.SetWindowFocus(true);yield return null;
            Check(chapter.FocusPaused && Time.timeScale==0,"regaining window focus leaves the game paused for explicit confirmation");
            Check(chapter.ResumeAfterFocus() && Time.timeScale==1 && !chapter.FocusPaused && ritual.Warning,"manual resume restores time and preserves the unfinished warning");
            yield return null;yield return null;yield return null;
            chapter.SetPreset(1);chapter.TogglePreparation();chapter.SetWindowFocus(false);chapter.SetWindowFocus(true);chapter.ResumeAfterFocus();
            Check(chapter.PreparationOpen && Time.timeScale==0,"focus resume preserves an already open preparation menu and its pause");
            yield return null;yield return null;yield return null;chapter.TogglePreparation();
            Check(!chapter.PreparationOpen && Time.timeScale==1,"closing the preserved menu restores the original game clock");
            chapter.OpenModal("Focus test","Story remains open.");chapter.SetWindowFocus(false);chapter.SetWindowFocus(true);chapter.ResumeAfterFocus();
            Check(chapter.ModalOpen && Time.timeScale==0,"focus resume also preserves an open story page");chapter.CloseModal();
            yield return null;yield return null;yield return null;

            chapter.SetPreset(0);chapter.Interact("seal");
            Check(presenter.IsPlaying && !chapter.progress.infected,"focus fixture starts the real pre-commit infection sequence");
            presenter.SetPaused(true);float progress=presenter.Progress;chapter.SetWindowFocus(false);
            yield return new WaitForSecondsRealtime(.25f);
            Check(presenter.Suspended && presenter.Paused && presenter.Progress==progress && !chapter.progress.infected,"focus loss suspends cinematic input and clock without prematurely committing infection");
            chapter.SetWindowFocus(true);chapter.ResumeAfterFocus();
            Check(!presenter.Suspended && presenter.Paused,"focus resume retains a cinematic that the player had already paused");
            presenter.SetPaused(false);presenter.Skip();
            Check(chapter.progress.infected && chapter.progress.committedC==25 && !presenter.IsPlaying && Time.timeScale==1,"resuming and skipping still commits infection once and returns control");
            yield return null;yield return null;yield return null;
        }
        finally
        {
            chapter.SetWindowFocus(true);chapter.ResumeAfterFocus();
            if(presenter.IsPlaying)presenter.Cancel();
            chapter.InputOverride=null;scriptedInput=default;
            chapter.saveDirectoryOverride=originalDirectory;
            chapter.SetPreset(0);chapter.elite.enabled=true;
        }
    }
}
