using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.AI;
using VampireHunter.Crypt;
using Object=UnityEngine.Object;

public static class CryptUtilityPropPass
{
    public const string Source="Assets/Crypt/Art/ThirdParty/UtilityPropsCC0/";
    const string Prepared=CryptFreeAssetPass.Prepared;
    public static string Evidence
    {
        get {var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-crypt-evidence");return i>=0 && i+1<args.Length?args[i+1]:"Evidence/utility-props-20261207";}
    }
    static Mesh waterMesh,plinthMesh,portalMesh;
    static Material waterMaterial,runeMaterial,stoneMaterial;
    [MenuItem("Vampire Demo/Crypt/Replace water checkpoints preparation and exit")]
    public static void ApplyMenu(){Import();Apply();}
    public static void ApplyBatch()
    {
        try {ApplyMenu();Apply();EditorApplication.Exit(0);}
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
    }
    public static void ApplyIfAvailable(){if(File.Exists(Source+"puddle-plate/model.json"))ApplyMenu();}
    public static void BuildPlayerBatch()
    {
        try
        {
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-crypt-player-output");
            string output=Path.GetFullPath(i>=0 && i+1<args.Length?args[i+1]:"Builds/CryptUtilityProps_20261207/VampireHunter_Crypt.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));Directory.CreateDirectory(Evidence);
            CryptBuildProfile.Validate();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{CryptBuilder.ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            File.WriteAllText(Evidence+"/build-player.txt",report.summary.result+"\nErrors="+report.summary.totalErrors+"\nWarnings="+report.summary.totalWarnings+"\nOutput="+output);
            EditorApplication.Exit(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded?0:1);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static T Save<T>(T value,string path)where T:Object
    {
        var old=AssetDatabase.LoadAssetAtPath<T>(path);
        if(old){EditorUtility.CopySerialized(value,old);Object.DestroyImmediate(value);return old;}
        AssetDatabase.CreateAsset(value,path);return value;
    }
    static Vector3 V(float[] a,int i){return new Vector3(a[i*3],a[i*3+1],a[i*3+2]);}
    static void Import()
    {
        Directory.CreateDirectory(Evidence);AssetDatabase.Refresh();
        foreach(string slug in new[]{"iron-lantern","fantasy-rune-stone","dungeon-oak-door"})
        {
            string directory=Source+slug+"/";var spec=JsonUtility.FromJson<CryptFreeAssetPass.ModelSpec>(File.ReadAllText(directory+"model.json"));
            var materials=spec.materials.Select((m,i)=>CryptFreeAssetPass.MakeMaterial(m,directory,"UP_"+slug+"_"+i)).ToArray();
            foreach(var material in materials)
            {
                material.SetColor("_BaseColor",slug=="fantasy-rune-stone"?new Color(.8f,.8f,.8f):new Color(.88f,.85f,.8f));
                if(slug=="fantasy-rune-stone")
                {
                    material.shader=Shader.Find("VampireHunter/CryptRuneStone");
                    if(!material.shader)throw new Exception("Missing crimson rune shader");
                    material.SetColor("_RuneColor",new Color(.55f,.025f,.018f));material.SetFloat("_RuneGlow",1.2f);material.SetFloat("_MossDarkening",.92f);runeMaterial=material;
                }
                EditorUtility.SetDirty(material);
            }
            var model=new GameObject(slug);
            foreach(var part in spec.parts)
            {
                var mesh=CryptModelMeshClip.Build(part,Vector3.one*-100,Vector3.one*100,Vector3.one,Vector3.zero,"UP_"+slug);
                Visual(model.transform,part.name,Save(mesh,Prepared+"UP_"+slug+"_"+part.name+".asset"),materials[part.material]);
            }
            PrefabUtility.SaveAsPrefabAsset(model,Prepared+"UP_"+slug+".prefab");Object.DestroyImmediate(model);
        }
        var water=JsonUtility.FromJson<CryptFreeAssetPass.ModelSpec>(File.ReadAllText(Source+"puddle-plate/model.json"));
        waterMesh=Save(WaterSurface(water.parts.Single()),Prepared+"UP_SoftShorePuddle.asset");
        waterMaterial=Save(new Material(Shader.Find("VampireHunter/CryptPuddle")){name="UP_Quiet crypt water"},Prepared+"UP_QuietWater.mat");
        waterMaterial.SetColor("_WaterTint",new Color(.055f,.075f,.095f,.24f));waterMaterial.SetFloat("_Smoothness",.94f);waterMaterial.SetFloat("_RippleStrength",.018f);waterMaterial.SetFloat("_EdgeFade",.14f);waterMaterial.renderQueue=2990;waterMaterial.SetOverrideTag("RenderType","Transparent");
        stoneMaterial=AssetDatabase.LoadAssetAtPath<Material>(Prepared+"WT_RoughLimestone.mat");
        if(!stoneMaterial)throw new Exception("Existing A1 wall stone is required for matched plinths and doorway");
        plinthMesh=Save(StonePlinth(),Prepared+"UP_OctagonalStonePlinth.asset");portalMesh=Save(Portal(),Prepared+"UP_ExitStonePortal.asset");
        EditorUtility.SetDirty(waterMaterial);AssetDatabase.SaveAssets();
    }
    static string Key(Vector3 p){return Mathf.RoundToInt(p.x*10000)+"/"+Mathf.RoundToInt(p.y*10000)+"/"+Mathf.RoundToInt(p.z*10000);}
    static Mesh WaterSurface(CryptFreeAssetPass.PartSpec source)
    {
        // Keep the supplied three irregular pool surfaces, omit their underside/side walls,
        // and feather only the true outer shoreline. Internal triangulation stays opaque.
        var indices=new List<int>();var edgeCount=new Dictionary<string,int>();var edgeVertices=new Dictionary<string,string[]>();
        for(int t=0;t<source.triangles.Length;t+=3)
        {
            int a=source.triangles[t],b=source.triangles[t+1],c=source.triangles[t+2];
            if(V(source.normals,a).y+V(source.normals,b).y+V(source.normals,c).y<2.7f)continue;
            indices.AddRange(new[]{a,b,c});var keys=new[]{Key(V(source.vertices,a)),Key(V(source.vertices,b)),Key(V(source.vertices,c))};
            for(int i=0;i<3;i++){string x=keys[i],y=keys[(i+1)%3];string key=string.CompareOrdinal(x,y)<0?x+"|"+y:y+"|"+x;edgeCount[key]=edgeCount.TryGetValue(key,out int count)?count+1:1;edgeVertices[key]=new[]{x,y};}
        }
        var boundary=new HashSet<string>(edgeCount.Where(e=>e.Value==1).SelectMany(e=>edgeVertices[e.Key]));
        var unique=indices.Distinct().ToArray();var remap=unique.Select((old,index)=>new{old,index}).ToDictionary(x=>x.old,x=>x.index);
        var mesh=new Mesh{name="A1 supplied puddle geometry with feathered shoreline"};
        mesh.vertices=unique.Select(i=>{var p=V(source.vertices,i);p.y=0;return p;}).ToArray();mesh.triangles=indices.Select(i=>remap[i]).ToArray();
        mesh.colors=unique.Select(i=>new Color(1,1,1,boundary.Contains(Key(V(source.vertices,i)))?0:1)).ToArray();
        mesh.uv=mesh.vertices.Select(p=>new Vector2(p.x,p.z)).ToArray();mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
    }
    static void Quad(List<Vector3> v,List<int> t,List<Vector2> uv,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
    {
        int start=v.Count;v.AddRange(new[]{a,b,c,d});t.AddRange(new[]{start,start+2,start+1,start,start+3,start+2});
        float width=Vector3.Distance(a,b),height=Vector3.Distance(b,c);uv.AddRange(new[]{Vector2.zero,new Vector2(width,0),new Vector2(width,height),new Vector2(0,height)});
    }
    static Mesh Finish(string name,List<Vector3> v,List<int> t,List<Vector2> uv)
    {var mesh=new Mesh{name=name};mesh.vertices=v.ToArray();mesh.triangles=t.ToArray();mesh.uv=uv.ToArray();mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;}
    static Mesh StonePlinth()
    {
        var v=new List<Vector3>();var t=new List<int>();var uv=new List<Vector2>();
        var radii=new[]{.38f,.38f,.33f,.32f,.36f,.36f};var heights=new[]{0,.055f,.105f,.35f,.39f,.42f};const int sides=12;
        Func<int,int,Vector3> p=(ring,i)=>new Vector3(Mathf.Cos(i*Mathf.PI*2/sides)*radii[ring],heights[ring],Mathf.Sin(i*Mathf.PI*2/sides)*radii[ring]);
        for(int r=0;r<radii.Length-1;r++)for(int i=0;i<sides;i++)Quad(v,t,uv,p(r,i),p(r,i+1),p(r+1,i+1),p(r+1,i));
        for(int i=0;i<sides;i++){int start=v.Count;v.AddRange(new[]{new Vector3(0,.42f,0),p(5,i+1),p(5,i)});t.AddRange(new[]{start,start+1,start+2});uv.AddRange(new[]{new Vector2(.38f,.38f),new Vector2(p(5,i+1).x+.38f,p(5,i+1).z+.38f),new Vector2(p(5,i).x+.38f,p(5,i).z+.38f)});}
        return Finish("Bevelled twelve-sided limestone checkpoint base",v,t,uv);
    }
    static Mesh Portal()
    {
        var v=new List<Vector3>();var t=new List<int>();var uv=new List<Vector2>();
        Action<Vector3[],int[][]> solid=(points,faces)=>
        {
            Vector3 center=Vector3.zero;foreach(var point in points)center+=point;center/=points.Length;
            foreach(var face in faces)
            {
                Vector3 a=points[face[0]],b=points[face[1]],c=points[face[2]],d=points[face[3]];
                // Arc wedges and rectangular jambs have different vertex orderings.
                // Orient each face from its own convex solid, rather than reusing cube winding.
                if(Vector3.Dot(Vector3.Cross(c-a,b-a),(a+b+c+d)/4-center)<0)Quad(v,t,uv,a,d,c,b);else Quad(v,t,uv,a,b,c,d);
            }
        };
        var faces=new[]{new[]{0,1,3,2},new[]{5,4,6,7},new[]{4,0,2,6},new[]{1,5,7,3},new[]{2,3,7,6},new[]{4,5,1,0}};
        Action<Vector3,Vector3> block=(center,size)=>
        {
            Vector3 h=size/2;var a=new Vector3[8];for(int i=0;i<8;i++)a[i]=center+new Vector3((i&1)==0?-h.x:h.x,(i&2)==0?-h.y:h.y,(i&4)==0?-h.z:h.z);
            solid(a,faces);
        };
        for(int side=-1;side<=1;side+=2)for(int course=0;course<4;course++)block(new Vector3(side*.935f,.195f+course*.392f,0),new Vector3(.25f,.38f,.38f));
        for(int i=0;i<11;i++)
        {
            float a=i*Mathf.PI/11+.006f,b=(i+1)*Mathf.PI/11-.006f;var p=new Vector3[8];
            for(int z=0;z<2;z++)for(int r=0;r<2;r++)for(int end=0;end<2;end++){float angle=end==0?a:b,radius=r==0?.81f:1.06f;p[z*4+r*2+end]=new Vector3(Mathf.Cos(angle)*radius,1.568f+Mathf.Sin(angle)*radius,z==0?-.19f:.19f);}
            solid(p,faces);
        }
        return Finish("Rough limestone arch fitted around E1 oak door",v,t,uv);
    }
    static GameObject Visual(Transform parent,string name,Mesh mesh,Material material)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;return go;
    }
    static Bounds BoundsOf(GameObject go){var r=go.GetComponentsInChildren<MeshRenderer>();var b=r[0].bounds;foreach(var renderer in r)b.Encapsulate(renderer.bounds);return b;}
    static GameObject Place(string path,Transform parent,Vector3 position,float height,float yaw)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!prefab)throw new Exception("Missing prop prefab "+path);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);go.transform.rotation=Quaternion.Euler(0,yaw,0);var b=BoundsOf(go);
        go.transform.localScale=Vector3.one*(height/b.size.y);b=BoundsOf(go);go.transform.position+=position-new Vector3(b.center.x,b.min.y,b.center.z);return go;
    }
    static void Restore()
    {
        var old=Object.FindObjectOfType<CryptUtilityPropSet>();if(!old)return;
        foreach(var s in old.originals)if(s.renderer)s.renderer.enabled=s.enabled;
        foreach(var s in old.originalLights)if(s.light)s.light.enabled=s.enabled;
        var cut=Object.FindObjectOfType<CryptCameraCutaway>();if(cut)cut.vaultRibs=old.originalVaultRibs;
        Object.DestroyImmediate(old.gameObject);
    }
    public static string AuthoritySignature()
    {
        var extra=Object.FindObjectsOfType<CryptInteractable>(true).Select(c=>c.name+"|"+EditorJsonUtility.ToJson(c))
            .Concat(Object.FindObjectsOfType<NavMeshObstacle>(true).Select(c=>c.name+"|"+EditorJsonUtility.ToJson(c)));
        return CryptFreeAssetPass.CoreSignature()+"\n"+string.Join("\n",extra.OrderBy(x=>x,StringComparer.Ordinal));
    }
    static void Apply()
    {
        Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);Restore();
        string before=AuthoritySignature();File.WriteAllText(Evidence+"/core-before.txt",before);
        var root=new GameObject("Crypt A1 B1 C1 D1 E1 utility prop pass").AddComponent<CryptUtilityPropSet>();
        var originals=new List<CryptFreeAssetSet.RendererState>();var lights=new List<CryptUtilityPropSet.LightState>();
        var targets=Object.FindObjectsOfType<CryptInteractable>(true).Where(c=>new[]{"checkpoint","start","preparation","exit"}.Contains(c.action)).OrderBy(c=>c.action).ThenBy(c=>c.transform.position.z).ToArray();
        if(targets.Length!=5)throw new Exception("Expected two checkpoints, start, preparation and exit");
        Action<Renderer> hide=r=>{originals.Add(new CryptFreeAssetSet.RendererState{renderer=r,enabled=r.enabled});r.enabled=false;};
        var puddles=new List<GameObject>();
        foreach(var old in Object.FindObjectsOfType<MeshRenderer>().Where(r=>r.name=="Cold standing water").ToArray())
        {
            hide(old);var go=Visual(root.transform,"A1 soft shoreline puddle "+puddles.Count,waterMesh,waterMaterial);
            go.transform.SetPositionAndRotation(new Vector3(old.transform.position.x,.135f,old.transform.position.z),old.transform.rotation);go.transform.localScale=new Vector3(.924f,1,.893f);puddles.Add(go);
        }
        if(puddles.Count!=4)throw new Exception("Expected four old rectangular puddles");
        var checkpoints=new List<GameObject>();
        foreach(var target in targets)
        {
            hide(target.GetComponent<Renderer>());Vector3 p=target.transform.position;p.y=.02f;
            if(target.action=="checkpoint")
            {
                var group=new GameObject("B1 lantern checkpoint "+checkpoints.Count);group.transform.SetParent(root.transform,false);group.transform.position=p;
                Visual(group.transform,"Chamfered limestone checkpoint base",plinthMesh,stoneMaterial);
                var lantern=Place(Prepared+"UP_iron-lantern.prefab",group.transform,p+Vector3.up*.42f,.58f,25);
                var original=Object.FindObjectsOfType<Light>().Single(l=>l.name=="Local atmospheric light" && Vector3.Distance(l.transform.position,new Vector3(p.x,1.5f,p.z))<.05f);
                lights.Add(new CryptUtilityPropSet.LightState{light=original,enabled=original.enabled});original.enabled=false;
                Vector3 candle=p+Vector3.up*.73f;CryptBrazierLecternPass.CreateFire(group.transform,candle,false,.12f);
                group.GetComponentInChildren<ParticleSystem>().name="Checkpoint quiet candle flame";
                var light=new GameObject("Checkpoint candle warm light").AddComponent<Light>();light.transform.SetParent(group.transform,true);light.transform.position=candle;light.type=LightType.Point;light.color=new Color(1,.57f,.28f);light.intensity=.7f;light.range=3.4f;light.shadows=LightShadows.None;
                var flicker=light.gameObject.AddComponent<CryptTorchFlicker>();flicker.baseIntensity=.7f;flicker.amplitude=.045f;flicker.speed=3.2f;flicker.positionJitter=.002f;checkpoints.Add(group);
            }
            else if(target.action=="start")
            {
                root.runeStone=Place(Prepared+"UP_fantasy-rune-stone.prefab",root.transform,p,1.18f,0);root.runeStone.name="C1 crimson ritual activation stone";
                var light=new GameObject("Restrained crimson rune light").AddComponent<Light>();light.transform.SetParent(root.runeStone.transform,true);light.transform.position=p+new Vector3(0,.62f,-.4f);light.type=LightType.Point;light.color=new Color(.65f,.035f,.02f);light.intensity=.35f;light.range=1.8f;light.shadows=LightShadows.None;
            }
            else if(target.action=="preparation")
            {
                root.preparationLectern=Place(Prepared+"BL_library-reading-lectern.prefab",root.transform,p,1.25f,0);root.preparationLectern.name="D1 open book preparation lectern";
                var light=new GameObject("Soft warm preparation reading light").AddComponent<Light>();light.transform.SetParent(root.preparationLectern.transform,true);light.transform.position=p+new Vector3(-.25f,1.8f,-.5f);light.type=LightType.Point;light.color=new Color(1,.67f,.4f);light.intensity=.55f;light.range=2.5f;light.shadows=LightShadows.None;
            }
            else if(target.action=="exit")
            {
                // Mount the visual on the existing end wall. The original exit trigger
                // stays at its original location in front of the door, with no new collider.
                var group=new GameObject("E1 chapel exit oak door and stone surround");group.transform.SetParent(root.transform,false);group.transform.position=new Vector3(p.x,.02f,60.55f);
                root.exitDoor=group;Place(Prepared+"UP_dungeon-oak-door.prefab",group.transform,group.transform.position,2.35f,0);Visual(group.transform,"Rough limestone exit arch",portalMesh,stoneMaterial);
                var light=new GameObject("Soft warm exit bounce").AddComponent<Light>();light.transform.SetParent(group.transform,true);light.transform.position=new Vector3(-.9f,1.85f,59.65f);light.type=LightType.Point;light.color=new Color(1,.63f,.36f);light.intensity=.65f;light.range=3;light.shadows=LightShadows.None;
            }
        }
        root.puddles=puddles.ToArray();root.checkpoints=checkpoints.ToArray();root.originalTargets=targets;root.originals=originals.ToArray();root.originalLights=lights.ToArray();root.waterMaterial=waterMaterial;root.runeMaterial=runeMaterial;
        var cut=Object.FindObjectOfType<CryptCameraCutaway>();root.originalVaultRibs=cut.vaultRibs;cut.vaultRibs=cut.vaultRibs.Concat(root.GetComponentsInChildren<MeshRenderer>().Where(r=>r.sharedMaterial!=waterMaterial)).ToArray();
        string after=AuthoritySignature();File.WriteAllText(Evidence+"/core-after.txt",after);if(before!=after)throw new Exception("Utility art pass changed interaction, collision or navigation authority");
        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);EditorSceneManager.SaveScene(root.gameObject.scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Evidence+"/applied.txt","A1 puddles=4\nB1 lantern checkpoints=2\nC1 crimson rune stone=1\nD1 reused open-book lectern=1\nE1 oak door=1\nHidden original renderers="+originals.Count+"\nOriginal chapter targets=5, retained with unchanged triggers, transforms, ranges and scripts.\nAuthority signature identical. No new colliders or interactables.\n");
        Debug.Log("UTILITY PROPS APPLIED: four puddles, two lantern checkpoints, crimson rune stone, preparation lectern and exit door.");
        CryptTraversalRepairPass.ApplyToOpenScene();
    }
}
