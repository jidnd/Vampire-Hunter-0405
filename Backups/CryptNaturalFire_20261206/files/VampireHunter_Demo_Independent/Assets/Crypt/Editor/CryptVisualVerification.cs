using System.Collections;
using System.Linq;
using UnityEngine;
using VampireHunter.Crypt;

public sealed partial class CryptVerificationDriver
{
    IEnumerator VisualChecks()
    {
        chapter.SetPreset(1);chapter.progress.echoAttuned=false;chapter.ApplyWorld();chapter.Warp(new Vector3(0,0,18));
        var renderers=chapter.perception.bloodSight.GetComponentsInChildren<MeshRenderer>();
        Check(renderers.Count(r=>r.name=="Blood-dark fissure")>=10 && renderers.Any(r=>r.sharedMaterial.shader.name=="VampireHunter/CryptVein"),"blood sight has physical crack ribbons and an explicitly referenced vein shader");
        Check(renderers.All(r=>r.sharedMaterial.shader.isSupported) && renderers.All(r=>r.GetComponent<Collider>()==null),"surface veins use supported shaders without changing navigation collisions");
        var main=renderers.Single(r=>r.name=="Veins toward the forgotten seal");var mesh=main.GetComponent<MeshFilter>().sharedMesh;
        Check(mesh.vertexCount>100 && mesh.vertices.All(v=>!float.IsNaN(v.x) && !float.IsInfinity(v.x)) && mesh.uv.Select(v=>v.x).Max()>10,"stone seam ribbons have finite geometry and distance-based pulse coordinates");
        chapter.SetPreset(0);
        Check(!chapter.perception.bloodSight.activeSelf,"new physical blood cracks remain hidden before infection");

        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,40));
        Check(chapter.TryBurst(new Vector3(3.8f,0,43.2f)),"visual windup starts through the normal paid Blood Burst action");
        yield return new WaitForSeconds(.12f);
        var aim=GameObject.Find("Blood Burst aim marks");
        Check(aim && !aim.GetComponent<LineRenderer>().enabled && aim.GetComponentsInChildren<LineRenderer>().Count(r=>r.enabled)==5,"player aim uses five broken dark-red arcs rather than a closed danger ring");
        yield return new WaitForSeconds(.48f);
        var core=GameObject.Find("Dark blood burst core");
        Check(core && core.GetComponent<MeshRenderer>().sharedMaterial.shader.name=="VampireHunter/CryptBlood","Blood Burst release retains its shaded blood core");
        var streaks=core.transform.parent.Find("Blood burst streaks").GetComponent<ParticleSystem>();
        var mist=core.transform.parent.Find("Blood burst mist plumes").GetComponent<ParticleSystem>();
        Check(streaks.particleCount>0 && mist.particleCount>0 && Mathf.Approximately(streaks.main.duration,core.transform.parent.GetComponent<CryptEffects>().lifetime),"released Burst emits live streaks and mist with its configured duration");
        Check(chapter.progress.bp==0 && chapter.progress.pendingC==5 && chapter.elite.Shielded,"visual changes preserve one release cost and a legitimately missed guardian");
        yield return new WaitForSeconds(.8f);
        Check(!GameObject.Find("Dark blood burst core") && !GameObject.Find("Blood Burst aim marks"),"temporary aim and dark burst resources expire after their configured lifetimes");

        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,43.2f));
        float deadline=Time.time+3;while(!chapter.elite.PreparingHeavyStrike && Time.time<deadline)yield return null;
        Check(chapter.elite.PreparingHeavyStrike && chapter.elite.animator.speed==0,"guardian uses a controlled lift-and-hold pose during its unchanged heavy windup");
        yield return new WaitForSeconds(.2f);
        var hand=chapter.elite.animator.GetBoneTransform(HumanBodyBones.RightHand);Vector3 raised=hand.position;float start=chapter.elite.HeavyWindupProgress;
        yield return new WaitForSeconds(.4f);
        Check(chapter.elite.HeavyWindupProgress>start && Vector3.Distance(raised,hand.position)>.02f,"guardian hand pose visibly progresses from lift into the held strike");
        chapter.elite.ReceiveBurst(30);
        Check(!chapter.elite.PreparingHeavyStrike && chapter.elite.AttackState=="Shield broken" && chapter.elite.animator.speed==1,"breaking the shield replaces the heavy pose with a stagger");
        yield return new WaitForSeconds(.12f);
        Check(!Object.FindObjectsOfType<LineRenderer>().Any(r=>r.name=="Guardian heavy strike warning"),"interrupted heavy strike immediately clears its obsolete danger telegraph");
        Check(chapter.elite.animator.GetCurrentAnimatorStateInfo(0).IsName("Hit"),"shield break actually plays the guardian hit reaction");
        yield return new WaitForSeconds(.65f);
        Check(chapter.elite.animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") && !chapter.elite.PreparingHeavyStrike,"stagger settles into a readable recovery pose before the next action");
        Check(Camera.main.GetComponent<DemoCamera>().target==chapter.transform,"all visual captures and performance routes follow the actual chapter hunter");
    }
}
