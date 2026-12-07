using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using VampireHunter.Crypt;
using Object=UnityEngine.Object;

public static class CryptFreeAssetPass
{
    public const string Art="Assets/Crypt/Art/";
    public const string Prepared=Art+"Prepared/";
    public const string Evidence="Evidence/free-assets-20261206";
    const string RootName="Crypt free CC0 art pass";
    static Transform root;
    static readonly List<CryptFreeAssetSet.RendererState> originals=new List<CryptFreeAssetSet.RendererState>();
    static readonly Dictionary<Material,Material> compatible=new Dictionary<Material,Material>();
    static readonly string[] Slugs={"vault-pillar","dungeon-stone-pillar","crypt-altar-with-candles","weathered-round-top-gravestone","weathered-pointed-top-gravestone","weathered-stone-cross-gravestone"};
    [Serializable] public class ModelSpec{public string slug;public MaterialSpec[] materials;public PartSpec[] parts;}
    [Serializable] public class MaterialSpec{public string name,albedo,normal,metalrough,occlusion,emission;public float[] color,emissionColor;public float roughness,metallic;public bool doubleSided;}
    [Serializable] public class PartSpec{public string name;public int material;public float[] vertices,normals,uv,colors;public int[] triangles;}
    [MenuItem("Vampire Demo/Crypt/Apply free CC0 art pass")]
    public static void ApplyMenu(){Import();Apply();}
    public static void ApplyBatch(){try{ApplyMenu();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    public static void ApplyIfAvailable(){if(File.Exists(Prepared+"vault-pillar.prefab"))Apply();}
    static T Save<T>(T asset,string path) where T:Object
    {
        var existing=AssetDatabase.LoadAssetAtPath<T>(path);
        if(existing){EditorUtility.CopySerialized(asset,existing);Object.DestroyImmediate(asset);return existing;}
        AssetDatabase.CreateAsset(asset,path);return asset;
    }
    public static void Import()
    {
        Directory.CreateDirectory(Prepared);AssetDatabase.Refresh();
        foreach(var slug in Slugs)
        {
            string directory=Art+"ThirdParty/TevyCC0/"+slug+"/";
            var spec=JsonUtility.FromJson<ModelSpec>(File.ReadAllText(directory+"model.json"));
            var materials=spec.materials.Select((m,i)=>MakeMaterial(m,directory,slug+"_"+i)).ToArray();
            var model=new GameObject(slug);
            foreach(var part in spec.parts)
            {
                var mesh=new Mesh{name=part.name};
                if(part.vertices.Length/3>65535)mesh.indexFormat=IndexFormat.UInt32;
                mesh.vertices=Vectors(part.vertices);mesh.triangles=part.triangles;
                if(part.normals.Length>0)mesh.normals=Vectors(part.normals);else mesh.RecalculateNormals();
                mesh.uv=Enumerable.Range(0,part.uv.Length/2).Select(i=>new Vector2(part.uv[i*2],part.uv[i*2+1])).ToArray();
                if(part.colors.Length>0)mesh.colors=Enumerable.Range(0,part.colors.Length/4).Select(i=>new Color(part.colors[i*4],part.colors[i*4+1],part.colors[i*4+2],part.colors[i*4+3])).ToArray();
                mesh.RecalculateTangents();mesh.RecalculateBounds();
                mesh=Save(mesh,Prepared+slug+"_"+part.name+".asset");
                var child=new GameObject(part.name);child.transform.SetParent(model.transform,false);child.AddComponent<MeshFilter>().sharedMesh=mesh;child.AddComponent<MeshRenderer>().sharedMaterial=materials[part.material];
            }
            PrefabUtility.SaveAsPrefabAsset(model,Prepared+slug+".prefab");Object.DestroyImmediate(model);
        }
        FloorMaterial(false);FloorMaterial(true);AssetDatabase.SaveAssets();
    }
    static Vector3[] Vectors(float[] array){return Enumerable.Range(0,array.Length/3).Select(i=>new Vector3(array[i*3],array[i*3+1],array[i*3+2])).ToArray();}
    static Texture2D Texture(string path,bool linear=false,bool normal=false,bool readable=false)
    {
        if(!File.Exists(path))return null;
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        if(importer.textureType!=(normal?TextureImporterType.NormalMap:TextureImporterType.Default) || importer.sRGBTexture==linear || importer.isReadable!=readable || importer.maxTextureSize!=2048)
        {
            importer.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;importer.sRGBTexture=!linear;importer.isReadable=readable;importer.maxTextureSize=2048;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Repeat;importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    public static Material MakeMaterial(MaterialSpec spec,string directory,string name)
    {
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};
        var color=spec.color;m.SetColor("_BaseColor",new Color(color[0],color[1],color[2],color[3]));
        m.SetTexture("_BaseMap",Texture(directory+spec.albedo));
        var normal=Texture(directory+spec.normal,true,true);if(normal){m.SetTexture("_BumpMap",normal);m.EnableKeyword("_NORMALMAP");m.SetFloat("_BumpScale",.75f);}
        m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",.15f);m.SetFloat("_Cull",spec.doubleSided?0:2);
        var orm=Texture(directory+spec.metalrough,true,false,true);
        if(orm)
        {
            var pixels=orm.GetPixels32();var packed=new Texture2D(orm.width,orm.height,TextureFormat.RGBA32,false,true);var ao=new Texture2D(orm.width,orm.height,TextureFormat.RGBA32,false,true);
            packed.SetPixels32(pixels.Select(p=>new Color32(p.b,0,0,(byte)Mathf.RoundToInt((1-p.g/255f)*255))).ToArray());packed.Apply();
            ao.SetPixels32(pixels.Select(p=>new Color32(p.r,p.r,p.r,255)).ToArray());ao.Apply();
            string packedPath=Prepared+name+"_metal_smooth.png",aoPath=Prepared+name+"_ao.png";File.WriteAllBytes(packedPath,packed.EncodeToPNG());File.WriteAllBytes(aoPath,ao.EncodeToPNG());Object.DestroyImmediate(packed);Object.DestroyImmediate(ao);AssetDatabase.ImportAsset(packedPath);AssetDatabase.ImportAsset(aoPath);
            m.SetTexture("_MetallicGlossMap",Texture(packedPath,true));m.SetFloat("_Metallic",1);m.SetFloat("_Smoothness",.45f);m.EnableKeyword("_METALLICSPECGLOSSMAP");m.SetTexture("_OcclusionMap",Texture(aoPath,true));m.SetFloat("_OcclusionStrength",.65f);
        }
        return Save(m,Prepared+name+".mat");
    }
    static Material FloorMaterial(bool hall)
    {
        const string folder=Art+"ThirdParty/PolyHaven_MonasteryFloor/";
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=hall?"Monastery stone - ritual hall":"Monastery stone - crypt"};
        m.SetTexture("_BaseMap",Texture(folder+"monastery_stone_floor_diff_2k.jpg"));m.SetTexture("_BumpMap",Texture(folder+"monastery_stone_floor_nor_gl_2k.jpg",true,true));m.EnableKeyword("_NORMALMAP");m.SetFloat("_BumpScale",.65f);m.SetFloat("_Smoothness",.35f);m.SetColor("_BaseColor",hall?new Color(.78f,.75f,.70f):new Color(.70f,.74f,.77f));
        string smoothPath=Prepared+"MonasteryFloor_metal_smooth.png";
        if(!File.Exists(smoothPath))
        {
            var rough=Texture(folder+"monastery_stone_floor_rough_2k.jpg",true,false,true);var packed=new Texture2D(rough.width,rough.height,TextureFormat.RGBA32,false,true);
            packed.SetPixels32(rough.GetPixels32().Select(p=>new Color32(0,0,0,(byte)(255-p.r))).ToArray());packed.Apply();File.WriteAllBytes(smoothPath,packed.EncodeToPNG());Object.DestroyImmediate(packed);AssetDatabase.ImportAsset(smoothPath);
        }
        m.SetTexture("_MetallicGlossMap",Texture(smoothPath,true));m.EnableKeyword("_METALLICSPECGLOSSMAP");
        return Save(m,Prepared+(hall?"HallFloor.mat":"CryptFloor.mat"));
    }
    static void Remember(Renderer renderer)
    {
        if(originals.Any(s=>s.renderer==renderer))return;
        var filter=renderer.GetComponent<MeshFilter>();originals.Add(new CryptFreeAssetSet.RendererState{renderer=renderer,enabled=renderer.enabled,materials=renderer.sharedMaterials,filter=filter,mesh=filter?filter.sharedMesh:null});
    }
    static void Hide(Renderer renderer){Remember(renderer);renderer.enabled=false;}
    static void RestorePrevious()
    {
        var previous=Object.FindObjectOfType<CryptFreeAssetSet>();if(!previous)return;
        foreach(var state in previous.originals??new CryptFreeAssetSet.RendererState[0])if(state.renderer){state.renderer.enabled=state.enabled;state.renderer.sharedMaterials=state.materials;if(state.filter)state.filter.sharedMesh=state.mesh;}
        var cutaway=Object.FindObjectOfType<CryptCameraCutaway>();if(cutaway){cutaway.vaultRibs=previous.originalVaultRibs;cutaway.survivorOccluders=previous.originalSurvivorOccluders;}
        Object.DestroyImmediate(previous.gameObject);
    }
    static void Apply()
    {
        Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(CryptBuilder.ScenePath);RestorePrevious();originals.Clear();compatible.Clear();
        var before=CoreSignature();File.WriteAllText(Evidence+"/core-before.txt",before);
        root=new GameObject(RootName).transform;var inventory=root.gameObject.AddComponent<CryptFreeAssetSet>();
        var old=Object.FindObjectsOfType<Renderer>();
        var columns=new List<GameObject>();
        foreach(var column in old.Where(r=>r.name=="Gothic stone pier"))
        {
            var position=column.transform.position;position.y=0;var height=column.bounds.size.y;
            var replacement=Place(position.z>=33?"vault-pillar":"dungeon-stone-pillar",position,0,1);
            replacement.name="Imported stone column "+columns.Count;ScaleTo(replacement,new Vector3(1.10f,height,1.10f));columns.Add(replacement);
            foreach(var r in old.Where(r=>(r.name=="Gothic stone pier"||r.name=="Pier base"||r.name=="Pier moulding") && Vector2.Distance(new Vector2(r.bounds.center.x,r.bounds.center.z),new Vector2(position.x,position.z))<.35f))Hide(r);
        }
        inventory.stoneColumns=columns.ToArray();
        foreach(var r in old.Where(r=>new[]{"Chamfered altar foundation","Carved ritual altar table","Inset altar inscription","Worn altar inscription","Spent ritual candle"}.Contains(r.name)))Hide(r);
        inventory.altar=Place("crypt-altar-with-candles",new Vector3(0,.02f,52),0,1);ScaleTo(inventory.altar,new Vector3(3.8f,1.25f,1.85f));inventory.altar.name="Imported carved crypt altar";
        var graves=new List<GameObject>();
        var types=new[]{"weathered-round-top-gravestone","weathered-pointed-top-gravestone","weathered-stone-cross-gravestone"};
        var gravePositions=new[]{new Vector3(-6.35f,0,17.1f),new Vector3(-5.7f,0,24.1f),new Vector3(5.85f,0,19.1f),new Vector3(6.1f,0,25),new Vector3(-10.8f,0,39.5f),new Vector3(10.8f,0,51.8f)};
        for(int i=0;i<gravePositions.Length;i++)graves.Add(Place(types[i%3],gravePositions[i],i<4?180:i==4?90:270,i<4?.85f:1));inventory.gravestones=graves.ToArray();
        inventory.skulls=new[]{Existing("pf_skull_01",new Vector3(-6.1f,1.03f,15.8f),155,1.05f),Existing("pf_skull_02",new Vector3(5.8f,1.03f,18.2f),195,1),Existing("pf_skull_stick_01",new Vector3(-10.4f,0,49.8f),150,.78f)};
        inventory.runestones=new[]{Existing("pf_rune_01",new Vector3(-7.6f,0,22.5f),90,.72f),Existing("pf_rune_01",new Vector3(7.55f,0,25.5f),270,.62f),Existing("pf_rune_01",new Vector3(-4.7f,0,53.65f),180,.87f)};
        inventory.timbers=new[]{Existing("pf_pillar_03",new Vector3(-7.5f,0,25.3f),0,.65f),Existing("pf_pillar_04",new Vector3(6.75f,.10f,14.5f),0,.43f),Existing("pf_pillar_05",new Vector3(-7.3f,0,14.7f),0,.7f),Existing("pf_pillar_06",new Vector3(-10.4f,0,53.5f),0,.7f)};
        inventory.timbers[0].transform.Rotate(0,0,12);inventory.timbers[1].transform.Rotate(0,0,84);
        inventory.torches=new[]{Existing("pf_torch_fire_01",new Vector3(-7.5f,1.3f,19.5f),90,.72f),Existing("pf_torch_fire_01",new Vector3(7.5f,1.3f,23.5f),270,.72f),Existing("pf_torch_stick_01",new Vector3(-3.7f,0,52.8f),0,.76f),Existing("pf_torch_stick_01",new Vector3(3.7f,0,52.8f),0,.76f)};
        foreach(var torch in inventory.torches){var lamp=new GameObject("Art torch warm light").AddComponent<Light>();lamp.transform.SetParent(torch.transform,false);lamp.transform.position=torch.GetComponentsInChildren<MeshRenderer>().OrderByDescending(r=>r.bounds.max.y).First().bounds.center+Vector3.up*.3f;lamp.type=LightType.Point;lamp.color=new Color(1,.48f,.18f);lamp.intensity=1.5f;lamp.range=3.3f;lamp.shadows=LightShadows.None;}
        int floorCount=0;
        foreach(var r in old.Where(r=>(r.name=="Static stone chunk" || r.name=="Worn flagstone") && r.bounds.size.y<.2f && r.bounds.center.y<.15f))
        {
            var filter=r.GetComponent<MeshFilter>();if(!filter)continue;Remember(r);var mesh=Object.Instantiate(filter.sharedMesh);mesh.name="World scaled monastery floor "+floorCount;
            mesh.uv=mesh.vertices.Select(v=>{var p=filter.transform.TransformPoint(v);return new Vector2(p.x/1.8f,p.z/1.8f);}).ToArray();mesh.RecalculateTangents();filter.sharedMesh=Save(mesh,Prepared+"FloorChunk_"+(floorCount++)+".asset");r.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Prepared+(r.bounds.center.z>=33?"HallFloor.mat":"CryptFloor.mat"));
        }
        inventory.originals=originals.ToArray();
        var cut=Object.FindObjectOfType<CryptCameraCutaway>();inventory.originalVaultRibs=cut.vaultRibs;inventory.originalSurvivorOccluders=cut.survivorOccluders;
        cut.vaultRibs=cut.vaultRibs.Concat(root.GetComponentsInChildren<Renderer>().Where(r=>r is MeshRenderer)).ToArray();
        cut.survivorOccluders=cut.survivorOccluders.Where(r=>r && r.enabled).ToArray();
        var after=CoreSignature();File.WriteAllText(Evidence+"/core-after.txt",after);if(before!=after)throw new Exception("Art pass changed existing physical or interaction data");
        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);EditorSceneManager.SaveScene(root.gameObject.scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Evidence+"/applied.txt","Stone columns="+columns.Count+"\nAltar=1\nGravestones="+graves.Count+"\nSkulls=3\nRunestones=3\nTorches=4\nTimbers=4\nFloor chunks="+floorCount+"\nOriginal colliders, interaction transforms and NavMesh retained exactly.\n");
        Debug.Log("FREE ASSET ART PASS APPLIED: "+columns.Count+" stone columns, "+floorCount+" floor chunks.");
    }
    static GameObject Place(string slug,Vector3 position,float yaw,float scale){return InstantiatePrepared(AssetDatabase.LoadAssetAtPath<GameObject>(Prepared+slug+".prefab"),position,yaw,scale);}
    static GameObject Existing(string name,Vector3 position,float yaw,float scale)
    {
        var go=InstantiatePrepared(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Viking Village/Prefabs/Props/"+name+".prefab"),position,yaw,scale);
        foreach(var r in go.GetComponentsInChildren<Renderer>(true))
        {
            if(r is ParticleSystemRenderer){var ps=r.GetComponent<ParticleSystem>();if(r.name.IndexOf("smoke",StringComparison.OrdinalIgnoreCase)>=0){r.enabled=false;if(ps)ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);continue;}if(ps){var main=ps.main;main.maxParticles=Mathf.Min(48,main.maxParticles);}}
            r.sharedMaterials=r.sharedMaterials.Select(m=>Compatible(m,r is ParticleSystemRenderer)).ToArray();
        }
        return go;
    }
    static GameObject InstantiatePrepared(GameObject prefab,Vector3 position,float yaw,float scale)
    {
        if(!prefab)throw new Exception("Missing free art prefab");var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,root);go.transform.SetPositionAndRotation(Vector3.zero,Quaternion.Euler(0,yaw,0));go.transform.localScale=Vector3.one*scale;
        foreach(var component in go.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(component);
        foreach(var component in go.GetComponentsInChildren<MonoBehaviour>(true))Object.DestroyImmediate(component);
        foreach(var component in go.GetComponentsInChildren<Light>(true))Object.DestroyImmediate(component);
        var renderers=go.GetComponentsInChildren<MeshRenderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);go.transform.position=position-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);return go;
    }
    static void ScaleTo(GameObject go,Vector3 size)
    {
        var renderers=go.GetComponentsInChildren<MeshRenderer>();Bounds b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);var origin=new Vector3(b.center.x,b.min.y,b.center.z);go.transform.localScale=Vector3.Scale(go.transform.localScale,new Vector3(size.x/b.size.x,size.y/b.size.y,size.z/b.size.z));var next=renderers[0].bounds;foreach(var r in renderers)next.Encapsulate(r.bounds);go.transform.position+=origin-new Vector3(next.center.x,next.min.y,next.center.z);
    }
    static Material Compatible(Material source,bool particle)
    {
        if(compatible.TryGetValue(source,out var cached))return cached;
        var m=new Material(Shader.Find(particle?"Universal Render Pipeline/Particles/Unlit":"Universal Render Pipeline/Lit")){name="Crypt "+source.name};
        var so=new SerializedObject(source);var textures=so.FindProperty("m_SavedProperties.m_TexEnvs");
        for(int i=0;i<textures.arraySize;i++)
        {
            var pair=textures.GetArrayElementAtIndex(i);string property=pair.FindPropertyRelative("first").stringValue;var texture=pair.FindPropertyRelative("second.m_Texture").objectReferenceValue as Texture;
            if(!texture)continue;if(property=="_MainTex"||property=="_BaseMap")m.SetTexture("_BaseMap",texture);if(property=="_BumpMap"&&!particle){m.SetTexture("_BumpMap",texture);m.EnableKeyword("_NORMALMAP");}if(property=="_EmissionMap")m.SetTexture("_EmissionMap",texture);
        }
        m.SetColor("_BaseColor",particle?new Color(1,.74f,.43f,.6f):Color.white);if(!particle)m.SetFloat("_Smoothness",.12f);
        if(m.GetTexture("_EmissionMap")){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",new Color(1,.25f,.04f)*1.5f);}
        if(particle){m.SetFloat("_Surface",1);m.SetFloat("_Blend",2);m.SetFloat("_SrcBlend",(int)BlendMode.SrcAlpha);m.SetFloat("_DstBlend",(int)BlendMode.One);m.SetFloat("_ZWrite",0);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.renderQueue=3000;m.SetOverrideTag("RenderType","Transparent");}
        compatible[source]=Save(m,Prepared+"Existing_"+source.name+".mat");return compatible[source];
    }
    public static string CoreSignature()
    {
        var colliders=Object.FindObjectsOfType<Collider>(true).Where(c=>!c.GetComponentInParent<CryptFreeAssetSet>()).Select(c=>c.name+"|"+c.GetType().Name+"|"+c.transform.position.ToString("F5")+"|"+c.transform.rotation.ToString("F5")+"|"+c.transform.lossyScale.ToString("F5")+"|"+EditorJsonUtility.ToJson(c));
        var interactions=Object.FindObjectsOfType<DemoInteractable>(true).Select(c=>c.name+"|"+c.transform.position.ToString("F5")+"|"+EditorJsonUtility.ToJson(c));
        return string.Join("\n",colliders.Concat(interactions).OrderBy(x=>x,StringComparer.Ordinal));
    }
}
