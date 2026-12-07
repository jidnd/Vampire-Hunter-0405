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
public static class CryptUtilityPropVerification
{
    static CryptUtilityPropVerification(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        Directory.CreateDirectory(CryptUtilityPropPass.Evidence+"/after");EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var chapter=UnityEngine.Object.FindObjectOfType<CryptChapter>();chapter.autoLoad=false;chapter.saveDirectoryOverride=Path.GetFullPath(CryptUtilityPropPass.Evidence+"/isolated-saves");chapter.GetComponent<CryptCombatDriver>().Automated=true;Camera.main.GetComponent<CryptCinematics>().enabled=false;
        SessionState.SetBool("CryptUP.Verify",true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("CryptUP.Verify",false)){SessionState.SetBool("CryptUP.Verify",false);new GameObject("Utility model verification").AddComponent<CryptUtilityPropReviewDriver>();}}
}
public sealed class CryptUtilityPropReviewDriver:MonoBehaviour
{
    readonly List<string> results=new List<string>(),errors=new List<string>();CryptChapter chapter;CryptCombatDriver driver;CryptInputFrame input;
    void OnEnable(){Application.logMessageReceived+=Logged;}
    void OnDisable(){Application.logMessageReceived-=Logged;}
    void Logged(string text,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(text+"\n"+stack);}
    void Check(bool pass,string text){results.Add((pass?"PASS ":"FAIL ")+text);Debug.Log(results.Last());if(!pass)throw new Exception(text);}
    IEnumerator Start()
    {
        yield return null;yield return null;chapter=FindObjectOfType<CryptChapter>();driver=chapter.GetComponent<CryptCombatDriver>();chapter.InputOverride=()=>input;
        var stack=new Stack<IEnumerator>();stack.Push(Cases());int code=0;
        while(stack.Count>0){object next;try{var run=stack.Peek();if(!run.MoveNext()){stack.Pop();continue;}next=run.Current;if(next is IEnumerator nested){stack.Push(nested);continue;}}catch(Exception e){results.Add("FAIL "+e);code=1;break;}yield return next;}
        if(errors.Count>0)code=1;File.WriteAllText(CryptUtilityPropPass.Evidence+"/after/review.txt","Unity "+Application.unityVersion+" / "+Application.platform+" / "+SystemInfo.graphicsDeviceName+"\nActual chapter, E input path, NavMesh and URP rendering; isolated saves.\n"+string.Join("\n",results)+"\nRuntimeErrors="+errors.Count+"\n"+string.Join("\n",errors)+"\nExit="+code);EditorApplication.Exit(code);
    }
    IEnumerator PressE(string action,Vector3 position)
    {
        chapter.Warp(position);yield return null;yield return null;Check(driver.NearestInteraction() && driver.NearestInteraction().action==action,"original target remains nearest for E: "+action+" at "+position);input=new CryptInputFrame{Interact=true};yield return null;input=default;yield return null;
    }
    IEnumerator Cases()
    {
        var set=FindObjectOfType<CryptUtilityPropSet>();chapter.SetPreset(0);chapter.elite.enabled=false;
        Check(FindObjectsOfType<CryptUtilityPropSet>().Length==1,"reapplying the pass leaves one visual inventory");
        Check(set.puddles.Length==4 && set.checkpoints.Length==2 && set.runeStone && set.preparationLectern && set.exitDoor,"all five approved replacement categories are installed");
        Check(set.originals.Length==9 && set.originals.All(s=>s.renderer && !s.renderer.enabled),"all nine rectangular placeholder renderers are hidden");
        Check(set.originalTargets.Length==5 && set.originalTargets.Count(t=>t.action=="checkpoint")==2,"both checkpoints and preparation/start/exit keep original authority");
        Check(set.GetComponentsInChildren<Collider>(true).Length==0 && set.GetComponentsInChildren<DemoInteractable>(true).Length==0 && set.GetComponentsInChildren<CryptInteractable>(true).Length==0,"new art introduces no duplicate interaction or collision");
        Check(File.ReadAllText(CryptUtilityPropPass.Evidence+"/core-before.txt")==File.ReadAllText(CryptUtilityPropPass.Evidence+"/core-after.txt"),"original transforms, triggers, ranges, chapter scripts and NavMesh obstacles serialize identically");
        Check(set.originalLights.Length==2 && set.originalLights.All(l=>!l.light.enabled),"both old checkpoint lights are replaced once without doubled light");
        Check(set.GetComponentsInChildren<MeshRenderer>().All(r=>r.sharedMaterial && r.sharedMaterial.shader.isSupported && !r.sharedMaterial.shader.name.Contains("Error")),"every replacement uses a supported URP shader");
        Check(set.runeMaterial.GetFloat("_MossDarkening")>.9f && set.runeMaterial.GetColor("_RuneColor").r>set.runeMaterial.GetColor("_RuneColor").b*10,"C1 uses strongly darkened moss and restrained crimson runes");
        Check(set.runeMaterial.GetTexture("_BaseMap") && set.runeMaterial.GetTexture("_BumpMap") && set.runeMaterial.GetTexture("_MetallicGlossMap"),"C1 preserves authored albedo, normal and roughness detail");
        Check(set.waterMaterial.GetColor("_WaterTint").a<.4f && set.waterMaterial.renderQueue>=2900,"A1 is transparent water rather than an opaque plate");
        Check(set.puddles.All(p=>{var m=p.GetComponent<MeshFilter>().sharedMesh;return m.colors.Any(c=>c.a==0) && m.colors.Any(c=>c.a==1) && m.triangles.Length/3==108;}),"A1 retains supplied pool outlines with feathered shoreline and no underside");
        Check(set.preparationLectern.GetComponentInChildren<MeshRenderer>().sharedMaterial==FindObjectOfType<CryptBrazierLecternSet>().lectern.GetComponentInChildren<MeshRenderer>().sharedMaterial,"D1 shares the already-adapted reading lectern material");
        var portal=set.exitDoor.GetComponentsInChildren<MeshFilter>().Single(f=>f.name=="Rough limestone exit arch").sharedMesh;Check(portal.vertices.Select((v,i)=>new{v,n=portal.normals[i]}).Where(p=>p.v.z<-.18f && Mathf.Abs(p.n.z)>.9f).All(p=>p.n.z<0),"exit arch front faces have outward normals and render with stone lighting");
        Check(FindObjectOfType<CryptWallTorchSet>().wallPanels.Length==80 && FindObjectOfType<CryptWallTorchSet>().torches.Length==6 && FindObjectOfType<CryptBrazierLecternSet>().braziers.Length==9,"existing masonry, wall torches and natural-fire braziers are retained");
        yield return new WaitForSeconds(.5f);Check(set.checkpoints.All(p=>p.GetComponentsInChildren<ParticleSystem>().Any(f=>f.isPlaying && f.particleCount>0 && f.textureSheetAnimation.numTilesX==8 && f.textureSheetAnimation.numTilesY==4)),"both checkpoint lanterns emit the shared natural flame atlas");
        yield return PressE("checkpoint",new Vector3(2,0,4.3f));Check(chapter.progress.beforeCheckpointUsed,"first checkpoint records through actual E input");
        chapter.SetPreset(1);chapter.elite.enabled=false;yield return new WaitForSeconds(.35f);
        yield return PressE("checkpoint",new Vector3(1.8f,0,27.25f));Check(chapter.progress.afterCheckpointUsed,"return checkpoint records through actual E input");
        yield return PressE("preparation",new Vector3(-2,0,34.1f));Check(chapter.PreparationOpen,"open-book preparation desk opens the original preparation menu");chapter.TogglePreparation();yield return null;
        yield return PressE("exit",new Vector3(0,0,58.2f));Check(!chapter.CompletionOpen && chapter.Notice.Contains("Defeat"),"oak exit still refuses passage before the guardian is defeated");
        yield return PressE("start",new Vector3(2,0,35.2f));Check(chapter.progress.InCombat && chapter.arenaGate.activeSelf,"crimson stone begins the original battle and closes its gate");chapter.elite.enabled=false;
        chapter.Cleared();yield return PressE("exit",new Vector3(0,0,58.2f));Check(!chapter.CompletionOpen && chapter.Notice.Contains("fragment"),"exit still requires the original antidote fragment after clear");
        chapter.Interact("fragment");chapter.CloseModal();yield return PressE("exit",new Vector3(0,0,58.2f));Check(!chapter.CompletionOpen && chapter.Notice.Contains("survivor"),"exit still requires survivor testimony");
        chapter.Interact("survivor");chapter.CloseModal();yield return PressE("exit",new Vector3(0,0,58.2f));Check(chapter.CompletionOpen && chapter.ModalOpen,"oak exit opens the original completion panel only after all requirements");chapter.CloseModal();
        chapter.SetPreset(1);chapter.elite.enabled=false;yield return new WaitForSeconds(.35f);
        foreach(var route in new[]{new[]{new Vector3(0,0,3),new Vector3(0,0,20)},new[]{new Vector3(0,0,23.5f),new Vector3(0,0,31)},new[]{new Vector3(0,0,35.5f),new Vector3(0,0,50.4f)},new[]{new Vector3(0,0,56),new Vector3(0,0,59)}})
        {var path=new NavMeshPath();Check(NavMesh.CalculatePath(route[0],route[1],NavMesh.AllAreas,path) && path.status==NavMeshPathStatus.PathComplete,"original chapter navigation remains complete "+route[0]+" to "+route[1]);}
        chapter.SetPreset(0);chapter.elite.enabled=false;yield return CryptUtilityPropBuildReview.View(chapter,new Vector3(-.2f,0,5.6f),270,38,3.8f);
        var visible=CryptUtilityPropBuildReview.Render(driver.Arena.view);foreach(var p in set.puddles)p.GetComponent<Renderer>().enabled=false;var absent=CryptUtilityPropBuildReview.Render(driver.Arena.view);foreach(var p in set.puddles)p.GetComponent<Renderer>().enabled=true;
        var a=visible.GetPixels32();var b=absent.GetPixels32();int changed=0;for(int i=0;i<a.Length;i++)if(Mathf.Abs(a[i].r-b[i].r)+Mathf.Abs(a[i].g-b[i].g)+Mathf.Abs(a[i].b-b[i].b)>6)changed++;
        File.WriteAllText(CryptUtilityPropPass.Evidence+"/after/water-render.txt","Changed pixels with supplied water enabled vs disabled="+changed+" / "+a.Length);Destroy(visible);Destroy(absent);Check(changed>300,"transparent water makes a measurable contribution in the real chapter render");
        yield return CryptUtilityPropBuildReview.Capture(chapter,CryptUtilityPropPass.Evidence+"/after/images");Check(errors.Count==0,"all 04/05 review views render without runtime errors");
    }
}
