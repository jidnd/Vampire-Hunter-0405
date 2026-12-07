using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public sealed partial class CryptVerificationDriver
{
    sealed class BalanceResult
    {
        public string strategy;public int round,hp,damage,dodges,bursts,pulses,corruption;public bool cleared,missPaid;public float seconds;
        public string Csv()=>string.Join(",",strategy,round,cleared,seconds.ToString("F2",CultureInfo.InvariantCulture),hp,damage,dodges,bursts,pulses,corruption,missPaid);
    }
    IEnumerator BalanceChecks()
    {
        string csv=Path.Combine(CryptVerification.Evidence,"balance.csv");
        File.WriteAllText(csv,"strategy,round,cleared,seconds,hp_remaining,damage_taken,dodges,bursts,pulses,committed_c,paid_opening_miss\n");
        var runs=new List<BalanceResult>();var health=chapter.GetComponent<DemoHealth>();var movement=chapter.GetComponent<DemoMovement>();var agent=chapter.GetComponent<NavMeshAgent>();
        chapter.InputOverride=()=>scriptedInput;
        try
        {
            foreach(string strategy in new[]{"stand","dodge","miss_then_recover"})for(int round=0;round<3;round++)
            {
                scriptedInput=default;chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,43.2f));
                var enemy=chapter.elite.GetComponent<DemoEnemy>();movement.SelectEnemy(enemy);
                var result=new BalanceResult{strategy=strategy,round=round+1};float began=Time.time,retargetAt=0,lastDodgeAt=-100,pulseBegan=0;
                bool heavySeen=false,pulseSeen=false,heavyAttempt=false,pulseAttempt=false,castSeen=false,wasDodging=false;
                float previousCd=0;int lastHp=100;
                while(!chapter.progress.cleared && !health.IsDead && Time.time-began<45)
                {
                    scriptedInput=default;
                    bool heavy=chapter.elite.PreparingHeavyStrike,pulse=chapter.ritual.Warning;
                    if(heavy && !heavySeen)heavyAttempt=false;
                    if(pulse && !pulseSeen){pulseAttempt=false;pulseBegan=Time.time;}
                    bool canAct=chapter.CanBeginAction || chapter.Action=="Basic Attack";
                    bool mayDodge=strategy!="stand" && canAct && !movement.IsDodging && Time.time-lastDodgeAt>movement.dodgeCooldown+.01f;
                    if(mayDodge && heavy && !heavyAttempt && chapter.elite.HeavyWindupProgress>=.86f+round*.015f)
                    {scriptedInput=new CryptInputFrame{Dodge=true,Move=Vector2.right};heavyAttempt=true;}
                    else if(mayDodge && pulse && !pulseAttempt && Time.time-pulseBegan>=chapter.ritual.warningSeconds-.1f-round*.01f)
                    {scriptedInput=new CryptInputFrame{Dodge=true,Move=Vector2.right};pulseAttempt=true;}
                    else if(canAct && chapter.elite.Shielded && chapter.GetSkillStatus(CryptSkill.BloodBurst).Available)
                    {
                        Vector3 aim=strategy=="miss_then_recover" && !castSeen?new Vector3(5,0,42):chapter.elite.transform.position;
                        scriptedInput=new CryptInputFrame{Burst=true,Pointer=WorldPointer(aim)};
                    }
                    else if(!movement.IsDodging && Vector3.Distance(chapter.transform.position,enemy.transform.position)>movement.attackRange && !agent.hasPath && Time.time>=retargetAt)
                    {scriptedInput=new CryptInputFrame{Click=true,Pointer=WorldPointer(enemy.transform.position+Vector3.up)};retargetAt=Time.time+.3f;}
                    heavySeen=heavy;pulseSeen=pulse;
                    yield return null;
                    if(chapter.Action=="Blood Burst")castSeen=true;
                    if(movement.IsDodging && !wasDodging){result.dodges++;lastDodgeAt=Time.time;}
                    wasDodging=movement.IsDodging;
                    float cooldown=chapter.GetSkillStatus(CryptSkill.BloodBurst).CooldownRemaining;
                    if(cooldown>previousCd+.5f)
                    {
                        result.bursts++;
                        if(strategy=="miss_then_recover" && result.bursts==1 && enemy.Health==120 && chapter.elite.Shielded)result.missPaid=true;
                    }
                    previousCd=cooldown;result.damage+=Mathf.Max(0,lastHp-health.Health);lastHp=health.Health;
                    result.pulses=Mathf.Max(result.pulses,chapter.ritual.CompletedPulses);
                }
                scriptedInput=default;result.seconds=Time.time-began;result.cleared=chapter.progress.cleared;result.hp=health.Health;result.corruption=chapter.progress.committedC;
                runs.Add(result);File.AppendAllText(csv,result.Csv()+"\n");Debug.Log("CRYPT BALANCE "+result.Csv());
                Check(result.bursts>=1 && chapter.progress.potions==2,"balance "+strategy+" round "+result.round+" uses real blood releases with no forced damage, healing or potion support");
                if(strategy!="stand")Check(result.cleared && result.hp>0 && result.dodges>0,"balance "+strategy+" round "+result.round+" clears alive through actual Dodge and attack inputs");
                if(strategy=="miss_then_recover")Check(result.missPaid && result.bursts>=2,"balance recovery round "+result.round+" pays for a genuine miss then earns BP for another Burst");
                if(result.cleared)Check(chapter.progress.pendingC==0 && result.corruption==25+result.bursts*5,"balance "+strategy+" round "+result.round+" commits corruption exactly for its successful releases");
            }
            double standing=runs.Where(r=>r.strategy=="stand").Average(r=>r.damage),dodging=runs.Where(r=>r.strategy=="dodge").Average(r=>r.damage);
            Check(dodging<standing,"three scripted Dodge runs take less average damage than three stationary runs");
            File.WriteAllText(Path.Combine(CryptVerification.Evidence,"balance-summary.txt"),"Three real-AI runs per strategy. No forced enemy damage, HP restoration, healing, invulnerability extension or reward injection.\nStand mean damage="+standing.ToString("F2",CultureInfo.InvariantCulture)+"\nDodge mean damage="+dodging.ToString("F2",CultureInfo.InvariantCulture)+"\nAll miss-recovery clears="+runs.Where(r=>r.strategy=="miss_then_recover").All(r=>r.cleared)+"\nScripted reaction timings; not a human difficulty study. No parameter changes made.\n");
        }
        finally{chapter.InputOverride=null;scriptedInput=default;}
    }
}
