using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VampireHunter.Crypt;
using Object=UnityEngine.Object;

public static class CryptWallTorchPass
{
    public static string Evidence
    {
        get {var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-crypt-evidence");return i>=0 && i+1<args.Length?args[i+1]:"Evidence/wall-torch-20261207";}
    }
    public const string Source="Assets/Crypt/Art/ThirdParty/WallTorchCC0/";
    public const string Prepared="Assets/Crypt/Art/Prepared/";
    public const float TorchBackCut=.405f;
    static CryptFreeAssetPass.PartSpec wallSource;
    static Material wallMaterial,torchMaterial,capMaterial;
    static Mesh torchMesh;
    static readonly Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
    [MenuItem("Vampire Demo/Crypt/Apply A1 walls and B2 wall torches")]
    public static void ApplyMenu(){Import();Apply();}
    public static void ApplyBatch(){try{ApplyMenu();Apply();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    public static void ApplyIfAvailable(){if(File.Exists(Source+"dungeon-wall-straight/model.json"))ApplyMenu();}
    static T Save<T>(T value,string path)where T:Object
    {
        var old=AssetDatabase.LoadAssetAtPath<T>(path);if(old){EditorUtility.CopySerialized(value,old);Object.DestroyImmediate(value);return old;}
        AssetDatabase.CreateAsset(value,path);return value;
    }
    static void Import()
    {
        Directory.CreateDirectory(Evidence);AssetDatabase.Refresh();meshes.Clear();
        var wall=JsonUtility.FromJson<CryptFreeAssetPass.ModelSpec>(File.ReadAllText(Source+"dungeon-wall-straight/model.json"));wallSource=wall.parts.Single();
        var torch=JsonUtility.FromJson<CryptFreeAssetPass.ModelSpec>(File.ReadAllText(Source+"wall-torch-sconce/model.json"));
        wallMaterial=CryptFreeAssetPass.MakeMaterial(wall.materials[0],Source+"dungeon-wall-straight/","WT_RoughLimestone");
        wallMaterial.SetColor("_BaseColor",new Color(.78f,.77f,.74f));wallMaterial.SetFloat("_BumpScale",.9f);EditorUtility.SetDirty(wallMaterial);
        torchMaterial=CryptFreeAssetPass.MakeMaterial(torch.materials[0],Source+"wall-torch-sconce/","WT_IronTorch");
        torchMaterial.SetColor("_BaseColor",new Color(.85f,.82f,.77f));torchMaterial.SetFloat("_BumpScale",.8f);EditorUtility.SetDirty(torchMaterial);
        capMaterial=Save(new Material(Shader.Find("Universal Render Pipeline/Lit")){name="WT_RecessedStoneEnds"},Prepared+"WT_RecessedStoneEnds.mat");
        capMaterial.SetColor("_BaseColor",new Color(.2f,.21f,.2f));capMaterial.SetFloat("_Smoothness",.08f);EditorUtility.SetDirty(capMaterial);
        var torchPart=TrimPaleWall(torch.parts.Single());
        torchMesh=Save(CryptModelMeshClip.Build(torchPart,new Vector3(-10,-10,-10),new Vector3(10,10,TorchBackCut),Vector3.one,Vector3.zero,"B2 iron wall torch without supplied wall block"),Prepared+"WT_CroppedTorch.asset");
        File.WriteAllText(Evidence+"/torch-mesh-trim.txt","Original triangles="+torch.parts.Single().triangles.Length/3+"\nRetained triangles="+torchMesh.triangles.Length/3+"\nRemove pale rear wall faces by original texture color and cap rear depth at Unity-local Z="+TorchBackCut+". Preserve the dark iron backplate, bracket, original UVs and normals. Rear cut mounts against the stone wall.\n");
        AssetDatabase.SaveAssets();
    }
    static void Restore()
    {
        var previous=Object.FindObjectOfType<CryptWallTorchSet>();if(!previous)return;
        foreach(var original in previous.originals)if(original.renderer){original.renderer.enabled=original.enabled;if(original.filter)original.filter.sharedMesh=original.mesh;}
        foreach(var torch in previous.disabledTorches)if(torch)torch.SetActive(true);
        var cut=Object.FindObjectOfType<CryptCameraCutaway>();if(cut)cut.vaultRibs=previous.originalVaultRibs;
        Object.DestroyImmediate(previous.gameObject);
    }
    static CryptFreeAssetPass.PartSpec TrimPaleWall(CryptFreeAssetPass.PartSpec source)
    {
        string path=Source+"wall-torch-sconce/texture_0.jpg";var importer=(TextureImporter)AssetImporter.GetAtPath(path);bool readable=importer.isReadable;
        if(!readable){importer.isReadable=true;importer.SaveAndReimport();}var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);var colors=texture.GetPixels32();int width=texture.width,height=texture.height;
        var kept=new List<int>();
        for(int i=0;i<source.triangles.Length;i+=3)
        {
            int a=source.triangles[i],b=source.triangles[i+1],c=source.triangles[i+2];float z=(source.vertices[a*3+2]+source.vertices[b*3+2]+source.vertices[c*3+2])/3;
            float u=(source.uv[a*2]+source.uv[b*2]+source.uv[c*2])/3,v=(source.uv[a*2+1]+source.uv[b*2+1]+source.uv[c*2+1])/3;
            var color=colors[Mathf.Clamp((int)(v*height),0,height-1)*width+Mathf.Clamp((int)(u*width),0,width-1)];
            if(z>.295f && color.r>135 && color.g>135 && color.b>125 && Mathf.Max(color.r,Mathf.Max(color.g,color.b))-Mathf.Min(color.r,Mathf.Min(color.g,color.b))<60)continue;
            kept.Add(a);kept.Add(b);kept.Add(c);
        }
        if(!readable){importer.isReadable=false;importer.SaveAndReimport();}
        return new CryptFreeAssetPass.PartSpec{name=source.name,material=source.material,vertices=source.vertices,normals=source.normals,uv=source.uv,colors=source.colors,triangles=kept.ToArray()};
    }
    static string Number(float n){return n.ToString("F3",CultureInfo.InvariantCulture).Replace('-','n').Replace('.','p');}
    static Mesh Tile(float minX,float maxX,float minY,float maxY,float depth)
    {
        string key="WT_Tile_"+Number(minX)+"_"+Number(maxX)+"_"+Number(minY)+"_"+Number(maxY)+"_"+Number(depth);
        if(meshes.TryGetValue(key,out var cached))return cached;
        const float sourceDepth=.66463414f,sourceCenter=.0016090125f;float scale=depth/sourceDepth;
        var mesh=CryptModelMeshClip.Build(wallSource,new Vector3(minX,minY,-10),new Vector3(maxX,maxY,10),new Vector3(1,1,scale),new Vector3(0,0,-sourceCenter*scale),key);
        meshes[key]=Save(mesh,Prepared+key+".asset");return meshes[key];
    }
    static Mesh Ends(float span,float height,float depth)
    {
        string key="WT_Ends_"+Number(span)+"_"+Number(height)+"_"+Number(depth);if(meshes.TryGetValue(key,out var cached))return cached;
        float x=span/2,z=depth/2;var vertices=new[]{new Vector3(-x,0,-z),new Vector3(-x,0,z),new Vector3(-x,height,z),new Vector3(-x,height,-z),new Vector3(x,0,z),new Vector3(x,0,-z),new Vector3(x,height,-z),new Vector3(x,height,z),new Vector3(-x,height,-z),new Vector3(-x,height,z),new Vector3(x,height,z),new Vector3(x,height,-z)};
        var mesh=new Mesh{name=key};mesh.vertices=vertices;mesh.triangles=new[]{0,1,2,0,2,3,4,5,6,4,6,7,8,9,10,8,10,11};mesh.uv=Enumerable.Range(0,12).Select(i=>new Vector2(i%4==1 || i%4==2?1:0,i%4>=2?1:0)).ToArray();mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
        meshes[key]=Save(mesh,Prepared+key+".asset");return meshes[key];
    }
    static GameObject Visual(Transform parent,string name,Mesh mesh,Material material,Vector3 local)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=local;
        go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;GameObjectUtility.SetStaticEditorFlags(go,StaticEditorFlags.BatchingStatic);return go;
    }
    static void Apply()
    {
        Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);Restore();
        string before=CryptFreeAssetPass.CoreSignature();File.WriteAllText(Evidence+"/core-before.txt",before);
        var root=new GameObject("Crypt A1 masonry and B2 wall torch pass").AddComponent<CryptWallTorchSet>();var originals=new List<CryptFreeAssetSet.RendererState>();
        var sourceWalls=Object.FindObjectsOfType<MeshRenderer>().Where(r=>r.name=="Crypt wall").OrderBy(r=>r.transform.position.z).ThenBy(r=>r.transform.position.x).ToArray();
        if(sourceWalls.Length!=19)throw new Exception("Expected 19 original collision wall segments, found "+sourceWalls.Length);
        foreach(var renderer in Object.FindObjectsOfType<Renderer>().Where(r=>r.name=="Crypt wall" || r.name=="Stone wall course"))
        {originals.Add(new CryptFreeAssetSet.RendererState{renderer=renderer,enabled=renderer.enabled});renderer.enabled=false;}
        root.removedLegacyWallTriangles=CryptLegacyWallPrune.Apply(sourceWalls.Select(w=>w.GetComponent<BoxCollider>().bounds).ToArray(),r=>{var filter=r.GetComponent<MeshFilter>();originals.Add(new CryptFreeAssetSet.RendererState{renderer=r,enabled=r.enabled,filter=filter,mesh=filter.sharedMesh});});
        var segments=new List<GameObject>();var panels=new List<GameObject>();var bounds=new List<Bounds>();
        foreach(var wall in sourceWalls)
        {
            var size=wall.GetComponent<BoxCollider>().bounds.size;bool horizontal=size.x>size.z;float span=horizontal?size.x:size.z,depth=(horizontal?size.z:size.x)+.065f,height=size.y;
            var group=new GameObject("Imported A1 masonry wall "+segments.Count);group.transform.SetParent(root.transform);group.transform.position=new Vector3(wall.transform.position.x,wall.bounds.min.y,wall.transform.position.z);group.transform.rotation=Quaternion.Euler(0,horizontal?0:-90,0);
            for(int row=0;row*4<height-.001f;row++)for(int column=0;column*4<span-.001f;column++)
            {
                float minX=column==0?0:-.15f,maxX=Mathf.Min(4.150566f,span-column*4),tileHeight=Mathf.Min(4,height-row*4);
                // Upper courses use a dry middle section of A1 rather than repeating the mossy foot.
                float sourceY=row==0?0:1.5f;
                var mesh=Tile(minX,maxX,sourceY,sourceY+tileHeight,depth);panels.Add(Visual(group.transform,"Rough limestone wall panel",mesh,wallMaterial,new Vector3(-span/2+column*4,row*4-sourceY,0)));
            }
            Visual(group.transform,"Closed stone wall ends",Ends(span,height,depth),capMaterial,Vector3.zero);segments.Add(group);bounds.Add(wall.GetComponent<BoxCollider>().bounds);
        }
        var oldArt=Object.FindObjectOfType<CryptFreeAssetSet>();
        var oldTorches=oldArt.torches.Where(t=>t.name=="pf_torch_fire_01").ToArray();if(oldTorches.Length!=2)throw new Exception("Expected two original wall-mounted Viking torches");
        foreach(var torch in oldTorches)torch.SetActive(false);
        var positions=new[]{new Vector3(-7.9675f,1.65f,19.5f),new Vector3(7.9675f,1.65f,23.5f),new Vector3(-10.9675f,1.8f,39.5f),new Vector3(-10.9675f,1.8f,49.5f),new Vector3(10.9675f,1.8f,40.5f),new Vector3(10.9675f,1.8f,50.5f)};
        var torches=new List<GameObject>();const float torchScale=.62f;
        foreach(var position in positions)
        {
            Vector3 outward=position.x<0?Vector3.right:Vector3.left;
            var torch=new GameObject("Imported B2 wall torch "+torches.Count);torch.transform.SetParent(root.transform);torch.transform.SetPositionAndRotation(position+outward*(TorchBackCut*torchScale+.01f),Quaternion.LookRotation(-outward));torch.transform.localScale=Vector3.one*torchScale;
            Visual(torch.transform,"Cropped iron torch and wall bracket",torchMesh,torchMaterial,Vector3.zero);
            Vector3 firePoint=torch.transform.TransformPoint(new Vector3(0,.78f,-.37f));
            CryptBrazierLecternPass.CreateFire(torch.transform,firePoint,false,.7f);CryptBrazierLecternPass.CreateFire(torch.transform,firePoint,true,.7f);
            foreach(var particles in torch.GetComponentsInChildren<ParticleSystem>())particles.name=particles.name=="Brazier tapered flame"?"Wall torch natural flame":"Wall torch fine embers";
            var light=new GameObject("Wall torch warm light").AddComponent<Light>();light.transform.SetParent(torch.transform,true);light.transform.position=firePoint+outward*.18f+Vector3.up*.12f;
            light.type=LightType.Point;light.color=new Color(1,.49f,.2f);light.intensity=1.05f;light.range=3.6f;light.shadows=LightShadows.None;
            var flicker=light.gameObject.AddComponent<CryptTorchFlicker>();flicker.baseIntensity=1.05f;flicker.amplitude=.16f;flicker.speed=5.2f;flicker.positionJitter=.012f;torches.Add(torch);
        }
        root.wallSegments=segments.ToArray();root.wallPanels=panels.ToArray();root.torches=torches.ToArray();root.originalWallBounds=bounds.ToArray();root.originals=originals.ToArray();root.disabledTorches=oldTorches;root.croppedTorch=torchMesh;
        var cut=Object.FindObjectOfType<CryptCameraCutaway>();root.originalVaultRibs=cut.vaultRibs;cut.vaultRibs=cut.vaultRibs.Concat(root.GetComponentsInChildren<MeshRenderer>()).Where(r=>r).ToArray();
        string after=CryptFreeAssetPass.CoreSignature();File.WriteAllText(Evidence+"/core-after.txt",after);if(before!=after)throw new Exception("Wall pass changed existing collision or interaction serialization");
        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);EditorSceneManager.SaveScene(root.gameObject.scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Evidence+"/applied.txt","Wall segments="+segments.Count+"\nWall panels="+panels.Count+"\nWall torches="+torches.Count+" (04: two replacements; 05: four perimeter mounts)\nOriginal renderer/mesh states="+originals.Count+"\nLegacy wall triangles removed="+root.removedLegacyWallTriangles+"\nShared clipped mesh variants="+meshes.Count+"\nExisting colliders, door openings, NavMesh and interactions retained.\n");
        Debug.Log("WALL TORCH PASS APPLIED: "+segments.Count+" wall segments, "+panels.Count+" panels, "+torches.Count+" B2 wall torches.");
    }
}
