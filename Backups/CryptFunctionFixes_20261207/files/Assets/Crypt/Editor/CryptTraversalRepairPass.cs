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

public static class CryptTraversalRepairPass
{
    public const string Evidence="Evidence/four-repairs-20261207";
    [MenuItem("Vampire Demo/Crypt/Apply four playtest repairs")]
    public static void ApplyMenu(){EditorSceneManager.OpenScene(CryptBuilder.ScenePath);ApplyToOpenScene();}
    public static void ApplyBatch(){try{ApplyMenu();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    static Bounds BoundsOf(GameObject go){var rs=go.GetComponentsInChildren<MeshRenderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b;}
    public static void ApplyToOpenScene()
    {
        var props=Object.FindObjectOfType<CryptUtilityPropSet>();if(!props)return;
        var previous=Object.FindObjectOfType<CryptTraversalRepairSet>();if(previous)Object.DestroyImmediate(previous.gameObject);
        var root=new GameObject("Crypt four playtest repairs").AddComponent<CryptTraversalRepairSet>();
        var bodies=new List<BoxCollider>();var obstacles=new List<NavMeshObstacle>();
        foreach(var target in props.originalTargets)
        {
            GameObject visual=target.action=="start"?props.runeStone:target.action=="preparation"?props.preparationLectern:target.action=="exit"?props.exitDoor:
                props.checkpoints.OrderBy(p=>(p.transform.position-target.transform.position).sqrMagnitude).First();
            var binding=target.GetComponent<CryptInteractionView>();if(!binding)binding=target.gameObject.AddComponent<CryptInteractionView>();binding.visual=visual;
            var owned=new List<Collider>();var b=BoundsOf(visual);
            Action<Vector3,Vector3,string> body=(center,size,name)=>
            {
                var go=new GameObject(name);go.layer=8;go.transform.SetParent(root.transform,false);go.transform.position=center;
                var collider=go.AddComponent<BoxCollider>();collider.size=size;owned.Add(collider);bodies.Add(collider);
            };
            if(target.action=="checkpoint")body(visual.transform.position+Vector3.up*.21f,new Vector3(.70f,.42f,.70f),"Checkpoint solid limestone base");
            else if(target.action=="start")body(b.center,new Vector3(b.size.x*.88f,b.size.y,b.size.z*.85f),"Ritual stone solid body");
            else if(target.action=="preparation")
            {
                body(new Vector3(b.center.x,b.min.y+.43f,b.center.z),new Vector3(.26f,.86f,.26f),"Preparation lectern solid stem");
                body(new Vector3(b.center.x,b.max.y-.20f,b.center.z),new Vector3(b.size.x*.9f,.30f,b.size.z*.85f),"Preparation lectern solid tabletop");
            }
            else if(target.action=="exit")
            {
                target.transform.position=new Vector3(b.center.x,1,60.1f);
                target.GetComponent<DemoInteractable>().range=1.5f;
            }
            binding.bodies=owned.ToArray();EditorUtility.SetDirty(binding);
            if(owned.Count>0)
            {
                var footprint=owned[0].bounds;foreach(var collider in owned)footprint.Encapsulate(collider.bounds);
                var go=new GameObject("Solid prop navigation footprint");go.transform.SetParent(root.transform,false);go.transform.position=footprint.center;
                var obstacle=go.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;obstacle.size=footprint.size;obstacle.carving=true;obstacle.carveOnlyStationary=true;obstacles.Add(obstacle);
            }
        }
        root.bodies=bodies.ToArray();root.obstacles=obstacles.ToArray();
        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);EditorSceneManager.SaveScene(root.gameObject.scene);AssetDatabase.SaveAssets();
        Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"/applied.txt","Version="+CryptTraversalRepairSet.Version+"\nBody colliders="+bodies.Count+"\nCarving obstacles="+obstacles.Count+"\nExit anchor=(0,1,60.1), range=1.5, existing selection tolerance=.3\nOriginal activation components, triggers and completion conditions retained.\n");
        Debug.Log("CRYPT FOUR REPAIRS APPLIED");
    }
    public static void BuildPlayerBatch()
    {
        try
        {
            string output=Path.GetFullPath("Builds/CryptFourRepairs_20261207/VampireHunter_Crypt.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));Directory.CreateDirectory(Evidence);
            CryptBuildProfile.Validate();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{CryptBuilder.ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            File.WriteAllText(Evidence+"/build-player.txt",report.summary.result+"\nErrors="+report.summary.totalErrors+"\nWarnings="+report.summary.totalWarnings+"\nOutput="+output);EditorApplication.Exit(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded?0:1);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
