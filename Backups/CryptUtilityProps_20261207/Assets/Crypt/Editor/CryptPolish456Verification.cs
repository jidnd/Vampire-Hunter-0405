using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using VampireHunter.Crypt;

public sealed partial class CryptCinematicVerificationDriver
{
    IEnumerator Polish456Checks()
    {
        var performance=chapter.GetComponent<CryptInfectionPerformance>();var guidance=chapter.GetComponent<CryptGuidance>();
        var actor=chapter.GetComponentInChildren<Animator>();var spine=actor.GetBoneTransform(HumanBodyBones.Spine);
        Check(performance && guidance && guidance.route.Length>5,"04 binds chapter-local infection acting and its existing return-route guidance");
        Fresh(0,"polish-human");yield return null;
        Check(!guidance.Visible && !performance.Active,"Human entry has no infection acting or visible blood guidance");
        chapter.Warp(new Vector3(0,0,18.8f));Quaternion rest=spine.localRotation;chapter.Interact("seal");yield return new WaitForSecondsRealtime(4.8f);
        Check(performance.Active && performance.Distress>.9f && Quaternion.Angle(rest,spine.localRotation)>15,"infection pain now bends the actual Humanoid spine instead of relying on one hit animation");
        var hand=actor.GetBoneTransform(HumanBodyBones.RightHand);var elbow=actor.GetBoneTransform(HumanBodyBones.LeftLowerArm);var wrist=actor.GetBoneTransform(HumanBodyBones.LeftHand);
        var axis=wrist.position-elbow.position;Vector3 contact=elbow.position+axis*Mathf.Clamp01(Vector3.Dot(hand.position-elbow.position,axis)/axis.sqrMagnitude);
        Check(Vector3.Distance(hand.position,contact)<.2f,"the right hand reaches across to support the affected left forearm");
        Check(chapter.GetComponentsInChildren<LineRenderer>().Any(x=>x.name=="Curse under the hunter's armor" && x.enabled),"localized red blood markings are visible on the affected arm");
        Shot(Path.Combine(root,"polish-infection-pain.png"));
        presentation.SetPaused(true);yield return null;yield return null;Quaternion held=spine.localRotation;Vector3 heldHand=hand.position;
        yield return new WaitForSecondsRealtime(.25f);
        Check(Quaternion.Angle(held,spine.localRotation)<.01f && Vector3.Distance(heldHand,hand.position)<.001f,"paused additive acting does not accumulate rotations or drift the supporting hand");presentation.SetPaused(false);
        yield return new WaitForSecondsRealtime(3.1f);
        Check(chapter.progress.infected && chapter.progress.bp==20 && chapter.progress.committedC==25 && !chapter.progress.echoAttuned,"new visual acting retains the original single infection result and does not auto-attune");
        Check(guidance.Visible && guidance.route[0].z>guidance.route[guidance.route.Length-1].z && Vector3.Distance(guidance.destination.position,new Vector3(-2.4f,.3f,10))<.05f,"the blood pulse travels along the real return route toward the old seal");
        while(presentation.IsPlaying && sequence.Seconds<9.2f)yield return null;
        Vector3 screen=Camera.main.WorldToViewportPoint(guidance.destination.position);
        Check(screen.z>0 && screen.x>.15f && screen.x<.85f && screen.y>.15f && screen.y<.85f,"infection reveal now gives the old seal an explicitly readable camera shot");
        Shot(Path.Combine(root,"polish-old-seal.png"));
        while(presentation.IsPlaying)yield return null;yield return null;yield return null;yield return null;
        Check(!performance.Active && !chapter.GetComponentsInChildren<LineRenderer>().Any(x=>x.name=="Curse under the hunter's armor" && x.enabled),"natural completion restores acting and removes temporary arm markings");
        Check(chapter.echoGate.activeSelf && !chapter.progress.echoAttuned,"guidance alone cannot open the northern passage");
        chapter.Warp(guidance.destination.position+Vector3.back);chapter.Interact("echo");yield return null;
        Check(chapter.progress.echoAttuned && !guidance.Visible && chapter.progress.bp==20 && chapter.progress.committedC==25,"manual old-seal attunement stops guidance without an additional blood or corruption cost");

        Fresh(1,"polish-survivor");sequence.PlayGuardian();yield return new WaitForSecondsRealtime(5.2f);
        var survivor=Object.FindObjectOfType<CryptSurvivorPose>();var head=survivor.animator.GetBoneTransform(HumanBodyBones.Head);screen=Camera.main.WorldToViewportPoint(head.position);
        Check(screen.z>0 && screen.x>.2f && screen.x<.85f && screen.y>.2f && screen.y<.9f,"the survivor's head now sits within the central readable portion of its dedicated shot");
        var cutaway=Camera.main.GetComponent<CryptCameraCutaway>();
        Check(cutaway.showSurvivorDetails && cutaway.survivorOccluders.Any(r=>r && r.forceRenderingOff),"the survivor shot cuts foreground pier or prison-bar occlusion around its subject");
        Shot(Path.Combine(root,"polish-survivor.png"));presentation.SetPaused(true);yield return null;yield return null;
        var survivorSpine=survivor.animator.GetBoneTransform(HumanBodyBones.Spine);Quaternion survivorPose=survivorSpine.localRotation;
        yield return new WaitForSecondsRealtime(.3f);
        Check(Quaternion.Angle(survivorPose,survivorSpine.localRotation)<.01f,"the survivor's weak posture stays stable while the world clock is frozen");
        presentation.Cancel();yield return null;yield return null;yield return null;
        Check(!cutaway.showSurvivorDetails && cutaway.survivorOccluders.All(r=>!r || !r.forceRenderingOff),"cancel restores every extra foreground detail renderer");
        Check(!chapter.progress.InCombat && chapter.progress.bp==20 && chapter.progress.committedC==25,"the closer survivor shot grants no rewards and cannot start battle");
        var carvings=Object.FindObjectsOfType<MeshFilter>().Where(x=>x.name=="Carved sarcophagus body" || x.name=="Carved ritual altar table").ToArray();
        Check(carvings.Length==5 && carvings.All(x=>x.sharedMesh && EditorUtility.IsPersistent(x.sharedMesh) && x.GetComponent<Renderer>().sharedMaterial.shader.isSupported),"four shaped stone coffins and the carved altar use persistent supported geometry");
        Check(GameObject.Find("Villager satchel") && GameObject.Find("Villager keepsake cross") && chapter.fragmentObject.transform.Find("Sealed antidote vial"),"the camera props now include recognizable satchels, a keepsake and the sealed fragment vial");
        Fresh(0,"polish-cancel");chapter.Warp(new Vector3(0,0,18.8f));chapter.Interact("seal");yield return new WaitForSecondsRealtime(4.5f);
        presentation.SetPaused(true);yield return null;presentation.Cancel();yield return null;yield return null;yield return null;
        Check(!performance.Active && !chapter.progress.infected && Time.timeScale==1,"canceling the new pain pose before commitment restores Human gameplay without infection");
        chapter.SetPreset(0);
    }
}
