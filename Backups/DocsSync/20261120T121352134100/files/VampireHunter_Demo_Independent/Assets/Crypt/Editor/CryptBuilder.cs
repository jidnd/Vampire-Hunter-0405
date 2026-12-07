using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.AI.Navigation;
using VampireHunter.Crypt;

public static partial class CryptBuilder
{
    public const string Root="Assets/Crypt/Generated/";
    public const string ScenePath=Root+"Crypt_04_05.unity";
    static Transform architecture,decor;
    static Material stone,stoneWarm,stoneCold,dark,trim,iron,blood,gold,mist,cloth;
    static System.Random random;
    static int groundLayer;
    [MenuItem("Vampire Demo/Crypt/Build 04 and 05")]
    public static void BuildMenu(){Build(false);}
    public static void BuildBatch(){Build(true);}
    [MenuItem("Vampire Demo/Crypt/Build Windows Playtest")]
    public static void BuildPlayerBatch()
    {
        try
        {
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=900;PlayerSettings.productName="Vampire Hunter - Crypt Prototype";
            var arguments=Environment.GetCommandLineArgs();int outputIndex=Array.IndexOf(arguments,"-crypt-player-output");
            string output=Path.GetFullPath(outputIndex>=0 && outputIndex+1<arguments.Length?arguments[outputIndex+1]:"Builds/CryptPrototype/VampireHunter_Crypt.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));
            CryptBuildProfile.Validate();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=Array.IndexOf(arguments,"-crypt-development")>=0?BuildOptions.Development:BuildOptions.None});
            Directory.CreateDirectory(CryptVerification.Evidence);File.WriteAllText(CryptVerification.Evidence+(Array.IndexOf(arguments,"-crypt-development")>=0?"/build-player-development.txt":"/build-player.txt"),report.summary.result+"\nErrors="+report.summary.totalErrors+"\nWarnings="+report.summary.totalWarnings+"\nOutput="+output);
            EditorApplication.Exit(report.summary.result==BuildResult.Succeeded?0:1);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Build(bool exit)
    {
        try
        {
            Directory.CreateDirectory(Root);
            AssetDatabase.Refresh(); random=new System.Random(405);detailMeshIndex=0;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            ConfigurePipeline();
            stone=Mat("Stone",new Color(.17f,.18f,.19f));stoneWarm=Mat("Stone warm",new Color(.192f,.181f,.162f));stoneCold=Mat("Stone cold",new Color(.152f,.172f,.188f));dark=Mat("Charcoal",new Color(.065f,.074f,.082f));trim=Mat("Worn edges",new Color(.24f,.24f,.23f));
            iron=Mat("Black iron",new Color(.07f,.075f,.08f),.6f);blood=Mat("Blood runes",new Color(.24f,.018f,.025f),0,new Color(.9f,.025f,.04f)*1.4f);
            gold=Mat("Old brass",new Color(.39f,.25f,.085f),.65f);cloth=Mat("Survivor cloth",new Color(.13f,.14f,.12f));
            var grain=new Texture2D(128,128,TextureFormat.RGB24,false);grain.name="Crypt stone grain";grain.wrapMode=TextureWrapMode.Repeat;
            for(int y=0;y<128;y++)for(int x=0;x<128;x++){float n=.65f+.25f*Mathf.PerlinNoise(x*.12f,y*.12f)+(float)random.NextDouble()*.1f;grain.SetPixel(x,y,new Color(n,n,n));}grain.Apply();Asset(grain,Root+"StoneGrain.asset");
            foreach(var material in new[]{stone,stoneWarm,stoneCold,trim,dark})material.SetTexture("_BaseMap",grain);
            blood.EnableKeyword("_EMISSION");blood.SetColor("_EmissionColor",new Color(2.3f,.025f,.045f));
            mist=new Material(Shader.Find("VampireHunter/CryptMist"));mist.color=new Color(.09f,.12f,.16f,.085f);Asset(mist,Root+"Mist.mat");
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Shared/PlayerMotion/Prefabs/Hunter_SharedPlayer.prefab");
            if(!prefab)throw new Exception("Restore the shared hunter prefab dependencies first.");
            // An inactive staging parent prevents agents registering against an unbuilt surface.
            var staging=new GameObject("Inactive actor staging");staging.SetActive(false);
            var hunter=(GameObject)PrefabUtility.InstantiatePrefab(prefab,staging.transform);
            hunter.GetComponent<NavMeshAgent>().enabled=false;
            hunter.AddComponent<DemoNavMeshActivation>();
            hunter.transform.SetParent(null);UnityEngine.Object.DestroyImmediate(staging);
            hunter.name="Hunter — Crypt chapter";hunter.transform.position=new Vector3(0,0,3);
            foreach(var oldCamera in hunter.GetComponentsInChildren<Camera>(true))UnityEngine.Object.DestroyImmediate(oldCamera.gameObject);
            // The shared prefab still carries the demo torch smoke; those detached grey puffs fight the crypt's ground mist, so only fx_smoke is removed here.
            foreach(var smoke in hunter.GetComponentsInChildren<ParticleSystem>(true))if(smoke.name=="fx_smoke")UnityEngine.Object.DestroyImmediate(smoke.gameObject);
            var movement=hunter.GetComponent<DemoMovement>();
            groundLayer=Enumerable.Range(0,32).First(i=>(movement.groundMask.value&(1<<i))!=0);
            var chapter=hunter.AddComponent<CryptChapter>();
            var pulse=new Material(Shader.Find("VampireHunter/CryptEnergy"));Asset(pulse,Root+"Pulse.mat");chapter.pulseMaterial=pulse;
            hunter.AddComponent<CryptTargetIndicator>().chapter=chapter;
            var bloodCore=new Material(Shader.Find("VampireHunter/CryptBlood"));Asset(bloodCore,Root+"BloodCore.mat");chapter.bloodCoreMaterial=bloodCore;
            foreach(var listener in hunter.GetComponentsInChildren<AudioListener>(true))UnityEngine.Object.DestroyImmediate(listener);
            architecture=new GameObject("Crypt architecture and navigation").transform;
            decor=new GameObject("Ritual detail and atmosphere").transform;
            var surface=architecture.gameObject.AddComponent<NavMeshSurface>();surface.collectObjects=CollectObjects.Children;surface.useGeometry=NavMeshCollectGeometry.PhysicsColliders;
            Floor(0,6,8,12);Floor(0,19.5f,16,15);Floor(0,30,6,6);Floor(0,44,22,22);Floor(0,58,6,6);
            // Side walls retain depth; camera-facing walls are cut down to preserve the established isometric view.
            Wall(-4.4f,6,.8f,12,4);Wall(4.4f,6,.8f,12,4);
            Wall(-8.4f,19.5f,.8f,15,4.5f);Wall(8.4f,19.5f,.8f,15,4.5f);
            Wall(-5.7f,12,4.6f,.8f,1.25f);Wall(5.7f,12,4.6f,.8f,1.25f);
            Wall(-5.7f,27,4.6f,.8f,4.5f);Wall(5.7f,27,4.6f,.8f,4.5f);
            Wall(-3.4f,30,.8f,6,4);Wall(3.4f,30,.8f,6,4);
            Wall(-11.4f,44,.8f,22,5.7f);Wall(11.4f,44,.8f,22,5.7f);
            Wall(-7.3f,33,8,.8f,1.3f);Wall(7.3f,33,8,.8f,1.3f);
            Wall(-7.3f,55,8,.8f,5.7f);Wall(7.3f,55,8,.8f,5.7f);
            Wall(-3.4f,58,.8f,6,4);Wall(3.4f,58,.8f,6,4);Wall(0,61,6,.8f,4);
            for(int z=3;z<12;z+=5){Arch(new Vector3(0,0,z),7.5f,4.7f);Torch(new Vector3(-3.45f,1.6f,z),true);}
            Arch(new Vector3(0,0,13),7,5.1f);Arch(new Vector3(0,0,27),6,5.1f);Arch(new Vector3(0,0,33),6,5.5f);Arch(new Vector3(0,0,55),6,5.5f);
            Coffin(new Vector3(-6,0,16),-18);Coffin(new Vector3(-5.8f,0,23),6);Coffin(new Vector3(6,0,18),12);Coffin(new Vector3(5.7f,0,24),-28);
            for(int z=37;z<=53;z+=8)foreach(int sign in new[]{-1,1}){Column(new Vector3(sign*8.4f,0,z),5.8f);Torch(new Vector3(sign*7.6f,1.6f,z),false);}
            var seal=Ring("Ancient blood seal",new Vector3(0,.06f,21),2.4f,blood,.045f);chapter.sealGlow=seal;
            Ring("Broken hunter seal",new Vector3(0,.065f,21),2.7f,gold,.025f);
            for(int i=0;i<8;i++){float a=i*Mathf.PI/4;var glyph=Box("Seal glyph",new Vector3(Mathf.Sin(a)*2.1f,.055f,21+Mathf.Cos(a)*2.1f),new Vector3(.09f,.025f,.5f),blood,false);glyph.transform.rotation=Quaternion.Euler(0,a*Mathf.Rad2Deg+30,0);}
            Interactable("Ancient seal — investigate",new Vector3(0,.3f,21),new Vector3(2,.4f,2),"seal",dark);
            var sealLight=LightAt(new Vector3(0,1.3f,21),new Color(.28f,.35f,.5f),1.1f,6);
            chapter.preInfectionSpawn=Marker("Checkpoint before infection",new Vector3(0,0,3));
            chapter.postInfectionSpawn=Marker("Checkpoint after infection",new Vector3(0,0,23.5f));
            chapter.preparationSpawn=Marker("Preparation entry",new Vector3(0,0,35.5f));
            Checkpoint(new Vector3(2,0,5));Checkpoint(new Vector3(1.8f,0,28));
            Interactable("Voss field notes",new Vector3(-4,1.05f,17),new Vector3(.65f,.14f,.45f),"record",gold);
            Box("Reading plinth",new Vector3(-4,.5f,17),new Vector3(.9f,1,.8f),dark,true);
            Torch(new Vector3(-4.8f,1.6f,17),true);
            Interactable("Return to library",new Vector3(0,1,1),new Vector3(2,2,.3f),"return",iron);
            Interactable("Preparation lectern",new Vector3(-2,1,35),new Vector3(.75f,1.2f,.6f),"preparation",gold);
            Interactable("Ritual threshold — begin battle",new Vector3(2,1,36),new Vector3(.55f,1.4f,.55f),"start",blood);
            var gate=Box("Arena seal — combat only",new Vector3(0,1.5f,33.4f),new Vector3(5.9f,3,.2f),iron,true);
            var obstacle=gate.AddComponent<NavMeshObstacle>();obstacle.carving=true;obstacle.shape=NavMeshObstacleShape.Box;obstacle.size=Vector3.one;
            chapter.arenaGate=gate;gate.SetActive(false);
            Ring("Ritual outer ring",new Vector3(0,.04f,45),5.6f,blood,.025f);Ring("Ritual inner ring",new Vector3(0,.05f,45),4.3f,blood,.018f);
            for(int i=0;i<6;i++){float a=i*Mathf.PI/3;var p=new Vector3(Mathf.Cos(a)*5.5f,.07f,45+Mathf.Sin(a)*5.5f);Box("Ritual brass marker",p,new Vector3(.2f,.04f,.7f),gold,false).transform.rotation=Quaternion.Euler(0,-a*Mathf.Rad2Deg,0);}
            // Altar is behind the fight, with enough clear approach space for click interaction.
            Box("Ritual altar base",new Vector3(0,.23f,52),new Vector3(4.1f,.46f,2.1f),dark,true);
            Box("Ritual altar slab",new Vector3(0,.72f,52),new Vector3(3.5f,.55f,1.55f),stone,true);
            chapter.fragmentObject=Interactable("Antidote fragment",new Vector3(0,1.35f,51.6f),new Vector3(.24f,.45f,.24f),"fragment",gold);
            LightAt(new Vector3(0,2,52),new Color(.7f,.36f,.16f),2,6);
            chapter.essencePoint=Marker("Guardian essence",new Vector3(0,0,45));
            var essence=GameObject.CreatePrimitive(PrimitiveType.Sphere);essence.name="Unconsumed guardian essence";essence.transform.position=new Vector3(0,.65f,45);essence.transform.localScale=Vector3.one*.28f;essence.GetComponent<Collider>().isTrigger=true;var essenceInteraction=essence.AddComponent<DemoInteractable>();essenceInteraction.clueId="crypt_guardian_essence";essenceInteraction.evidenceText="Hold E to absorb the guardian's essence.";essenceInteraction.range=2;essence.GetComponent<Renderer>().sharedMaterial=Mat("Essence glow",new Color(.3f,.45f,.48f),0,new Color(.4f,.8f,1)*2);chapter.essenceVisual=essence;essence.SetActive(false);
            BuildSurvivor(new Vector3(9,0,49));
            Interactable("Passage to the chapel",new Vector3(0,1,59),new Vector3(1.5f,2,.25f),"exit",gold);
            for(int i=0;i<40;i++)
            {
                float x=(i%2==0?-1:1)*(5.4f+(float)random.NextDouble()*4.2f),z=34+(float)random.NextDouble()*20;
                // Ragged shards of varied height replace the earlier flat slabs, so the broken hall reads as rubble rather than cut boxes.
                var rubble=Box("Broken masonry",new Vector3(x,.06f+(float)random.NextDouble()*.16f,z),new Vector3(.14f+(float)random.NextDouble()*.55f,.08f+(float)random.NextDouble()*.3f,.14f+(float)random.NextDouble()*.5f),random.Next(6)==0?trim:stone,false);
                rubble.transform.rotation=Quaternion.Euler((float)random.NextDouble()*16f-8f,(float)random.Next(180),(float)random.NextDouble()*16f-8f);
                if(random.Next(4)==0)
                {
                    var chip=Box("Broken masonry",rubble.transform.position+rubble.transform.right*.22f+Vector3.up*.04f,new Vector3(.09f+(float)random.NextDouble()*.16f,.06f+(float)random.NextDouble()*.1f,.09f+(float)random.NextDouble()*.16f),stone,false);
                    chip.transform.rotation=Quaternion.Euler((float)random.NextDouble()*30f-15f,(float)random.Next(180),(float)random.NextDouble()*30f-15f);
                }
            }
            BuildExperienceWorld(chapter,sealLight);
            surface.BuildNavMesh();
            Asset(surface.navMeshData,Root+"Crypt_NavMesh.asset");
            var guardian=BuildGuardian(prefab,chapter);chapter.elite=guardian;
            var camera=new GameObject("Crypt camera").AddComponent<Camera>();camera.tag="MainCamera";camera.fieldOfView=47;camera.nearClipPlane=.1f;camera.farClipPlane=90;
            camera.backgroundColor=new Color(.015f,.02f,.028f);camera.clearFlags=CameraClearFlags.SolidColor;camera.allowHDR=true;
            camera.gameObject.AddComponent<AudioListener>();var follow=camera.gameObject.AddComponent<DemoCamera>();follow.target=hunter.transform;follow.offset=new Vector3(0,10,-11);
            camera.gameObject.AddComponent<CryptCameraFeedback>();
            camera.gameObject.AddComponent<DemoPresentation>();
            camera.gameObject.AddComponent<CryptCinematics>().chapter=chapter;
            var cutaway=camera.gameObject.AddComponent<CryptCameraCutaway>();cutaway.target=hunter.transform;cutaway.vaultRibs=decor.GetComponentsInChildren<Renderer>().Where(r=>r.name=="Pointed vault rib").ToArray();
            cutaway.survivorOccluders=decor.GetComponentsInChildren<Renderer>().Concat(architecture.GetComponentsInChildren<Renderer>()).Where(r=>(r.name=="Pier base" || r.name=="Gothic stone pier" || r.name=="Pier moulding" || r.name=="Iron prison bar") && Vector3.Distance(r.bounds.center,new Vector3(9,1,49))<8).ToArray();
            movement.viewCamera=camera;hunter.GetComponent<SharedPlayerChapterBinding>().chapterCamera=camera;
            var sun=new GameObject("Cold vaulted light").AddComponent<Light>();sun.type=LightType.Directional;sun.color=new Color(.40f,.50f,.67f);sun.intensity=.78f;sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(50,-35,0);
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.155f,.17f,.195f);
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Exponential;RenderSettings.fogColor=new Color(.045f,.06f,.08f);RenderSettings.fogDensity=.018f;
            for(int z=8;z<56;z+=9)
            {
                var fog=GameObject.CreatePrimitive(PrimitiveType.Quad);fog.name="Low drifting crypt mist";fog.transform.SetParent(decor);fog.transform.position=new Vector3(0,.07f,z);fog.transform.rotation=Quaternion.Euler(90,random.Next(-7,8),0);fog.transform.localScale=new Vector3(z>33?24:17,7,1);UnityEngine.Object.DestroyImmediate(fog.GetComponent<Collider>());fog.GetComponent<Renderer>().sharedMaterial=mist;
            }
            var volume=new GameObject("Crypt post-processing").AddComponent<Volume>();volume.isGlobal=true;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();var bloom=profile.Add<Bloom>(true);bloom.intensity.Override(.25f);bloom.threshold.Override(1.2f);
            var vignette=profile.Add<Vignette>(true);vignette.intensity.Override(.16f);var tone=profile.Add<Tonemapping>(true);tone.mode.Override(TonemappingMode.ACES);
            Asset(profile,Root+"CryptVolume.asset");
            // VolumeProfile.Add creates transient objects; persist them as sub-assets for scene reloads and player builds.
            foreach(var component in profile.components)AssetDatabase.AddObjectToAsset(component,profile);
            EditorUtility.SetDirty(profile);
            volume.sharedProfile=profile;camera.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            CombineStoneChunks();
            EditorSceneManager.SaveScene(scene,ScenePath);
            CryptBuildProfile.Configure();
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory(CryptVerification.Evidence);
            File.WriteAllText(CryptVerification.Evidence+"/setup.txt","Built "+ScenePath+"\nUnity "+Application.unityVersion+"\nExperience v2: blood sight return loop, authored warden silhouette, interruptible ritual pulse.\n");
            Debug.Log("CRYPT BUILD PASS");if(exit)EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);if(exit)EditorApplication.Exit(1);else throw;}
    }
    static void ConfigurePipeline()
    {
        bool useCryptPipeline=Application.dataPath.Replace('\\','/').Contains("/Validation/Crypt/") || GraphicsSettings.currentRenderPipeline==null;
        // Release the old active pipeline before replacing its renderer asset.
        if(useCryptPipeline){QualitySettings.renderPipeline=null;GraphicsSettings.defaultRenderPipeline=null;}
        var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();renderer.name="CryptRenderer";Asset(renderer,Root+"CryptRenderer.asset");
        var pipeline=UniversalRenderPipelineAsset.Create(renderer);pipeline.name="CryptURP";pipeline.shadowDistance=28;pipeline.renderScale=1;pipeline.msaaSampleCount=2;
        Asset(pipeline,Root+"CryptURP.asset");
        if(useCryptPipeline)
        {GraphicsSettings.defaultRenderPipeline=pipeline;QualitySettings.renderPipeline=pipeline;}
    }
    static void Asset(UnityEngine.Object value,string path)
    {
        var existing=AssetDatabase.LoadMainAssetAtPath(path);
        if(existing)AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(value,path);
    }
    static Material Mat(string name,Color color,float metallic=0,Color emission=default(Color))
    {
        string path=Root+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(material,path);}
        material.color=color;material.SetFloat("_Metallic",metallic);material.SetFloat("_Smoothness",.25f);
        if(emission.maxColorComponent>0){material.EnableKeyword("_EMISSION");material.SetColor("_EmissionColor",emission);}
        return material;
    }
    static GameObject Box(string name,Vector3 position,Vector3 size,Material material,bool collider)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(collider?architecture:decor);go.transform.position=position;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;
        if(!collider)UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());return go;
    }
    static void Floor(float x,float z,float width,float length)
    {
        var floor=Box("Walkable stone foundation",new Vector3(x,-.2f,z),new Vector3(width,.4f,length),dark,true);floor.layer=groundLayer;
        int rowIndex=0;
        for(float row=z-length/2+.5f;row<z+length/2;row+=1,rowIndex++)
        {
            // Running bond plus per-tile size and yaw jitter breaks the uniform grid without moving the walkable surface.
            float rowOffset=(rowIndex&1)==1?.5f:0f;
            for(float col=x-width/2+.5f+rowOffset;col<x+width/2;col+=1)
            {
                if(random.Next(24)==0)continue;
                float tileWidth=.82f+(float)random.NextDouble()*.22f;
                float tileDepth=.84f+(float)random.NextDouble()*.2f;
                float tileHeight=.03f+(float)random.NextDouble()*.04f;
                Material material=random.Next(37)==0?trim:random.Next(11)==0?stoneWarm:random.Next(13)==0?stoneCold:stone;
                var tile=Box("Worn flagstone",new Vector3(col+(float)random.NextDouble()*.06f-.03f,.006f+(float)random.NextDouble()*.02f,row+(float)random.NextDouble()*.06f-.03f),new Vector3(tileWidth,tileHeight,tileDepth),material,false);
                tile.transform.rotation=Quaternion.Euler((float)random.NextDouble()*.8f-.4f,(float)random.Next(-9,10),(float)random.NextDouble()*.8f-.4f);
                // A hairline dark seam on top reads as a cracked flagstone; the shared name lets it fold into the static stone chunks.
                if(random.Next(8)==0)
                {
                    var crack=Box("Worn flagstone",tile.transform.position+tile.transform.up*(tileHeight*.5f+.002f),new Vector3(.012f,.004f,tileDepth*(.45f+(float)random.NextDouble()*.4f)),dark,false);
                    crack.transform.rotation=tile.transform.rotation*Quaternion.Euler(0,(float)random.Next(-20,21),(float)random.NextDouble()*1.6f-.8f);
                    crack.transform.position+=tile.transform.right*((float)random.NextDouble()*.2f-.1f);
                }
            }
        }
    }
    static void Wall(float x,float z,float width,float length,float height)
    {
        Box("Crypt wall",new Vector3(x,height/2,z),new Vector3(width,height,length),dark,true);
        bool horizontal=width>length;
        for(float y=.4f;y<height;y+=.85f)
        for(float s=0;s<(horizontal?width:length);s+=1.55f)
        {
            var center=new Vector3(x,y,z);if(horizontal)center.x=x-width/2+s+.75f;else center.z=z-length/2+s+.75f;
            Box("Stone wall course",center,new Vector3(horizontal?Mathf.Min(1.5f,width-s):width+.08f,.79f,horizontal?length+.08f:Mathf.Min(1.5f,length-s)),random.Next(5)==0?trim:stone,false);
        }
    }
    static void Column(Vector3 p,float height)
    {
        Box("Pier base",p+Vector3.up*.18f,new Vector3(1.4f,.36f,1.4f),trim,true);
        Box("Gothic stone pier",p+Vector3.up*(height/2),new Vector3(.85f,height,.85f),dark,true);
        for(int i=0;i<4;i++)Box("Pier moulding",p+Vector3.up*(height*i/3),new Vector3(1.05f,.18f,1.05f),trim,false);
    }
    static void Arch(Vector3 p,float width,float height)
    {
        foreach(int sign in new[]{-1,1})
        {
            Column(p+Vector3.right*sign*width/2,height*.72f);
            for(int i=0;i<5;i++)
            {
                float t=(i+.5f)/5;
                var rib=Box("Pointed vault rib",p+new Vector3(sign*width/2*(1-t),height*.72f+height*.28f*t,0),new Vector3(width/9,.3f,.55f),trim,false);
                rib.transform.rotation=Quaternion.Euler(0,0,sign*-Mathf.Atan2(height*.28f,width/2)*Mathf.Rad2Deg);
            }
        }
    }
    static void Coffin(Vector3 p,float angle)
    {
        var rotation=Quaternion.Euler(0,angle,0);
        var baseGo=Box("Ancient stone sarcophagus",p+Vector3.up*.4f,new Vector3(1.2f,.8f,2.6f),dark,true);baseGo.transform.rotation=rotation;baseGo.GetComponent<Renderer>().enabled=false;
        CarvedBlock("Carved sarcophagus body",p+Vector3.up*.4f,new Vector3(1.23f,.8f,2.6f),dark,angle);
        CarvedBlock("Chamfered sarcophagus lid",p+Vector3.up*.89f,new Vector3(1.38f,.23f,2.78f),stone,angle);
        CoffinMark(p,rotation,new Vector3(0,1.012f,0),new Vector3(.065f,.012f,1.22f),gold,"Faded hunter cross");
        CoffinMark(p,rotation,new Vector3(0,1.018f,.24f),new Vector3(.58f,.012f,.065f),gold,"Faded hunter crossbar");
        for(int i=0;i<3;i++)CoffinMark(p,rotation,new Vector3(-.15f+i*.14f,1.013f,-.77f),new Vector3(.05f,.012f,.19f+(i%2)*.07f),trim,"Eroded burial inscription");
        foreach(int side in new[]{-1,1})foreach(float z in new[]{-.72f,.72f})
        {var handle=Ring("Sarcophagus iron handle",p+rotation*new Vector3(side*.625f,.46f,z),.09f,iron,.025f);handle.transform.rotation=rotation*Quaternion.Euler(0,0,90);}
    }
    static Transform Marker(string name,Vector3 point){var go=new GameObject(name);go.transform.position=point;return go.transform;}
    static void Checkpoint(Vector3 p){Interactable("Hunter checkpoint",p+Vector3.up*.5f,new Vector3(.6f,1,.6f),"checkpoint",gold);LightAt(p+Vector3.up*1.5f,new Color(1,.55f,.25f),1.3f,5);}
    static GameObject Interactable(string name,Vector3 p,Vector3 size,string action,Material material)
    {
        var go=Box(name,p,size,material,true);go.GetComponent<Collider>().isTrigger=true;
        var interaction=go.AddComponent<DemoInteractable>();interaction.clueId="crypt_"+action;interaction.range=2.8f;interaction.evidenceText=name;
        go.AddComponent<CryptInteractable>().action=action;return go;
    }
    static void Torch(Vector3 p,bool wall)
    {
        Box("Iron torch bracket",p+Vector3.down*.3f,new Vector3(.1f,.65f,.1f),iron,false);
        var flame=GameObject.CreatePrimitive(PrimitiveType.Sphere);flame.name="Warm crypt flame";flame.transform.SetParent(decor);flame.transform.position=p;flame.transform.localScale=new Vector3(.12f,.32f,.12f);UnityEngine.Object.DestroyImmediate(flame.GetComponent<Collider>());
        flame.GetComponent<Renderer>().sharedMaterial=Mat("Ember",new Color(.9f,.32f,.06f),0,new Color(3,1,.1f));
        LightAt(p,new Color(1,.48f,.21f),wall?3:2.5f,7);
    }
    static Light LightAt(Vector3 p,Color color,float intensity,float range){var light=new GameObject("Local atmospheric light").AddComponent<Light>();light.transform.SetParent(decor);light.transform.position=p;light.color=color;light.intensity=intensity;light.range=range;return light;}
    static GameObject Ring(string name,Vector3 p,float radius,Material material,float width)
    {
        var go=new GameObject(name);go.transform.SetParent(decor);go.transform.position=p;var line=go.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=96;line.widthMultiplier=width;line.sharedMaterial=material;
        for(int i=0;i<96;i++){float a=i*Mathf.PI*2/96;line.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,0,Mathf.Sin(a)*radius));}return go;
    }
    static CryptElite BuildGuardian(GameObject prefab,CryptChapter chapter)
    {
        var go=new GameObject("Guardian");
        var visual=UnityEngine.Object.Instantiate(prefab.GetComponentInChildren<Animator>().gameObject,go.transform);
        go.name="Ritual guardian — armored prototype";go.transform.position=new Vector3(0,0,45);go.transform.localScale*=1.15f;
        foreach(var behavior in go.GetComponentsInChildren<MonoBehaviour>(true).Reverse())if(behavior)UnityEngine.Object.DestroyImmediate(behavior);
        foreach(var light in go.GetComponentsInChildren<Light>(true))if(light)UnityEngine.Object.DestroyImmediate(light.gameObject);
        foreach(var particle in go.GetComponentsInChildren<ParticleSystem>(true))if(particle)UnityEngine.Object.DestroyImmediate(particle.gameObject);
        foreach(var listener in go.GetComponentsInChildren<AudioListener>(true))if(listener)UnityEngine.Object.DestroyImmediate(listener);
        var capsule=go.AddComponent<CapsuleCollider>();capsule.center=Vector3.up;capsule.height=2;capsule.radius=.4f;
        var agent=go.AddComponent<NavMeshAgent>();agent.radius=.4f;agent.height=2;agent.stoppingDistance=1.8f;
        agent.enabled=false;go.AddComponent<DemoNavMeshActivation>();
        var body=go.AddComponent<DemoEnemy>();body.maxHealth=120;
        var elite=go.AddComponent<CryptElite>();elite.chapter=chapter;elite.animator=go.GetComponentInChildren<Animator>();
        if(elite.animator)elite.animator.SetLayerWeight(1,0);
        var shell=GameObject.CreatePrimitive(PrimitiveType.Sphere);shell.name="Blood shield";shell.transform.SetParent(go.transform,false);shell.transform.localPosition=Vector3.up; shell.transform.localScale=new Vector3(2,2.4f,2);
        UnityEngine.Object.DestroyImmediate(shell.GetComponent<Collider>());
        var material=Mat("Blood shield",new Color(.28f,.015f,.035f,.18f),.1f,new Color(.4f,.01f,.02f));material.SetFloat("_Surface",1);material.SetFloat("_SrcBlend",5);material.SetFloat("_DstBlend",10);material.SetFloat("_ZWrite",0);material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.renderQueue=3000;
        shell.GetComponent<Renderer>().sharedMaterial=material;elite.shield=shell;DressGuardian(elite,visual);return elite;
    }
    static void BuildSurvivor(Vector3 p)
    {
        var interaction=Interactable("Surviving villager",p+Vector3.up*.65f,new Vector3(.55f,1.3f,.55f),"survivor",cloth);interaction.GetComponent<Renderer>().enabled=false;
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Demo/Characters/NPC/Villager/NPC_Villager_Gesture.prefab");
        if(prefab)
        {
            var staging=new GameObject("Inactive survivor staging");staging.SetActive(false);
            var npc=(GameObject)PrefabUtility.InstantiatePrefab(prefab,staging.transform);npc.name="Survivor — original villager";npc.transform.position=p;npc.transform.rotation=Quaternion.Euler(0,-100,0);
            foreach(var agent in npc.GetComponentsInChildren<NavMeshAgent>(true))agent.enabled=false;
            foreach(var behavior in npc.GetComponentsInChildren<MonoBehaviour>(true))if(behavior)behavior.enabled=false;
            foreach(var collider in npc.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            npc.AddComponent<CryptSurvivorPose>().animator=npc.GetComponentInChildren<Animator>();
            npc.transform.SetParent(null);UnityEngine.Object.DestroyImmediate(staging);
        }
        for(int i=0;i<5;i++)Box("Iron prison bar",p+new Vector3(-1+i*.5f,1,-1),new Vector3(.035f,2.1f,.035f),iron,false);
        LightAt(p+new Vector3(-1,2,-1),new Color(.85f,.57f,.32f),2.4f,5);
    }
}
