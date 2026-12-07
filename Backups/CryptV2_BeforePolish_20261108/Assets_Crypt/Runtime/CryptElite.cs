using UnityEngine;
using UnityEngine.AI;

namespace VampireHunter.Crypt
{
    [RequireComponent(typeof(DemoEnemy),typeof(NavMeshAgent))]
    public sealed class CryptElite : MonoBehaviour, IDemoEnemyHooks
    {
        public CryptChapter chapter;
        public GameObject shield;
        public Animator animator;
        public Vector3 home = new Vector3(0,0,45);
        public bool Shielded => Time.time >= brokenUntil;
        public float HealthFraction => body ? body.Health/(float)body.maxHealth : 1;
        public string AttackState { get; private set; }
        public const float HeavyRange=2.4f, HeavyHalfAngle=60;
        public bool PreparingHeavyStrike => attacking;
        public Vector3 HeavyDirection { get; private set; }=Vector3.forward;
        public Vector3 HeavyOrigin { get; private set; }
        DemoEnemy body;
        NavMeshAgent agent;
        DemoHealth player;
        float brokenUntil,attackAt,readyAt;
        bool attacking;
        void Awake() { Cache(); }
        void Cache(){body=GetComponent<DemoEnemy>();agent=GetComponent<NavMeshAgent>(); if(chapter)player=chapter.GetComponent<DemoHealth>();}
        public void ResetEncounter()
        {
            Cache(); attacking=false; brokenUntil=0; readyAt=Time.time+1;HeavyOrigin=home;HeavyDirection=transform.forward;
            if(agent.enabled && agent.isOnNavMesh){agent.isStopped=false;body.ResetForRetry(home);}
            if(shield)shield.SetActive(true);
            if(animator){animator.applyRootMotion=false;animator.Play("Idle");}
        }
        void Update()
        {
            if(!chapter || !player) { Cache(); return; }
            if(!chapter.progress.InCombat || player.IsDead || EvidenceInspection.IsOpen || chapter.ModalOpen || chapter.PreparationOpen)
            { if(agent.isOnNavMesh)agent.isStopped=true; return; }
            if(!body.IsAlive || !agent.isOnNavMesh)return;
            if(shield)shield.SetActive(Shielded);
            Vector3 delta=player.transform.position-transform.position;delta.y=0;
            if(attacking)
            {
                if(Time.time>=attackAt)
                {
                    if(ContainsHeavyStrike(player.transform.position))
                    {
                        bool blocked=Physics.Linecast(HeavyOrigin+Vector3.up,player.transform.position+Vector3.up,out var hit);
                        if(!blocked || hit.collider.GetComponent<DemoHealth>())player.TakeDamage(18);
                    }
                    attacking=false; readyAt=Time.time+1.4f; AttackState="Recovery";
                }
                return;
            }
            if(Time.time<readyAt){agent.isStopped=true;return;}
            if(delta.sqrMagnitude>.01f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(delta),180*Time.deltaTime);
            if(delta.magnitude<=2.1f)
            {
                agent.isStopped=true; attacking=true;attackAt=Time.time+.9f;AttackState="Heavy strike";
                HeavyOrigin=transform.position;HeavyDirection=delta.sqrMagnitude>.001f?delta.normalized:transform.forward;
                transform.rotation=Quaternion.LookRotation(HeavyDirection);
                if(animator)animator.CrossFadeInFixedTime("Attack",.1f);
                CryptEffects.FanTelegraph(HeavyOrigin,HeavyDirection,HeavyRange,HeavyHalfAngle,.9f);
            }
            else
            {
                agent.isStopped=false;agent.speed=Shielded?1.25f:1.65f;agent.SetDestination(player.transform.position);
                AttackState="Approach";
                if(animator && !animator.GetCurrentAnimatorStateInfo(0).IsName("Run"))animator.CrossFadeInFixedTime("Run",.1f);
            }
        }
        public bool ContainsHeavyStrike(Vector3 point)
        {
            Vector3 delta=point-HeavyOrigin;delta.y=0;
            return delta.sqrMagnitude<=HeavyRange*HeavyRange+.0001f && (delta.sqrMagnitude<.001f || Vector3.Dot(delta.normalized,HeavyDirection)>=Mathf.Cos(HeavyHalfAngle*Mathf.Deg2Rad)-.0001f);
        }
        public void ReceiveBasicHit(int amount)
        {
            if(!chapter.progress.InCombat || !body.IsAlive)return;
            chapter.progress.GainBP(4);
            if(!Shielded)Damage(amount);
            else CryptEffects.Spark(transform.position+Vector3.up);
        }
        public void ReceiveBurst(int amount)
        {
            if(!chapter.progress.InCombat || !body.IsAlive)return;
            bool wasShielded=Shielded;brokenUntil=Time.time+7; if(shield)shield.SetActive(false);
            if(wasShielded){CryptEffects.Shatter(transform.position+Vector3.up);chapter.GetComponent<CryptSoundscape>()?.Cue("crack");if(Camera.main)Camera.main.GetComponent<CryptCameraFeedback>()?.Kick(.1f,.22f);}
            attacking=false;readyAt=Time.time+1.2f; Damage(amount);
        }
        void Damage(int amount)
        {
            body.ApplyChapterDamage(amount);
            if(!body.IsAlive)chapter.Cleared();
        }
    }
}
