using UnityEngine;

namespace VampireHunter.Crypt
{
    public sealed class CryptRitualPulse : MonoBehaviour
    {
        public CryptChapter chapter;
        public float warningSeconds=1.7f, interval=7.5f, radius=2.4f;
        public int damage=12;
        public bool Warning { get; private set; }
        public Vector3 Target { get; private set; }
        public int CompletedPulses { get; private set; }
        public int InterruptedPulses { get; private set; }
        float nextAt,releaseAt;
        GameObject visual;
        public void ResetEncounter()
        {
            CancelVisual();Warning=false;CompletedPulses=InterruptedPulses=0;nextAt=Time.time+5;
        }
        void Update()
        {
            if(!chapter || !chapter.progress.InCombat || chapter.GetComponent<DemoHealth>().IsDead)
            {CancelVisual();Warning=false;return;}
            if(chapter.ModalOpen || EvidenceInspection.IsOpen || chapter.PreparationOpen)return;
            if(Warning)
            {
                if(Time.time>=releaseAt)
                {
                    Warning=false;CompletedPulses++;CancelVisual();
                    CryptEffects.Burst(Target,new Color(.85f,.04f,.12f),radius);
                    chapter.GetComponent<CryptSoundscape>()?.Cue("pulse");
                    Vector3 delta=chapter.transform.position-Target;delta.y=0;
                    if(delta.magnitude<=radius)chapter.GetComponent<DemoHealth>().TakeDamage(damage);
                    nextAt=Time.time+interval;
                }
            }
            else if(Time.time>=nextAt)BeginWarning(chapter.transform.position);
        }
        public bool BeginWarning(Vector3 target)
        {
            if(!chapter || !chapter.progress.InCombat || Warning)return false;
            Target=new Vector3(Mathf.Clamp(target.x,-7,7),.12f,Mathf.Clamp(target.z,37,50));
            Warning=true;releaseAt=Time.time+warningSeconds;
            visual=CryptEffects.Telegraph(Target,radius,warningSeconds);
            chapter.GetComponent<CryptSoundscape>()?.Cue("warning");return true;
        }
        public bool TryInterrupt(Vector3 burstPoint)
        {
            if(!Warning || Vector3.Distance(burstPoint,transform.position)>3.2f)return false;
            Warning=false;InterruptedPulses++;CancelVisual();nextAt=Time.time+interval;
            CryptEffects.Shatter(transform.position+Vector3.up*.8f);
            chapter.GetComponent<CryptSoundscape>()?.Cue("crack");return true;
        }
        void CancelVisual(){if(visual)Destroy(visual);visual=null;}
        void OnDisable(){CancelVisual();Warning=false;}
    }
}
