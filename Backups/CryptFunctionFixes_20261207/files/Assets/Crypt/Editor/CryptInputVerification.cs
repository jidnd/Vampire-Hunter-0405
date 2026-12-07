using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public sealed partial class CryptVerificationDriver
{
    CryptInputFrame scriptedInput;
    IEnumerator Input(CryptInputFrame frame)
    {scriptedInput=frame;yield return null;scriptedInput=default;}
    Vector2 WorldPointer(Vector3 point)
    {
        var camera=Camera.main;var follow=camera.GetComponent<DemoCamera>();camera.transform.position=chapter.transform.position+follow.offset;camera.transform.LookAt(chapter.transform.position);
        return camera.WorldToScreenPoint(point);
    }
    Vector2 HudPointer(float x,float y)=>new Vector2(x/1440*Screen.width,(900-y)/900*Screen.height);
    int ActiveAimCount()=>Object.FindObjectsOfType<CryptEffects>().Count(f=>f.name=="Blood Burst aim marks");
    IEnumerator InputChecks()
    {
        var movement=chapter.GetComponent<DemoMovement>();var agent=chapter.GetComponent<NavMeshAgent>();var health=chapter.GetComponent<DemoHealth>();
        chapter.InputOverride=()=>scriptedInput;
        try
        {
            var enemy=SetupMelee();movement.SelectEnemy(enemy);int hp=enemy.Health,bp=chapter.progress.bp;
            yield return new WaitForSeconds(.1f);var start=chapter.transform.position;
            var ground=WorldPointer(new Vector3(3,0,41));
            Check(chapter.BasicAttackPending && !chapter.IsHudPoint(ground),"mouse retreat starts during a real windup with a visible world pointer");
            yield return Input(new CryptInputFrame{Click=true,Pointer=ground});
            Check(movement.Target==null && chapter.Action==null && agent.hasPath,"sampled mouse click cancels melee and establishes a retreat path before the next auto attack");
            yield return new WaitForSeconds(.45f);
            Check(Vector3.Distance(chapter.transform.position,start)>.5f && enemy.Health==hp && chapter.progress.bp==bp,"mouse retreat actually moves the motor and cancels the unreleased hit and BP reward");

            enemy=SetupMelee();movement.SelectEnemy(enemy);yield return new WaitForSeconds(.35f);hp=enemy.Health;bp=chapter.progress.bp;
            Check(chapter.Action=="Basic Attack" && !chapter.BasicAttackPending,"mouse recovery check begins after a committed basic hit");
            yield return Input(new CryptInputFrame{Click=true,Pointer=WorldPointer(new Vector3(3,0,41))});
            yield return new WaitForSeconds(.5f);
            Check(movement.Target==null && chapter.Action==null && enemy.Health==hp && chapter.progress.bp==bp,"mouse retreat in recovery preserves committed damage without creating a second swing");

            enemy=SetupMelee();movement.SelectEnemy(enemy);yield return new WaitForSeconds(.1f);hp=enemy.Health;
            var replacement=new GameObject("Input replacement target");replacement.transform.position=new Vector3(-1.4f,0,43.9f);
            var collider=replacement.AddComponent<CapsuleCollider>();collider.center=Vector3.up;collider.height=2;collider.radius=.35f;
            var other=replacement.AddComponent<DemoEnemy>();other.enabled=false;other.maxHealth=500;other.ResetForRetry(replacement.transform.position);
            yield return Input(new CryptInputFrame{Click=true,Pointer=WorldPointer(replacement.transform.position+Vector3.up)});
            Check(movement.Target==other && chapter.Action==null,"sampled enemy click replaces the selected target during melee windup");
            yield return new WaitForSeconds(.4f);
            Check(enemy.Health==hp && other.Health==500,"target switch cannot release an old-target hit or reset the basic interval");
            yield return new WaitForSeconds(.65f);
            Check(other.Health<500 && enemy.Health==hp,"auto attack subsequently resumes against only the newly selected enemy");
            movement.SelectEnemy(null);Object.Destroy(replacement);

            enemy=SetupMelee();movement.SelectEnemy(enemy);yield return new WaitForSeconds(.1f);hp=enemy.Health;start=chapter.transform.position;
            yield return Input(new CryptInputFrame{Move=Vector2.right,Burst=true,Pointer=WorldPointer(enemy.transform.position)});
            Check(chapter.Action=="Blood Burst" && chapter.HasBurstAim && !movement.IsDodging,"simultaneous direction plus Q starts Burst through the production Update input route");
            Check(Vector3.Distance(chapter.transform.position,start)<.05f && chapter.progress.bp==20 && enemy.Health==hp,"accepted moving cast stops locomotion and waits for release without an old melee hit");
            yield return new WaitForSeconds(.6f);
            Check(enemy.Health==hp-30 && chapter.progress.bp==0 && chapter.progress.pendingC==5,"moving Q commits only its intended single Burst transaction");

            enemy=SetupMelee();movement.SelectEnemy(enemy);yield return new WaitForSeconds(.1f);hp=enemy.Health;start=chapter.transform.position;
            scriptedInput=new CryptInputFrame{Move=Vector2.right};yield return new WaitForSeconds(.2f);scriptedInput=default;
            Check(chapter.Action==null && Vector3.Distance(chapter.transform.position,start)>.4f && enemy.Health==hp,"direction alone still cancels melee and moves through the shared motor");

            enemy=SetupMelee();movement.SelectEnemy(enemy);yield return new WaitForSeconds(.1f);
            yield return Input(new CryptInputFrame{Move=Vector2.right,Dodge=true});
            Check(movement.IsDodging && chapter.Action==null && chapter.progress.bp==20,"direction plus Space cancels melee into a directional Dodge without blood cost");

            enemy=SetupMelee();movement.SelectEnemy(enemy);yield return new WaitForSeconds(.1f);
            yield return Input(new CryptInputFrame{Move=Vector2.right,Dodge=true,Burst=true,Pointer=WorldPointer(enemy.transform.position)});
            Check(chapter.Action=="Blood Burst" && !movement.IsDodging,"same-frame Q and Space follow one action priority and never overlap cast with Dodge");

            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));
            foreach(var pointer in new[]{HudPointer(60,40),HudPointer(720,830),HudPointer(1180,190),HudPointer(560,60),HudPointer(1250,44)})
            {
                Check(chapter.IsHudPoint(pointer),"HUD aiming guard covers logical UI region "+pointer);
                yield return Input(new CryptInputFrame{Burst=true,Click=true,Pointer=pointer});
                Check(chapter.Action==null && !chapter.HasBurstAim && chapter.progress.bp==20 && chapter.BurstReady && movement.Target==null,"Q and click over HUD cannot cast, consume blood or select hidden world targets");
            }
            var world=WorldPointer(chapter.elite.transform.position);
            yield return Input(new CryptInputFrame{Burst=true,Click=true,Pointer=world,PointerOverUI=true});
            Check(chapter.Action==null && !chapter.HasBurstAim && chapter.progress.bp==20,"EventSystem UI also blocks an otherwise valid in-world aim point");
            yield return Input(new CryptInputFrame{Burst=true,Pointer=world});
            Check(chapter.Action=="Blood Burst" && chapter.HasBurstAim && ActiveAimCount()==1,"a valid world aim works immediately after blocked HUD requests");
            yield return new WaitForSeconds(.6f);
            Check(!chapter.HasBurstAim && ActiveAimCount()==0 && chapter.progress.bp==0 && chapter.progress.pendingC==5,"release clears only the windup marker while committing normal damage and cost");
            Check(Object.FindObjectsOfType<ParticleSystem>().Any(p=>p.name=="Blood burst streaks" && p.particleCount>0),"clearing the aim marker preserves the already released Burst particles");

            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));
            WorldPointer(chapter.transform.position);
            var gap=HudPointer(1094,310);
            Check(!chapter.IsHudPoint(gap) && !chapter.IsHudPoint(HudPointer(1070,60)) && !chapter.IsHudPoint(HudPointer(15,820)),
                "unpainted areas around the objective, top controls and status panels accept world input");
            yield return Input(new CryptInputFrame{Click=true,Pointer=gap});
            Check(agent.hasPath,"a sampled click in the former objective dead zone establishes a movement path");
            yield return Input(new CryptInputFrame{Burst=true,Pointer=gap});
            Check(chapter.Action=="Blood Burst" && chapter.HasBurstAim,"Q also aims at valid ground in the former objective dead zone");

            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));
            yield return Input(new CryptInputFrame{Burst=true,Pointer=WorldPointer(chapter.elite.transform.position)});
            yield return new WaitForSeconds(.1f);health.TakeDamage(1);
            Check(!chapter.HasBurstAim && ActiveAimCount()==0 && chapter.Action=="Hit" && chapter.progress.bp==20 && chapter.BurstReady,"effective pre-release hit immediately hides the cancelled aim with zero cost or cooldown");
            yield return new WaitForSeconds(.25f);
            yield return Input(new CryptInputFrame{Burst=true,Pointer=WorldPointer(chapter.elite.transform.position)});
            Check(chapter.HasBurstAim && ActiveAimCount()==1,"a fresh cast after interruption owns exactly one marker");
            chapter.Retry();
            Check(!chapter.HasBurstAim && ActiveAimCount()==0 && chapter.Action==null,"checkpoint retry immediately removes an active windup marker");

            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));
            yield return Input(new CryptInputFrame{Burst=true,Pointer=WorldPointer(chapter.elite.transform.position)});
            health.TakeDamage(1000);
            Check(health.IsDead && !chapter.HasBurstAim && ActiveAimCount()==0 && chapter.progress.bp==20,"death removes the windup marker without releasing or charging the skill");
            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));
            yield return Input(new CryptInputFrame{Burst=true,Pointer=WorldPointer(chapter.elite.transform.position)});
            chapter.SetPreset(0);
            Check(!chapter.HasBurstAim && ActiveAimCount()==0,"loading a development preset clears a previous active aim");
            yield return new WaitForSeconds(.65f);
            Check(!chapter.progress.infected && chapter.progress.bp==0 && chapter.Action==null && ActiveAimCount()==0,"cancelled old cast cannot resolve after resetting the chapter");

            chapter.SetPreset(1);health.RestoreChapterHealth(50);
            yield return Input(new CryptInputFrame{Potion=true});
            Check(chapter.Action=="Potion","sampled potion input still starts its protected channel");
            start=chapter.transform.position;
            yield return Input(new CryptInputFrame{Move=Vector2.right,Click=true,Dodge=true,Burst=true,Pointer=WorldPointer(new Vector3(3,0,35.5f))});
            Check(chapter.Action=="Potion" && !movement.IsDodging && Vector3.Distance(chapter.transform.position,start)<.05f,"new pointer and keyboard routing cannot cancel a protected healing channel");
            yield return new WaitForSeconds(1.4f);
            Check(health.Health==75 && chapter.progress.potions==1 && chapter.progress.bp==20,"protected healing completes once with its existing resource rules");

            chapter.SetPreset(1);
            yield return Input(new CryptInputFrame{Escape=true});
            Check(chapter.PreparationOpen && Time.timeScale==0,"sampled Escape still opens preparation and pauses time");
            yield return Input(new CryptInputFrame{Click=true,Burst=true,Pointer=WorldPointer(new Vector3(2,0,37))});
            Check(chapter.Action==null && !chapter.HasBurstAim && chapter.progress.bp==20,"preparation modal rejects all sampled world commands");
            yield return Input(new CryptInputFrame{Escape=true});
            Check(!chapter.PreparationOpen && Time.timeScale==1,"sampled Escape closes preparation and resumes time");
        }
        finally{chapter.InputOverride=null;scriptedInput=default;}
    }
}
