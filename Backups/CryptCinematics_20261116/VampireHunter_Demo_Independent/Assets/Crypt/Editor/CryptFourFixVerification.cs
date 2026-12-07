using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public sealed partial class CryptVerificationDriver
{
    DemoEnemy SetupMelee()
    {
        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;
        chapter.Warp(new Vector3(0,0,43.2f));chapter.elite.ReceiveBurst(30);
        return chapter.elite.GetComponent<DemoEnemy>();
    }
    IEnumerator FourFixChecks()
    {
        var movement=chapter.GetComponent<DemoMovement>();var health=chapter.GetComponent<DemoHealth>();
        chapter.SetPreset(3);chapter.Interact("preparation");
        Check(chapter.PreparationOpen && Time.timeScale==0,"preparation menu owns pause before attempting battle");
        Check(!chapter.BeginBattle() && chapter.PreparationOpen && !chapter.arenaGate.activeSelf && Time.timeScale==0,"missing Burst keeps the preparation menu visible without locking the arena");
        float paused=Time.time;yield return new WaitForSecondsRealtime(.15f);
        Check(Time.time==paused,"failed preparation request preserves a coherent paused clock");
        chapter.progress.burstEquipped=true;
        Check(chapter.BeginBattle() && !chapter.PreparationOpen && Time.timeScale==1 && chapter.arenaGate.activeSelf,"equipping Burst then retrying the same menu request starts battle and resumes time");
        Check(!chapter.BeginBattle() && Time.timeScale==1 && !chapter.PreparationOpen,"repeated start during combat cannot strand the clock in pause");

        chapter.SetPreset(1);health.RestoreChapterHealth(50);
        int bp=chapter.progress.bp,potions=chapter.progress.potions;
        Check(movement.TryDodge(Vector3.right),"start Dodge for reverse action-exclusion checks");
        Check(!chapter.TryBurst(chapter.transform.position+Vector3.forward),"Dodge rejects Blood Burst without replacing its movement");
        Check(!chapter.TryHeal(false) && !chapter.TryHeal(true) && !chapter.TryAbsorb(),"Dodge rejects potion, regeneration and essence channels");
        Check(movement.IsDodging && chapter.Action==null && chapter.progress.bp==bp && chapter.progress.potions==potions,"rejected requests preserve Dodge, resources and action state");
        yield return new WaitForSeconds(.9f);
        Check(chapter.TryHeal(false),"potion can start after Dodge finishes");
        Check(!movement.TryDodge(Vector3.right) && !chapter.TryBurst(chapter.transform.position+Vector3.forward) && !chapter.TryHeal(true),"active potion rejects Dodge, Burst and a second healing channel");
        health.TakeDamage(1);
        Check(chapter.Action=="Hit" && !movement.TryDodge(Vector3.right) && !chapter.TryHeal(false) && !chapter.TryBurst(chapter.transform.position),"effective hit interrupts healing and rejects new actions during stagger");
        yield return new WaitForSeconds(.25f);
        Check(chapter.progress.bp==bp && chapter.progress.potions==potions && health.Health==49,"interrupted pre-release potion consumes nothing and heals nothing");

        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));health.RestoreChapterHealth(50);
        Check(chapter.TryBurst(chapter.elite.transform.position),"start Burst for reciprocal action-exclusion checks");
        Check(!movement.TryDodge(Vector3.right) && !chapter.TryHeal(false) && !chapter.TryHeal(true),"Burst rejects Dodge and both heal types until recovery completes");
        yield return new WaitForSeconds(1);

        var enemy=SetupMelee();movement.SelectEnemy(enemy);
        int hp=enemy.Health;bp=chapter.progress.bp;
        yield return new WaitForSeconds(.1f);
        Check(chapter.BasicAttackPending && enemy.Health==hp && chapter.progress.bp==bp,"basic attack windup starts without immediate damage or BP gain");
        Check(chapter.GetComponent<HunterGameplayAnimator>().CurrentVisualState=="Attack","swing animation starts before the basic hit commits");
        yield return new WaitForSeconds(.25f);
        Check(enemy.Health==hp-10 && chapter.progress.bp==bp+4,"basic hit commits damage and on-hit BP at its release point");
        movement.SelectEnemy(null);
        Check(movement.TryDodge(Vector3.right) && chapter.Action==null && !chapter.TryBurst(enemy.transform.position),"Dodge replaces basic recovery without overlapping the next skill");
        yield return new WaitForSeconds(.9f);
        Check(enemy.Health==hp-10 && chapter.Action==null,"basic recovery neither repeats damage nor leaves a stale action lock");
        Check(chapter.GetComponent<HunterGameplayAnimator>().CurrentVisualState=="Idle","timed chapter animation does not replay an extra swing from the legacy attack clock");

        enemy=SetupMelee();hp=enemy.Health;movement.SelectEnemy(enemy);yield return new WaitForSeconds(.1f);
        Check(chapter.BasicAttackPending && chapter.TryBurst(enemy.transform.position) && chapter.Action=="Blood Burst","an explicit skill request replaces auto-attack windup instead of being starved by continuous attacks");
        movement.SelectEnemy(null);yield return new WaitForSeconds(.2f);
        Check(enemy.Health==hp,"cancelled auto-attack cannot commit during the replacement skill windup");
        yield return new WaitForSeconds(.4f);
        Check(enemy.Health==hp-30 && chapter.progress.bp==0 && chapter.progress.pendingC==5,"replacement Burst alone commits its single damage and resource transaction");

        enemy=SetupMelee();hp=enemy.Health;movement.SelectEnemy(enemy);yield return new WaitForSeconds(.1f);
        Check(chapter.BasicAttackPending && chapter.TogglePreparation() && chapter.PreparationOpen && Time.timeScale==0,"pause-menu request can stop continuous auto-attack without being starved");
        yield return new WaitForSecondsRealtime(.2f);
        Check(enemy.Health==hp && chapter.Action==null,"paused cancelled attack cannot commit damage");
        movement.SelectEnemy(null);chapter.TogglePreparation();yield return new WaitForSeconds(.35f);
        Check(Time.timeScale==1 && !chapter.PreparationOpen && enemy.Health==hp,"closing preparation after cancelling melee resumes time without a stale hit");

        enemy=SetupMelee();hp=enemy.Health;bp=chapter.progress.bp;movement.SelectEnemy(enemy);
        yield return new WaitForSeconds(.1f);health.TakeDamage(1);movement.SelectEnemy(null);
        yield return new WaitForSeconds(.35f);
        Check(enemy.Health==hp && chapter.progress.bp==bp,"effective damage cancels an unreleased basic hit and its BP reward");

        enemy=SetupMelee();hp=enemy.Health;bp=chapter.progress.bp;movement.SelectEnemy(enemy);
        yield return new WaitForSeconds(.1f);enemy.GetComponent<NavMeshAgent>().Warp(new Vector3(0,0,49));
        yield return new WaitForSeconds(.25f);movement.SelectEnemy(null);
        Check(enemy.Health==hp && chapter.progress.bp==bp,"target leaving melee range during windup avoids damage and on-hit reward");

        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,43.2f));
        float deadline=Time.time+3;
        while(!chapter.elite.PreparingHeavyStrike && Time.time<deadline)yield return null;
        Check(chapter.elite.PreparingHeavyStrike,"guardian begins a real heavy-strike windup");
        var origin=chapter.elite.HeavyOrigin;var direction=chapter.elite.HeavyDirection;
        Check(chapter.elite.ContainsHeavyStrike(origin+direction*1.8f) && !chapter.elite.ContainsHeavyStrike(origin-direction*1.8f),"heavy strike includes its front and excludes its rear");
        Check(!chapter.elite.ContainsHeavyStrike(origin+Quaternion.AngleAxis(70,Vector3.up)*direction*1.8f) && !chapter.elite.ContainsHeavyStrike(origin+direction*2.6f),"heavy strike rejects positions beyond fan angle or range");
        var fan=Object.FindObjectsOfType<LineRenderer>().Single(r=>r.name=="Guardian heavy strike warning");
        Check(fan.positionCount==66 && Enumerable.Range(0,fan.positionCount).All(i=>chapter.elite.ContainsHeavyStrike(fan.transform.TransformPoint(fan.GetPosition(i)))),"every telegraph boundary vertex uses the same heavy-strike shape");
        Screenshot("05-heavy-fan.png");chapter.Warp(origin-direction*1.7f);
        yield return new WaitForSeconds(.95f);
        Check(health.Health==100,"moving behind the guardian during windup avoids the actual heavy hit");
        chapter.elite.enabled=false;

        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,43.2f));
        deadline=Time.time+3;
        while(!chapter.elite.PreparingHeavyStrike && Time.time<deadline)yield return null;
        Check(chapter.elite.PreparingHeavyStrike,"guardian can repeat the encounter after resetting its fan state");
        chapter.Warp(chapter.elite.HeavyOrigin+chapter.elite.HeavyDirection*1.7f);
        yield return new WaitForSeconds(.95f);
        Check(health.Health==82,"remaining in the shown fan takes the existing 18 damage once");
        chapter.elite.enabled=false;yield return new WaitForSeconds(.25f);
        Check(health.Health==82,"heavy recovery does not produce repeated hit callbacks");

        // Exercise the motor, timed basic hits, guardian AI and ritual together without forced damage.
        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,43.2f));
        movement.SelectEnemy(chapter.elite.GetComponent<DemoEnemy>());deadline=Time.time+15;
        while(!chapter.progress.cleared && !health.IsDead && Time.time<deadline)
        {
            if(chapter.elite.Shielded && chapter.BurstReady && chapter.progress.bp>=CryptProgress.BurstCost)chapter.TryBurst(chapter.elite.transform.position);
            yield return null;
        }
        Check(chapter.progress.cleared && !health.IsDead,"actual timed player attacks can clear an encounter with both guardian AI and ritual active");
        Check(chapter.progress.committedC<=35 && !chapter.ritual.Warning && !chapter.ritual.gameObject.activeSelf,"integrated victory commits blood costs and clears the live ritual consistently");
        Screenshot("05-live-combat-cleared.png");

        // Keep the original no-hook chapter behavior covered while opting Crypt into timed hits.
        chapter.SetPreset(0);
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Shared/PlayerMotion/Prefabs/Hunter_SharedPlayer.prefab");
        var legacy=Object.Instantiate(prefab);
        foreach(var camera in legacy.GetComponentsInChildren<Camera>(true))Object.DestroyImmediate(camera.gameObject);
        var legacyMovement=legacy.GetComponent<DemoMovement>();legacy.GetComponent<SharedPlayerChapterBinding>().Bind(Camera.main);
        legacy.GetComponent<NavMeshAgent>().Warp(new Vector3(0,0,4));
        var target=new GameObject("Legacy regression target");target.transform.position=new Vector3(0,0,5.5f);
        var capsule=target.AddComponent<CapsuleCollider>();capsule.center=Vector3.up;capsule.height=2;capsule.radius=.3f;
        var legacyEnemy=target.AddComponent<DemoEnemy>();legacyEnemy.enabled=false;legacyEnemy.maxHealth=1000;legacyEnemy.ResetForRetry(target.transform.position);
        legacyMovement.SelectEnemy(legacyEnemy);yield return new WaitForSeconds(.15f);
        Check(legacy.GetComponent<IDemoTimedCombatHooks>()==null && legacyEnemy.Health==990,"legacy shared player without timed hooks retains its existing attack behavior");
        chapter.GetComponent<SharedPlayerChapterBinding>().Bind(Camera.main);
        Object.Destroy(legacy);Object.Destroy(target);yield return null;
        Check(Camera.main.GetComponent<DemoCamera>().target==chapter.transform,"legacy regression restores the real chapter camera before later captures and profiling");
    }
}
