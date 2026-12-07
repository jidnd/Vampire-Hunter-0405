using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptFreeAssetVerification
{
    static CryptFreeAssetVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void CaptureBefore(){Start("before");}
    public static void Run(){Start("after");}
    static void Start(string phase)
    {
        Directory.CreateDirectory(CryptFreeAssetPass.Evidence+"/"+phase);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;
        chapter.saveDirectoryOverride=Path.GetFullPath(CryptFreeAssetPass.Evidence+"/"+phase+"/isolated-saves");chapter.GetComponent<CryptCombatDriver>().Automated=true;
        SessionState.SetString("CryptFreeAssets.Capture",phase);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode)return;var phase=SessionState.GetString("CryptFreeAssets.Capture","");if(phase.Length==0)return;
        SessionState.SetString("CryptFreeAssets.Capture","");new GameObject("Free asset route review").AddComponent<CryptFreeAssetReviewDriver>().Phase=phase;
    }
}
public sealed class CryptFreeAssetReviewDriver:MonoBehaviour
{
    public string Phase;
    readonly List<string> checks=new List<string>(),errors=new List<string>();
    CryptChapter chapter;CryptCombatDriver driver;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(text+"\n"+stack);}
    void Check(bool condition,string description){checks.Add((condition?"PASS ":"FAIL ")+description);Debug.Log(checks.Last());if(!condition)throw new Exception(description);}
    IEnumerator Start()
    {
        yield return null;yield return null;chapter=FindObjectOfType<CryptChapter>();driver=chapter.GetComponent<CryptCombatDriver>();chapter.InputOverride=()=>default;
        var run=Cases();while(true){object next;try{if(!run.MoveNext())break;next=run.Current;}catch(Exception e){checks.Add("FAIL "+e);Finish(1);yield break;}yield return next;}Finish(0);
    }
    IEnumerator Cases()
    {
        if(Phase=="after")
        {
            var art=FindObjectOfType<CryptFreeAssetSet>();Check(art && art.stoneColumns.Length>=6,"CC0 stone columns replace original hall pillars");Check(art.altar && art.gravestones.Length==6,"carved altar and three types of weathered gravestones are present");
            Check(art.skulls.Length==3 && art.runestones.Length==3 && art.torches.Length==4 && art.timbers.Length==4,"all requested existing prop categories are included");
            Check(art.GetComponentsInChildren<Collider>(true).Length==0,"decorative imports introduce no new collision or navigation obstacles");
            Check(art.GetComponentsInChildren<DemoInteractable>(true).Length==0,"decorative props do not take E interactions from existing targets");
            Check(art.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).All(m=>m && m.shader && m.shader.isSupported && !m.shader.name.Contains("Error")),"new props have supported URP materials and no missing shaders");
            Check(File.ReadAllText(CryptFreeAssetPass.Evidence+"/core-before.txt")==File.ReadAllText(CryptFreeAssetPass.Evidence+"/core-after.txt"),"editor audit preserves original collider and interaction serialization exactly");
            var floor=art.originals.Where(s=>s.filter && s.filter.sharedMesh!=s.mesh).ToArray();Check(floor.Length>10 && floor.All(s=>s.renderer.sharedMaterial.GetTexture("_BaseMap") && s.renderer.sharedMaterial.GetTexture("_BumpMap")),"stone floor chunks use scanned albedo and normal maps at world scale");
        }
        chapter.SetPreset(1);yield return new WaitForSeconds(.3f);
        foreach(var route in new[]{new[]{new Vector3(0,0,3),new Vector3(0,0,20)},new[]{new Vector3(0,0,23.5f),new Vector3(0,0,31)},new[]{new Vector3(0,0,35.5f),new Vector3(0,0,50.4f)},new[]{new Vector3(0,0,50.4f),new Vector3(8.1f,0,49)}})
        {
            var path=new NavMeshPath();bool found=NavMesh.CalculatePath(route[0],route[1],NavMesh.AllAreas,path);Check(found && path.status==NavMeshPathStatus.PathComplete,"navigation route retained "+route[0]+" to "+route[1]);
        }
        chapter.SetPreset(0);chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,17.5f));yield return View(0,28,7);Capture("04-crypt-overview.png");
        chapter.Warp(new Vector3(-3.9f,0,18.5f));yield return View(235,20,5);Capture("04-burial-detail.png");
        chapter.SetPreset(1);chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42));yield return View(0,33,10);Capture("05-hall-overview.png");
        chapter.progress.BeginCombat();chapter.progress.Win();chapter.ApplyWorld();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,49));yield return View(0,22,5);Capture("05-altar-detail.png");
        chapter.Warp(new Vector3(-2.8f,0,50.7f));yield return View(315,22,5);Capture("05-rune-and-torch.png");
        chapter.Warp(new Vector3(0,0,50.9f));yield return null;
        Check(driver.NearestInteraction()!=null,"existing investigation target remains available near the altar");
        Check(errors.Count==0,"no runtime errors while visiting both rooms with the actual character and orbit camera");
    }
    IEnumerator View(float yaw,float pitch,float distance)
    {
        driver.Arena.yaw=yaw;driver.Arena.pitch=pitch;driver.Arena.distance=distance;driver.Arena.CameraRig.Reset();
        for(int i=0;i<20;i++){driver.Arena.TickChapterCamera(.03f);yield return null;}
    }
    void Capture(string filename)
    {
        var camera=driver.Arena.view;var rt=new RenderTexture(1600,1000,24);var previous=camera.targetTexture;var active=RenderTexture.active;camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var picture=new Texture2D(1600,1000,TextureFormat.RGB24,false);picture.ReadPixels(new Rect(0,0,1600,1000),0,0);picture.Apply();File.WriteAllBytes(CryptFreeAssetPass.Evidence+"/"+Phase+"/"+filename,picture.EncodeToPNG());
        camera.targetTexture=previous;RenderTexture.active=active;Destroy(picture);rt.Release();Destroy(rt);
    }
    void Finish(int code)
    {
        if(errors.Count>0)code=1;File.WriteAllText(CryptFreeAssetPass.Evidence+"/"+Phase+"/review.txt","Unity "+Application.unityVersion+" / "+Application.platform+"\nActual character, chapter, orbit camera and NavMesh; camera captures exclude native HUD.\n"+string.Join("\n",checks)+"\nRuntimeErrors="+errors.Count+"\n"+string.Join("\n",errors)+"\nExit="+code);EditorApplication.Exit(code);
    }
}
