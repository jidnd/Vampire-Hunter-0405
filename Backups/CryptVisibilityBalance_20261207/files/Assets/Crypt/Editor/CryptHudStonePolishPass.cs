using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;
using Object=UnityEngine.Object;

public static class CryptHudStonePolishPass
{
    public const string Folder="Assets/Crypt/Generated/HudStonePolish_20261207/";
    public const string Evidence="Evidence/hud-stone-polish-20261207";
    static int meshIndex;
    public static string PhysicalSignature()=>string.Join("\n",Object.FindObjectsOfType<Collider>(true).Select(c=>c.name+"|"+c.transform.position.ToString("F5")+"|"+c.transform.rotation.ToString("F5")+"|"+c.transform.lossyScale.ToString("F5")+"|"+EditorJsonUtility.ToJson(c))
        .Concat(Object.FindObjectsOfType<NavMeshObstacle>(true).Select(c=>c.name+"|"+EditorJsonUtility.ToJson(c)))
        .Concat(Object.FindObjectsOfType<DemoInteractable>(true).Select(c=>c.clueId+"|"+c.range+"|"+c.enabled+"|"+c.transform.position.ToString("F5")))
        .Concat(Object.FindObjectsOfType<CryptInteractable>(true).Select(c=>c.action+"|"+EditorJsonUtility.ToJson(c))).OrderBy(x=>x,StringComparer.Ordinal));
    static T Save<T>(T value,string path)where T:Object
    {var old=AssetDatabase.LoadAssetAtPath<T>(path);if(old){EditorUtility.CopySerialized(value,old);Object.DestroyImmediate(value);return old;}AssetDatabase.CreateAsset(value,path);return value;}
    [MenuItem("Vampire Demo/Crypt/Polish HUD and fractured foreground stone")]
    public static void ApplyMenu(){EditorSceneManager.OpenScene(CryptBuilder.ScenePath);ApplyToOpenScene();}
    public static void ApplyBatch(){try{ApplyMenu();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    static Material Mat(Material source,string name,Color tint)
    {var material=new Material(source){name=name};material.SetColor("_BaseColor",tint);material.SetFloat("_Smoothness",.22f);return Save(material,Folder+name+".mat");}
    static GameObject Part(Transform parent,string name,Mesh mesh,Material surface,Material fracture,Vector3 position)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=position;
        go.AddComponent<MeshFilter>().sharedMesh=Save(mesh,Folder+"Stone_"+(meshIndex++)+".asset");go.AddComponent<MeshRenderer>().sharedMaterials=new[]{surface,fracture};return go;
    }
    static GameObject Group(Transform parent,Renderer source,string name)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation);go.transform.localScale=source.transform.lossyScale;return go;
    }
    static Mesh Rock(Vector3 size,int seed,bool wedge=false)=>CryptFracturedStoneMesh.Mesh(CryptFracturedStoneMesh.Rock(size,seed,wedge),"Closed chipped stone "+seed);
    public static void ApplyToOpenScene()
    {
        Directory.CreateDirectory(Folder);Directory.CreateDirectory(Evidence);AssetDatabase.Refresh();meshIndex=0;
        var old=Object.FindObjectOfType<CryptHudStonePolishSet>();var cut=Object.FindObjectOfType<CryptCameraCutaway>();
        if(old)
        {
            foreach(var state in old.originals)if(state.renderer)state.renderer.enabled=state.enabled;
            var owned=new HashSet<Renderer>(old.GetComponentsInChildren<Renderer>());if(cut)cut.vaultRibs=cut.vaultRibs.Where(r=>r && !owned.Contains(r)).ToArray();Object.DestroyImmediate(old.gameObject);
        }
        string before=PhysicalSignature();File.WriteAllText(Evidence+"/physical-before.txt",before);
        var root=new GameObject("Crypt unified HUD and fractured foreground stone").AddComponent<CryptHudStonePolishSet>();var originals=new List<CryptFreeAssetSet.RendererState>();
        Action<Renderer> hide=r=>{originals.Add(new CryptFreeAssetSet.RendererState{renderer=r,enabled=r.enabled,materials=r.sharedMaterials,filter=r.GetComponent<MeshFilter>(),mesh=r.GetComponent<MeshFilter>().sharedMesh});r.enabled=false;};
        var source=AssetDatabase.LoadAssetAtPath<Material>(CryptBuilder.Root+"Stone.mat");if(!source)throw new Exception("Existing unjointed limestone material missing");
        var stone=Mat(source,"Weathered foreground limestone",new Color(.47f,.46f,.44f));var fracture=Mat(source,"Exposed limestone breaks",new Color(.59f,.56f,.51f));var coffin=Mat(source,"Carved burial limestone",new Color(.47f,.47f,.45f));
        var collapsed=Object.FindObjectsOfType<MeshRenderer>().Single(r=>r.name=="Collapsed burial pier");hide(collapsed);var pile=Group(root.transform,collapsed,"Fractured collapsed burial pier");root.collapsedPier=pile;
        Part(pile.transform,"Split pier main mass",Rock(new Vector3(.70f,.90f,.90f),41,true),stone,fracture,new Vector3(-.15f,-.05f,0));
        Part(pile.transform,"Broken pier end",Rock(new Vector3(.32f,.76f,.82f),73,true),stone,fracture,new Vector3(.33f,-.12f,0));
        Part(pile.transform,"Loose upper pier shard",Rock(new Vector3(.20f,.22f,.45f),93,true),stone,fracture,new Vector3(.15f,.35f,-.05f));
        var coffins=new List<GameObject>();int index=0;
        foreach(var body in Object.FindObjectsOfType<MeshRenderer>().Where(r=>r.name=="Carved sarcophagus body").OrderBy(r=>r.transform.position.z).ToArray())
        {
            hide(body);var group=Group(root.transform,body,"Broken-edged stone sarcophagus "+index);var b=body.GetComponent<MeshFilter>().sharedMesh.bounds;var size=b.size;
            Part(group.transform,"Worn coffin foot course",Rock(new Vector3(size.x,.13f*size.y,size.z),110+index),coffin,fracture,b.center+Vector3.down*size.y*.435f);
            Part(group.transform,"Carved coffin body",Rock(new Vector3(size.x*.96f,size.y*.68f,size.z*.98f),120+index),coffin,fracture,b.center);
            Part(group.transform,"Chipped upper coffin rim",Rock(new Vector3(size.x,size.y*.14f,size.z),130+index),coffin,fracture,b.center+Vector3.up*size.y*.42f);
            var lid=Object.FindObjectsOfType<MeshRenderer>().Where(r=>r.name=="Chamfered sarcophagus lid").OrderBy(r=>(r.transform.position-body.transform.position).sqrMagnitude).First();hide(lid);
            var lidGroup=Group(group.transform,lid,"Cracked heavy coffin lid");b=lid.GetComponent<MeshFilter>().sharedMesh.bounds;size=b.size;var solid=CryptFracturedStoneMesh.Rock(size,150+index);
            var left=solid.Clone();var right=solid.Clone();var n=new Vector3(.32f,0,1).normalized;float split=size.z*.08f;
            CryptFracturedStoneMesh.Clip(left,n,split-.012f);CryptFracturedStoneMesh.Clip(right,-n,-split-.012f);
            Part(lidGroup.transform,"Fractured lid head",CryptFracturedStoneMesh.Mesh(left,"Cracked coffin lid head"),coffin,fracture,b.center);
            Part(lidGroup.transform,"Settled lid foot",CryptFracturedStoneMesh.Mesh(right,"Cracked coffin lid foot"),coffin,fracture,b.center-Vector3.up*.018f);
            coffins.Add(group);index++;
        }
        var variants=Enumerable.Range(0,12).Select(i=>Save(Rock(Vector3.one,310+i,i%3==0),Folder+"RubbleVariant_"+i+".asset")).ToArray();var rubble=new List<GameObject>();index=0;
        foreach(var renderer in Object.FindObjectsOfType<MeshRenderer>().Where(r=>r.name=="Broken masonry" || r.name=="Scattered vault fragment" || r.name=="Displaced sarcophagus lid").ToArray())
        {
            hide(renderer);var group=Group(root.transform,renderer,"Fractured near-ground masonry "+index);var mesh=renderer.GetComponent<MeshFilter>().sharedMesh.bounds;
            var piece=new GameObject("Angular stone shard");piece.transform.SetParent(group.transform,false);piece.transform.localPosition=mesh.center;piece.transform.localScale=mesh.size;piece.AddComponent<MeshFilter>().sharedMesh=variants[index%variants.Length];piece.AddComponent<MeshRenderer>().sharedMaterials=new[]{stone,fracture};rubble.Add(group);index++;
        }
        root.originals=originals.ToArray();root.coffins=coffins.ToArray();root.rubble=rubble.ToArray();root.rubbleVariants=variants;
        foreach(var target in Object.FindObjectsOfType<CryptInteractable>(true).Where(t=>t.action=="start"))target.GetComponent<DemoInteractable>().evidenceText="Rune Stone — begin ritual fight";
        if(cut)cut.vaultRibs=cut.vaultRibs.Concat(root.GetComponentsInChildren<Renderer>()).ToArray();
        string after=PhysicalSignature();File.WriteAllText(Evidence+"/physical-after.txt",after);if(before!=after)throw new Exception("HUD/stone polish changed physical or interaction authority");
        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);EditorSceneManager.SaveScene(root.gameObject.scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Evidence+"/applied.txt","Collapsed pier=1 (three fracture masses)\nCoffins="+coffins.Count+" (three body courses and two separated lid pieces each)\nRubble objects="+rubble.Count+"\nShared irregular rubble variants=12\nNo new colliders; original navigation, triggers, ranges and action routing unchanged.\n");
    }
    public static void BuildPlayerBatch()
    {
        try
        {
            string output=Path.GetFullPath("Builds/CryptHudStonePolish_20261207/VampireHunter_Crypt.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));Directory.CreateDirectory(Evidence);CryptBuildProfile.Validate();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{CryptBuilder.ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            File.WriteAllText(Evidence+"/build-player.txt",report.summary.result+"\nErrors="+report.summary.totalErrors+"\nWarnings="+report.summary.totalWarnings+"\nOutput="+output);EditorApplication.Exit(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded?0:1);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
