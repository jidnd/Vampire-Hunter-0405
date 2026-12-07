using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public sealed partial class CryptCinematicVerificationDriver
{
    AudioSource ChapterAudio(string field)=> (AudioSource)typeof(CryptSoundscape).GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(chapter.GetComponent<CryptSoundscape>());
    IEnumerator FlowFixChecks()
    {
        Fresh(1,"outside-entry");yield return null;
        int bp=chapter.progress.bp,c=chapter.progress.committedC;
        foreach(float z in new[]{31f,33.4f,33.7f})
        {
            chapter.Warp(new Vector3(0,0,z));chapter.autoLoad=true;chapter.TogglePreparation();
            Check(!chapter.InBattlePreparationArea && !chapter.BeginBattle() && chapter.PreparationOpen && Time.timeScale==0,"outside or overlapping the gate cannot start battle or dismiss preparation at z="+z);
            Check(!presentation.IsPlaying && !chapter.progress.InCombat && !chapter.arenaGate.activeSelf && chapter.progress.bp==bp && chapter.progress.committedC==c,"rejected gate entry cannot reveal the guardian, lock the player out or change resources at z="+z);
            chapter.TogglePreparation();chapter.Interact("start");
            Check(!chapter.progress.InCombat && !presentation.IsPlaying,"scene start interaction uses the same safe-side check at z="+z);
            chapter.autoLoad=false;
        }
        chapter.Warp(new Vector3(0,0,34.2f));chapter.autoLoad=true;
        Check(chapter.InBattlePreparationArea && !chapter.BeginBattle() && sequence.Current==CryptSequence.Guardian,"a first safe entry still reveals 05 before accepting a fight request");
        presentation.Skip();yield return null;yield return null;yield return null;
        chapter.autoLoad=false;chapter.Warp(new Vector3(0,0,31));chapter.TogglePreparation();
        Check(sequence.GuardianSeen && !chapter.BeginBattle() && !chapter.arenaGate.activeSelf,"watched or skipped guardian arrival cannot bypass the outside gate check");chapter.TogglePreparation();
        chapter.Warp(new Vector3(0,0,34.2f));chapter.progress.bp=0;chapter.TogglePreparation();
        Check(chapter.InBattlePreparationArea && chapter.BeginBattle() && !chapter.PreparationOpen && Time.timeScale==1 && chapter.progress.bp==20,"a clear safe-side request starts battle and preserves exactly one minimum-BP grant");
        yield return new WaitForSeconds(.4f);var route=new NavMeshPath();
        Check(chapter.GetComponent<NavMeshAgent>().CalculatePath(chapter.preparationSpawn.position,route) && route.status==NavMeshPathStatus.PathComplete && chapter.transform.position.z>33.4f,"closing the arena gate leaves the accepted player connected to its preparation area");

        Fresh(0,"all-audio-pause");chapter.Warp(new Vector3(0,0,18.8f));chapter.Interact("seal");
        yield return new WaitForSecondsRealtime(.35f);
        var heart=ChapterAudio("heart");var ambient=ChapterAudio("ambient");var events=ChapterAudio("events");
        Check(heart.isPlaying && ambient.isPlaying && events.isPlaying,"infection starts the original chapter heartbeat, room ambience and event sound");
        presentation.SetPaused(true);yield return null;yield return null;
        int heartAt=heart.timeSamples,ambientAt=ambient.timeSamples,eventAt=events.timeSamples;float volume=heart.volume;
        yield return new WaitForSecondsRealtime(.2f);
        Check(!heart.isPlaying && !ambient.isPlaying && !events.isPlaying && Camera.main.GetComponents<AudioSource>().All(x=>!x.isPlaying),"cinematic pause now covers original chapter sounds and director sounds");
        Check(heart.timeSamples==heartAt && ambient.timeSamples==ambientAt && events.timeSamples==eventAt && heart.volume==volume,"paused chapter audio preserves its sample positions and heartbeat mix");
        chapter.GetComponent<CryptSoundscape>().Cue("infection");
        Check(!events.isPlaying,"a late event cue cannot restart sound while the sequence is paused");
        presentation.SetPaused(false);yield return null;yield return null;yield return new WaitForSecondsRealtime(.15f);
        // PlayOneShot has no primary clip clock; its timeSamples is not a one-shot progress meter.
        Check(heart.isPlaying && ambient.isPlaying && events.isPlaying && heart.timeSamples!=heartAt,"resuming advances the retained heartbeat and resumes the paused original one-shot / heart="+heart.isPlaying+", ambient="+ambient.isPlaying+", event="+events.isPlaying+", heartSamples="+heart.timeSamples+", previous="+heartAt);
        presentation.SetPaused(true);yield return null;yield return null;presentation.Skip();yield return null;yield return null;yield return null;
        Check(heart.isPlaying && ambient.isPlaying && chapter.progress.infected && chapter.progress.bp==20 && chapter.progress.committedC==25,"skipping while paused releases chapter audio and commits one original infection result");
        Fresh(1,"audio-cancel");sequence.PlayGuardian();presentation.SetPaused(true);yield return null;yield return null;
        presentation.Cancel();yield return null;yield return null;yield return null;
        Check(heart.isPlaying && ambient.isPlaying && !DemoPresentation.Active && Time.timeScale==1,"canceling a paused reveal restores chapter audio and gameplay");

        Fresh(0,"entrance-cache");sequence.PlayEntrance();presentation.Skip();yield return null;yield return null;yield return null;
        using(var locked=new FileStream(Path.Combine(presentation.SaveDirectoryOverride,"seen-v1.json"),FileMode.Open,FileAccess.Read,FileShare.None))
        {
            chapter.autoLoad=true;
            for(int i=0;i<90;i++)yield return null;
            Check(!presentation.IsPlaying && !sequence.PlayEntrance(),"watched 04 stays cached through 90 automatic-entry frames even with its JSON unavailable");
            chapter.autoLoad=false;
        }
        Fresh(1,"guardian-cache");sequence.PlayGuardian();presentation.Skip();yield return null;yield return null;yield return null;
        using(var locked=new FileStream(Path.Combine(presentation.SaveDirectoryOverride,"seen-v1.json"),FileMode.Open,FileAccess.Read,FileShare.None))
        {
            chapter.autoLoad=true;bool retained=true;
            for(int i=0;i<90;i++){retained&=sequence.GuardianSeen;yield return null;}
            Check(retained && !presentation.IsPlaying,"watched 05 and repeated GuardianSeen queries use memory while the store is locked for 90 frames");
            chapter.autoLoad=false;
        }
        string oldOverride=chapter.saveDirectoryOverride,oldRoot=chapter.saveRootOverride;
        chapter.saveDirectoryOverride=null;chapter.saveRootOverride=Path.Combine(root,"cache-slots",DateTime.UtcNow.Ticks.ToString());
        chapter.ReturnToNormalSave();chapter.progress=CryptProgress.Preset(1);chapter.ApplyWorld();chapter.Warp(chapter.preparationSpawn.position);chapter.Save();
        Check(!sequence.GuardianSeen,"switching to a fresh normal slot invalidates the previous watched cache");
        sequence.PlayGuardian();presentation.Skip();yield return null;yield return null;yield return null;
        Check(sequence.GuardianSeen,"normal slot caches its completed guardian reveal");
        chapter.SetPreset(1);Check(!sequence.GuardianSeen,"the isolated Development slot does not inherit normal-slot watched markers");
        chapter.ReturnToNormalSave();Check(sequence.GuardianSeen && !sequence.PlayGuardian(),"returning to normal progress reloads that slot's own watched marker");
        presentation.SaveDirectoryOverride=Path.Combine(root,"watched","direct-change-"+DateTime.UtcNow.Ticks);
        Check(!sequence.GuardianSeen && sequence.PlayGuardian(),"an explicit presentation-store change invalidates the cache before the next play request");
        presentation.Cancel();yield return null;yield return null;yield return null;
        Check(!sequence.GuardianSeen,"cancel does not add an unwatched reveal to the cache");
        chapter.saveDirectoryOverride=oldOverride;chapter.saveRootOverride=oldRoot;chapter.SetPreset(0);
    }
}
