using System.Collections;
using System.IO;
using UnityEngine;
using VampireHunter.Crypt;

public sealed partial class CryptVerificationDriver
{
    IEnumerator CaptureHud(string name)
    {
        File.WriteAllText(Path.Combine(CryptVerification.Evidence,name+".state.txt"),chapter.GetSkillStatus(CryptSkill.BloodBurst).Status+" / "+chapter.GetSkillStatus(CryptSkill.Potion).Status+" / "+chapter.GetSkillStatus(CryptSkill.Regeneration).Status);
        yield return new WaitForSecondsRealtime(.15f);
    }
    IEnumerator FeedbackChecks()
    {
        var health=chapter.GetComponent<DemoHealth>();var movement=chapter.GetComponent<DemoMovement>();var indicator=chapter.GetComponent<CryptTargetIndicator>();
        chapter.SetPreset(0);health.RestoreChapterHealth(50);
        Check(!chapter.GetSkillStatus(CryptSkill.BloodBurst).Available && chapter.GetSkillStatus(CryptSkill.BloodBurst).Status=="LOCKED" && chapter.GetSkillStatus(CryptSkill.Potion).Available,"Human keeps blood skills locked while its ordinary potion remains available");
        yield return CaptureHud("hud-human.png");
        chapter.SetPreset(3);health.RestoreChapterHealth(50);
        Check(chapter.GetSkillStatus(CryptSkill.BloodBurst).Status=="NOT EQUIPPED" && !chapter.TryBurst(chapter.transform.position+Vector3.forward),"not-equipped HUD state and real Burst request agree");
        chapter.SetPreset(2);health.RestoreChapterHealth(50);
        Check(chapter.GetSkillStatus(CryptSkill.BloodBurst).Status=="NEED 20 BP" && chapter.GetSkillStatus(CryptSkill.Regeneration).Status=="NEED 15 BP","HUD distinguishes each blood ability's missing resource requirement");
        Check(!chapter.TryBurst(chapter.transform.position+Vector3.forward) && !chapter.TryHeal(true) && chapter.progress.bp==0,"resource-disabled HUD skills also reject their actual requests without charge");
        yield return CaptureHud("hud-no-bp.png");
        chapter.SetPreset(1);health.RestoreChapterHealth(50);
        Check(chapter.GetSkillStatus(CryptSkill.BloodBurst).Available && chapter.GetSkillStatus(CryptSkill.Regeneration).Available && chapter.GetSkillStatus(CryptSkill.Potion).Available,"all three skill cards become ready when their real conditions are met");
        yield return CaptureHud("hud-ready.png");
        chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));
        Check(chapter.TryBurst(chapter.elite.transform.position) && chapter.GetSkillStatus(CryptSkill.BloodBurst).Status=="CASTING" && chapter.GetSkillStatus(CryptSkill.BloodBurst).CooldownRemaining==0,"Burst shows casting without starting cooldown before release");
        yield return new WaitForSeconds(.55f);
        Check(chapter.GetSkillStatus(CryptSkill.BloodBurst).Status=="RECOVERY" && chapter.GetSkillStatus(CryptSkill.BloodBurst).CooldownRemaining>2.8f,"successful release starts the visible cooldown during recovery");
        yield return new WaitForSeconds(.4f);
        var cooling=chapter.GetSkillStatus(CryptSkill.BloodBurst);
        Check(!cooling.Available && cooling.Status.StartsWith("CD ") && cooling.CooldownRemaining>2 && !chapter.TryBurst(chapter.elite.transform.position),"cooldown countdown and actual re-cast denial use the same state");
        yield return CaptureHud("hud-cooldown.png");
        chapter.TogglePreparation();float paused=chapter.GetSkillStatus(CryptSkill.BloodBurst).CooldownRemaining;
        yield return new WaitForSecondsRealtime(.2f);
        Check(chapter.GetSkillStatus(CryptSkill.BloodBurst).Status=="PAUSED" && Mathf.Approximately(chapter.GetSkillStatus(CryptSkill.BloodBurst).CooldownRemaining,paused),"preparation pauses the displayed cooldown together with the game clock");chapter.TogglePreparation();
        chapter.progress.bp=50;health.RestoreChapterHealth(50);
        Check(chapter.TryHeal(true) && chapter.GetSkillStatus(CryptSkill.Regeneration).Status=="CHANNELING","regeneration shows its real channel state");
        yield return new WaitForSeconds(1.45f);
        Check(health.Health==85 && chapter.progress.bp==35 && chapter.GetSkillStatus(CryptSkill.Regeneration).Status.StartsWith("CD ") && chapter.GetSkillStatus(CryptSkill.Regeneration).CooldownRemaining>5.5f,"regeneration retains its healing and cost while exposing the six-second cooldown");
        chapter.Retry();health.RestoreChapterHealth(50);
        Check(chapter.GetSkillStatus(CryptSkill.BloodBurst).Available && chapter.GetSkillStatus(CryptSkill.Regeneration).Available,"retry resets both cooldown cards consistently with gameplay");
        health.RestoreChapterHealth(100);
        Check(chapter.GetSkillStatus(CryptSkill.Potion).Status=="FULL HP" && chapter.GetSkillStatus(CryptSkill.Regeneration).Status=="FULL HP","healing cards explain full health instead of appearing unresponsive");
        health.RestoreChapterHealth(50);chapter.progress.potions=0;
        Check(chapter.GetSkillStatus(CryptSkill.Potion).Status=="NO POTIONS" && !chapter.TryHeal(false),"empty potion inventory is reflected in the card and actual use check");
        chapter.progress.permanentFallen=true;chapter.progress.committedC=100;chapter.progress.potions=2;
        Check(chapter.GetSkillStatus(CryptSkill.Potion).Status=="UNAVAILABLE" && !chapter.TryHeal(false) && chapter.GetSkillStatus(CryptSkill.BloodBurst).Cost.Contains("+0 C"),"Fallen HUD reflects prohibited potions and the current zero additional blood corruption rule");
        Check(chapter.TryBurst(chapter.transform.position+Vector3.forward),"Fallen cast still starts through its actual status gate");yield return new WaitForSeconds(.95f);
        Check(chapter.progress.committedC==100 && chapter.Notice.Contains("+0 Corruption"),"released Fallen cost message agrees with the zero-corruption skill card");

        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,43.2f));
        var enemy=chapter.elite.GetComponent<DemoEnemy>();movement.SelectEnemy(enemy);yield return null;yield return null;
        Check(indicator && indicator.Visible && indicator.CurrentTarget==enemy && indicator.Mode=="ATTACKING","selected enemy gets gold brackets and a live attacking state");
        Screenshot("selected-guardian.png");yield return CaptureHud("hud-target-selected.png");
        var marker=chapter.transform.Find("Selected enemy gold brackets");
        Check(marker && Vector3.Distance(marker.position,enemy.transform.position+Vector3.up*.09f)<.01f && marker.GetComponentInChildren<Collider>()==null,"target marker follows the enemy feet and never intercepts clicks");
        chapter.TogglePreparation();yield return null;yield return null;
        Check(!indicator.Visible && indicator.CurrentTarget==null,"opening preparation hides target brackets");
        chapter.TogglePreparation();yield return null;yield return null;
        Check(indicator.Visible && indicator.CurrentTarget==enemy,"closing preparation restores the still-selected enemy marker");

        var otherObject=new GameObject("Feedback target switch");otherObject.transform.position=new Vector3(-1.4f,0,43.9f);
        var capsule=otherObject.AddComponent<CapsuleCollider>();capsule.center=Vector3.up;capsule.height=2;
        var other=otherObject.AddComponent<DemoEnemy>();other.enabled=false;other.maxHealth=500;other.ResetForRetry(otherObject.transform.position);
        movement.SelectEnemy(other);yield return null;yield return null;
        Check(indicator.Visible && indicator.CurrentTarget==other,"target brackets move to a newly selected enemy");
        otherObject.SetActive(false);yield return null;yield return null;
        Check(!indicator.Visible,"inactive or removed enemies cannot retain a target marker");Object.Destroy(otherObject);
        movement.SelectEnemy(enemy);yield return null;yield return null;
        chapter.InputOverride=()=>scriptedInput;
        yield return Input(new CryptInputFrame{Click=true,Pointer=WorldPointer(new Vector3(3,0,41))});yield return null;
        Check(movement.Target==null && !indicator.Visible,"a world retreat click clears the selected-target presentation");chapter.InputOverride=null;
        movement.SelectEnemy(enemy);yield return null;yield return null;health.TakeDamage(1000);yield return null;yield return null;
        Check(!indicator.Visible && !chapter.GetSkillStatus(CryptSkill.BloodBurst).Available && chapter.GetSkillStatus(CryptSkill.BloodBurst).Status=="DEFEATED","player death hides selection and disables skill cards");
        chapter.Retry();yield return null;yield return null;
        Check(!indicator.Visible && movement.Target==null,"checkpoint retry leaves no stale enemy selection");
    }
}
