using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptVisualReview
{
    public const string Evidence="Evidence/crypt-artpass-20261109";
    static CryptVisualReview(){EditorApplication.playModeStateChanged+=Changed;}
    public static void CaptureBefore()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        UnityEngine.Object.FindObjectOfType<CryptChapter>().autoLoad=false;
        SessionState.SetBool("CryptVisual.Before",true);EditorApplication.isPlaying=true;
    }
    public static void CaptureArtPass()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        UnityEngine.Object.FindObjectOfType<CryptChapter>().autoLoad=false;
        SessionState.SetBool("CryptArtPass",true);EditorApplication.isPlaying=true;
    }
    public static void ProbePoses()
    {
        EditorSceneManager.OpenScene(CryptBuilder.ScenePath);UnityEngine.Object.FindObjectOfType<CryptChapter>().autoLoad=false;
        SessionState.SetBool("CryptVisual.Probe",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("CryptArtPass",false))
        {SessionState.SetBool("CryptArtPass",false);new GameObject("Art pass capture").AddComponent<CryptArtPassDriver>();return;}
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("CryptVisual.Probe",false))
        {SessionState.SetBool("CryptVisual.Probe",false);new GameObject("Guardian pose probe").AddComponent<CryptPoseProbe>();return;}
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("CryptVisual.Before",false))return;
        SessionState.SetBool("CryptVisual.Before",false);new GameObject("Visual before review").AddComponent<CryptVisualBeforeDriver>();
    }
    public static IEnumerator Capture(string version)
    {
        Directory.CreateDirectory(Evidence);var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();
        chapter.saveDirectoryOverride=Path.GetFullPath(Evidence+"/visual-saves");
        var camera=Camera.main;chapter.GetComponent<SharedPlayerChapterBinding>().Bind(camera);
        var follow=camera.GetComponent<DemoCamera>();var oldOffset=follow.offset;
        try
        {
            follow.offset=new Vector3(0,10,-11);
            chapter.SetPreset(1);chapter.progress.echoAttuned=false;chapter.ApplyWorld();chapter.Warp(new Vector3(0,0,18));yield return new WaitForSeconds(.15f);
            Shot(version+"-01-veins-gameplay.png");
            follow.offset=new Vector3(2.5f,6,-6.5f);yield return null;Shot(version+"-02-veins-detail.png");
            follow.offset=new Vector3(0,10,-11);chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));chapter.elite.transform.rotation=Quaternion.Euler(0,180,0);
            yield return new WaitForSeconds(.2f);Shot(version+"-03-guardian-gameplay.png");
            follow.offset=new Vector3(2.5f,6,-6.5f);yield return null;Shot(version+"-04-guardian-detail.png");
            follow.offset=new Vector3(0,10,-11);chapter.Warp(new Vector3(0,0,40));
            CryptEffects.Telegraph(new Vector3(-3.8f,0,43.2f),2.4f,1.7f);
            if(!chapter.TryBurst(new Vector3(3.8f,0,43.2f)))throw new Exception("Visual review Burst rejected");
            yield return new WaitForSeconds(.12f);Shot(version+"-05-aim-vs-danger.png");
            yield return new WaitForSeconds(.46f);Shot(version+"-06-burst-release.png");
            yield return new WaitForSeconds(.2f);Shot(version+"-07-burst-dissolve.png");
            yield return new WaitForSeconds(1);
            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,43.2f));
            float deadline=Time.time+3;while(!chapter.elite.PreparingHeavyStrike && Time.time<deadline)yield return null;
            if(!chapter.elite.PreparingHeavyStrike)throw new Exception("Visual review guardian windup missing");
            yield return new WaitForSeconds(.1f);Shot(version+"-08-heavy-lift.png");
            yield return new WaitForSeconds(.5f);Shot(version+"-09-heavy-hold.png");
            yield return new WaitForSeconds(.4f);Shot(version+"-10-heavy-recovery.png");
            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=true;chapter.Warp(new Vector3(0,0,43.2f));
            deadline=Time.time+3;while(!chapter.elite.PreparingHeavyStrike && Time.time<deadline)yield return null;
            chapter.elite.ReceiveBurst(30);yield return new WaitForSeconds(.12f);Shot(version+"-11-shield-stagger.png");
        }
        finally{follow.offset=oldOffset;chapter.GetComponent<SharedPlayerChapterBinding>().Bind(camera);}
    }
    public static void Shot(string name)
    {
        var camera=Camera.main;var follow=camera.GetComponent<DemoCamera>();
        if(!follow.target)throw new Exception("Visual capture has no live follow target");
        camera.transform.position=follow.target.position+follow.offset;camera.transform.LookAt(follow.target.position);
        camera.GetComponent<CryptCameraCutaway>().SendMessage("LateUpdate");
        var rt=new RenderTexture(1600,1000,24);var old=camera.targetTexture;var active=RenderTexture.active;
        try
        {
            camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
            var picture=new Texture2D(1600,1000,TextureFormat.RGB24,false);picture.ReadPixels(new Rect(0,0,1600,1000),0,0);picture.Apply();
            File.WriteAllBytes(Path.Combine(Evidence,name),picture.EncodeToPNG());UnityEngine.Object.Destroy(picture);
        }
        finally{camera.targetTexture=old;RenderTexture.active=active;rt.Release();UnityEngine.Object.Destroy(rt);}
    }
}
public sealed class CryptPoseProbe:MonoBehaviour
{
    IEnumerator Start()
    {
        yield return null;var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.saveDirectoryOverride=Path.GetFullPath(CryptVisualReview.Evidence+"/pose-saves");
        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));
        var animator=chapter.elite.animator;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        var lines=new System.Collections.Generic.List<string>();
        foreach(float pose in new[]{.03f,.1f,.2f,.3f,.4f,.5f,.62f,.8f})
        {
            animator.speed=0;animator.Play("Attack",0,pose);animator.Update(0);yield return null;
            var hand=animator.GetBoneTransform(HumanBodyBones.RightHand);lines.Add(pose+" hand="+hand.position.ToString("F4")+" local="+chapter.elite.transform.InverseTransformPoint(hand.position).ToString("F4")+" state="+animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
            CryptVisualReview.Shot("probe-pose-"+pose.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+".png");
        }
        File.WriteAllLines(Path.Combine(CryptVisualReview.Evidence,"pose-probe.txt"),lines);EditorApplication.Exit(0);
    }
}
public sealed class CryptVisualBeforeDriver:MonoBehaviour
{
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);yield return null;
        var capture=CryptVisualReview.Capture("before");while(capture.MoveNext())yield return capture.Current;
        var performance=CryptPerformanceVerification.Sample("before");while(performance.MoveNext())yield return performance.Current;
        EditorApplication.Exit(0);
    }
}
public sealed class CryptArtPassDriver:MonoBehaviour
{
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);yield return null;
        var capture=CryptVisualReview.Capture("after");while(capture.MoveNext())yield return capture.Current;
        EditorApplication.Exit(0);
    }
}
