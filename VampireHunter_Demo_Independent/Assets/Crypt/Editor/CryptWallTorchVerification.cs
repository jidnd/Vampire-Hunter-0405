using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptWallTorchVerification
{
    static CryptWallTorchVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(CryptWallTorchPass.Evidence+"/after");EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;chapter.saveDirectoryOverride=Path.GetFullPath(CryptWallTorchPass.Evidence+"/isolated-saves");chapter.GetComponent<CryptCombatDriver>().Automated=true;
        SessionState.SetBool("CryptWT.Verify",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("CryptWT.Verify",false)){SessionState.SetBool("CryptWT.Verify",false);new GameObject("A1 B2 art verification").AddComponent<CryptWallTorchReviewDriver>();}
    }
}
public sealed class CryptWallTorchReviewDriver:MonoBehaviour
{
    readonly List<string> results=new List<string>(),errors=new List<string>();CryptChapter chapter;CryptCombatDriver driver;CryptInputFrame input;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void Check(bool pass,string text){results.Add((pass?"PASS ":"FAIL ")+text);Debug.Log(results.Last());if(!pass)throw new Exception(text);}
    IEnumerator Start()
    {
        yield return null;yield return null;chapter=FindObjectOfType<CryptChapter>();driver=chapter.GetComponent<CryptCombatDriver>();chapter.InputOverride=()=>input;
        var cases=Cases();while(true){object next;try{if(!cases.MoveNext())break;next=cases.Current;}catch(Exception error){results.Add("FAIL "+error);Finish(1);yield break;}yield return next;}Finish(0);
    }
    IEnumerator Cases()
    {
        var art=FindObjectOfType<CryptWallTorchSet>();chapter.SetPreset(0);chapter.elite.enabled=false;
        Check(FindObjectsOfType<CryptWallTorchSet>().Length==1,"idempotent art pass creates one inventory");
        Check(art.wallSegments.Length==19 && art.wallPanels.Length==80,"all 19 original wall segments use 80 A1 masonry panels");
        Check(art.originals.Length>19 && art.removedLegacyWallTriangles>1000 && art.originals.Where(s=>s.renderer.name=="Crypt wall").All(s=>!s.renderer.enabled),"original mortar is hidden and merged wall bricks are removed while non-wall geometry is retained");
        Check(art.torches.Length==6 && art.torches.Count(t=>t.transform.position.z<33)==2,"B2 replaces two 04 wall torches and adds four 05 perimeter mounts");
        Check(art.disabledTorches.Length==2 && art.disabledTorches.All(t=>!t.activeInHierarchy),"old thin wall torches and their original lights and particles are stopped");
        Check(art.croppedTorch.triangles.Length/3<19336 && art.croppedTorch.triangles.Length/3>8000 && art.croppedTorch.bounds.max.z<=CryptWallTorchPass.TorchBackCut+.001f,"B2 supplied wall block is trimmed while retaining the torch and bracket geometry");
        Check(art.GetComponentsInChildren<Collider>(true).Length==0 && art.GetComponentsInChildren<DemoInteractable>(true).Length==0,"new art adds no collision or investigation authority");
        Check(File.ReadAllText(CryptWallTorchPass.Evidence+"/core-before.txt")==File.ReadAllText(CryptWallTorchPass.Evidence+"/core-after.txt"),"original collision and investigation serialization remains identical");
        Check(art.GetComponentsInChildren<MeshRenderer>().All(r=>r.sharedMaterial && r.sharedMaterial.shader.isSupported && r.sharedMaterial.shader.name=="Universal Render Pipeline/Lit"),"wall and torch geometry uses supported URP Lit materials");
        Check(art.wallPanels.All(p=>{var m=p.GetComponent<Renderer>().sharedMaterial;return m.GetTexture("_BaseMap") && m.GetTexture("_BumpMap") && m.GetTexture("_MetallicGlossMap") && m.GetTexture("_OcclusionMap");}),"A1 retains color, normal, metal-smoothness and occlusion textures");
        Check(art.torches.All(t=>{var m=t.GetComponentInChildren<MeshRenderer>().sharedMaterial;return m.GetTexture("_BaseMap") && m.GetTexture("_BumpMap") && m.GetTexture("_MetallicGlossMap");}),"B2 retains cropped original UVs and textured URP surfaces");
        bool within=true;
        for(int i=0;i<art.wallSegments.Length;i++){var allowed=art.originalWallBounds[i];allowed.Expand(new Vector3(.082f,.02f,.082f));foreach(var r in art.wallSegments[i].GetComponentsInChildren<MeshRenderer>())if(!allowed.Contains(r.bounds.min) || !allowed.Contains(r.bounds.max))within=false;}
        Check(within,"masonry is clipped to the original wall lengths and heights");
        foreach(float z in new[]{12f,27f,33f,55f})Check(!art.wallPanels.Any(p=>p.GetComponent<Renderer>().bounds.Contains(new Vector3(0,1.4f,z))),"central doorway remains visually open at Z="+z);
        var cut=FindObjectOfType<CryptCameraCutaway>();Check(art.GetComponentsInChildren<MeshRenderer>().All(r=>cut.vaultRibs.Contains(r)),"new masonry and torch surfaces participate in the existing camera cutaway");
        var particles=art.GetComponentsInChildren<ParticleSystem>();var flames=particles.Where(p=>p.name=="Wall torch natural flame").ToArray();
        Check(particles.Length==12 && flames.Length==6,"each B2 torch has one natural flame and one fine-ember system");
        var originalFire=FindObjectOfType<CryptBrazierLecternSet>().braziers[0].GetComponentsInChildren<ParticleSystem>().Single(p=>p.name=="Brazier tapered flame").GetComponent<Renderer>().sharedMaterial;
        Check(flames.All(p=>p.GetComponent<Renderer>().sharedMaterial==originalFire && p.textureSheetAnimation.enabled && p.textureSheetAnimation.numTilesX==8 && p.textureSheetAnimation.numTilesY==4),"wall torches share the refined 32-frame brazier flame material and interpolation");
        yield return new WaitForSeconds(.5f);Check(particles.All(p=>p.isPlaying && p.particleCount>0 && p.main.maxParticles<=12),"new wall flames and fine embers emit bounded live particles");
        Check(art.torches.All(t=>t.GetComponentInChildren<Light>().GetComponent<CryptTorchFlicker>().baseIntensity<=1.05f && t.GetComponentInChildren<Light>().range<=3.6f),"new wall fire lights use local restrained warm flicker");
        var oldArt=FindObjectOfType<CryptFreeAssetSet>();Check(oldArt.stoneColumns.Length==20 && oldArt.gravestones.Length==6 && oldArt.altar && FindObjectOfType<CryptBrazierLecternSet>().braziers.Length==9,"stone columns, graves, altar and nine refined braziers remain present");
        chapter.Warp(new Vector3(-3.1f,0,17));yield return null;Check(driver.NearestInteraction() && driver.NearestInteraction().action=="record","the original Voss notes target remains selectable");input=new CryptInputFrame{Interact=true};yield return null;input=default;yield return null;Check(chapter.ModalOpen,"actual E input still opens the Voss field notes");chapter.CloseModal();
        chapter.Warp(new Vector3(-4.1f,0,17.9f));yield return View(300,20,3.8f);Capture("04-reading-area.png");
        chapter.Warp(new Vector3(-6.1f,0,18.2f));yield return View(270,23,3.2f);Check(!Physics.CheckSphere(driver.Arena.view.transform.position,.08f,1<<8,QueryTriggerInteraction.Ignore),"04 close wall camera remains outside solid geometry");Capture("04-wall-torch-close.png");
        chapter.SetPreset(1);chapter.elite.enabled=false;yield return new WaitForSeconds(.35f);
        foreach(var route in new[]{new[]{new Vector3(0,0,3),new Vector3(0,0,20)},new[]{new Vector3(0,0,23.5f),new Vector3(0,0,31)},new[]{new Vector3(0,0,35.5f),new Vector3(0,0,50.4f)},new[]{new Vector3(0,0,50.4f),new Vector3(8.1f,0,49)}}){var path=new NavMeshPath();Check(NavMesh.CalculatePath(route[0],route[1],NavMesh.AllAreas,path) && path.status==NavMeshPathStatus.PathComplete,"original chapter route remains complete "+route[0]+" to "+route[1]);}
        chapter.Warp(new Vector3(-9.2f,0,48.2f));yield return View(270,20,3.6f);Check(!Physics.CheckSphere(driver.Arena.view.transform.position,.08f,1<<8,QueryTriggerInteraction.Ignore),"05 wall camera remains outside solid geometry");Capture("05-wall-torch.png");
        chapter.Warp(new Vector3(0,0,43));yield return View(0,30,9);Capture("05-hall.png");Check(errors.Count==0,"both rooms render and investigate without runtime errors");
    }
    IEnumerator View(float yaw,float pitch,float distance){driver.Arena.yaw=yaw;driver.Arena.pitch=pitch;driver.Arena.distance=distance;driver.Arena.CameraRig.Reset();for(int i=0;i<24;i++){driver.Arena.TickChapterCamera(.03f);yield return null;}}
    void Capture(string name)
    {
        var camera=driver.Arena.view;var target=new RenderTexture(1600,1000,24);var previous=camera.targetTexture;var active=RenderTexture.active;camera.targetTexture=target;camera.Render();RenderTexture.active=target;var image=new Texture2D(1600,1000,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,1000),0,0);image.Apply();File.WriteAllBytes(CryptWallTorchPass.Evidence+"/after/"+name,image.EncodeToPNG());camera.targetTexture=previous;RenderTexture.active=active;Destroy(image);target.Release();Destroy(target);
    }
    void Finish(int code){if(errors.Count>0)code=1;File.WriteAllText(CryptWallTorchPass.Evidence+"/after/review.txt","Unity "+Application.unityVersion+" / "+Application.platform+" / "+SystemInfo.graphicsDeviceName+"\nActual chapter, camera, character, input and NavMesh; captures exclude HUD.\n"+string.Join("\n",results)+"\nRuntimeErrors="+errors.Count+"\n"+string.Join("\n",errors)+"\nExit="+code);EditorApplication.Exit(code);}
}
