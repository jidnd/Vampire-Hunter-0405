using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public static partial class CryptBuilder
{
    static Material veins,veinBranches,veinCrack,wet,wardenIron,wardenEdge;
    static int veinIndex;
    static Mesh spire;
    static void BuildExperienceWorld(CryptChapter chapter,Light sealLight)
    {
        veinIndex=0;
        veins=new Material(Shader.Find("VampireHunter/CryptVein"));veins.SetColor("_BaseColor",new Color(2.2f,.05f,.06f,.95f));veins.SetColor("_PulseColor",new Color(3.5f,.42f,.14f,1f));Asset(veins,Root+"RevealedVeins.mat");
        veinBranches=new Material(veins);veinBranches.SetColor("_BaseColor",new Color(1.35f,.03f,.04f,.78f));veinBranches.SetColor("_PulseColor",new Color(2.4f,.18f,.08f,1f));Asset(veinBranches,Root+"VeinBranches.mat");
        veinCrack=new Material(Shader.Find("VampireHunter/CryptBlood"));veinCrack.SetColor("_BaseColor",new Color(.18f,.015f,.035f,.82f));Asset(veinCrack,Root+"BloodInStoneCracks.mat");
        wet=Mat("Still water",new Color(.03f,.045f,.09f),.48f);wet.SetFloat("_Smoothness",.96f);
        spire=SpireMesh();Asset(spire,Root+"RitualSpire.asset");
        var seal=GameObject.Find("Ancient seal — investigate");if(seal)seal.GetComponent<Renderer>().enabled=false;
        var plinth=GameObject.CreatePrimitive(PrimitiveType.Cylinder);plinth.name="Carved circular blood-seal plinth";plinth.transform.SetParent(architecture);plinth.transform.position=new Vector3(0,.18f,21);plinth.transform.localScale=new Vector3(2.3f,.18f,2.3f);plinth.GetComponent<Renderer>().sharedMaterial=stone;
        // A scaled primitive CapsuleCollider stays tall even when its visible cylinder is flat.
        // Use the real stone geometry for collision and forward clicks on the stone to its seal.
        UnityEngine.Object.DestroyImmediate(plinth.GetComponent<Collider>());
        plinth.AddComponent<MeshCollider>().sharedMesh=plinth.GetComponent<MeshFilter>().sharedMesh;
        var sealTarget=seal.GetComponent<DemoInteractable>();plinth.AddComponent<CryptClickTarget>().target=sealTarget;
        SealClickSurface("Ancient blood seal click surface",new Vector3(0,.37f,21),2.6f,sealTarget,decor);
        Ring("Seal inlaid brass",new Vector3(0,.37f,21),1.02f,gold,.035f);
        // Fallen stones bend the route without introducing a maze or an unreachable clue.
        var collapsed=Box("Collapsed burial pier",new Vector3(0,.45f,9),new Vector3(3.1f,.9f,1.7f),dark,true);collapsed.transform.rotation=Quaternion.Euler(0,-12,0);
        for(int i=0;i<9;i++){var fragment=Box("Scattered vault fragment",new Vector3(-1+(float)random.NextDouble()*2,.08f+(float)random.NextDouble()*.18f,7.5f+(float)random.NextDouble()*3),new Vector3(.14f+(float)random.NextDouble()*.36f,.1f+(float)random.NextDouble()*.22f,.16f+(float)random.NextDouble()*.34f),stone,false);fragment.transform.rotation=Quaternion.Euler((float)random.NextDouble()*24f-12f,random.Next(180),(float)random.NextDouble()*24f-12f);}
        Interactable("Torn hunter cloth",new Vector3(-2.7f,.19f,8),new Vector3(.7f,.09f,.45f),"cloth",cloth);
        var chain=Interactable("Empty prisoner chains",new Vector3(5.4f,.28f,16.2f),new Vector3(1,.2f,.7f),"chains",iron);
        for(int i=0;i<6;i++)Ring("Abandoned chain link",new Vector3(5.1f+i*.18f,.2f,16.2f),.12f,iron,.035f);
        var lid=Box("Displaced sarcophagus lid",new Vector3(-6.65f,.48f,23.2f),new Vector3(.22f,1.15f,2.6f),stone,false);lid.transform.rotation=Quaternion.Euler(0,6,18);
        foreach(var p in new[]{new Vector3(-2,.06f,5),new Vector3(3,.06f,18),new Vector3(-6,.06f,39),new Vector3(6,.06f,51)})
        {var pool=Box("Cold standing water",p,new Vector3(2.3f,.014f,1.3f),wet,false);pool.transform.rotation=Quaternion.Euler(0,random.Next(-35,35),0);}
        Column(new Vector3(-4.8f,0,41),2.8f);Column(new Vector3(5.3f,0,47.5f),3.3f);
        LightAt(new Vector3(-6,3.6f,19),new Color(.27f,.39f,.58f),2.2f,9);
        LightAt(new Vector3(4,3,46),new Color(.3f,.41f,.58f),1.5f,10);
        // A visible sealed threshold makes the infection-return loop spatially legible.
        var gate=new GameObject("Blood-sealed northern passage");gate.transform.SetParent(architecture);gate.transform.position=new Vector3(0,1.4f,27);
        gate.AddComponent<BoxCollider>().size=new Vector3(5.8f,2.8f,.28f);
        var obstacle=gate.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;obstacle.size=new Vector3(5.8f,2.8f,.28f);obstacle.carving=true;
        var gateBars = new Transform[9];
        for (int i = 0; i < gateBars.Length; i++)
        {
            var bar = Box("Ancient gate bar", new Vector3(-2.6f + i * .65f, 1.4f, 27), new Vector3(.065f, 2.8f, .065f), iron, false);
            bar.transform.SetParent(gate.transform, true);
            gateBars[i] = bar.transform;
        }
        chapter.echoGate=gate;gate.SetActive(false);
        var sight=new GameObject("Blood sight — invisible before infection");sight.transform.SetParent(decor);
        var innerSeal=Ring("Blood inside the carved seal",new Vector3(0,.38f,21),.72f,veins,.055f);innerSeal.transform.SetParent(sight.transform,true);
        var points=new[]{new Vector3(0,.39f,21),new Vector3(-1.2f,.065f,21),new Vector3(-2,.065f,21),new Vector3(-2,.065f,18),new Vector3(0,.065f,18),new Vector3(0,.065f,16),new Vector3(-2,.065f,16),new Vector3(-2,.065f,13),new Vector3(-3,.065f,13),new Vector3(-3,.065f,10),new Vector3(-2.4f,.16f,10)};
        Vein("Veins toward the forgotten seal",sight.transform,points,.044f);
        Vein("Veins inside the left burial wall",sight.transform,new[]{new Vector3(-2,.065f,18),new Vector3(-5,.065f,18),new Vector3(-5,.065f,19),new Vector3(-7.96f,.065f,19),new Vector3(-7.96f,.9f,19),new Vector3(-7.96f,1.7f,19.1f)},.026f,true);
        Vein("Veins inside the right burial wall",sight.transform,new[]{new Vector3(0,.39f,21),new Vector3(1.2f,.065f,21),new Vector3(4,.065f,21),new Vector3(4,.065f,23),new Vector3(7.96f,.065f,23),new Vector3(7.96f,1.6f,23.1f)},.024f,true);
        foreach(var root in new[]{new Vector3(-2,.065f,14),new Vector3(0,.065f,17),new Vector3(-2,.065f,19),new Vector3(-3,.065f,11)})
        {
            Vein("Branch of awakened blood",sight.transform,new[]{root,root+new Vector3(-.2f,0,.14f),root+new Vector3(-.8f,0,.16f),root+Vector3.left,root+Vector3.left+Vector3.forward*.6f},.022f,true);
            Vein("Hairline blood fissure",sight.transform,new[]{root+new Vector3(-.8f,0,.16f),root+new Vector3(-1.14f,0,-.05f),root+new Vector3(-1.3f,0,-.33f)},.014f,true);
        }
        var echo=Interactable("Forgotten hunter seal — attune",new Vector3(-2.4f,.3f,10),new Vector3(.75f,.5f,.75f),"echo",blood);
        echo.GetComponent<Renderer>().enabled=false;
        var sigil=CarvedBlock("Forgotten hunter sigil stone",new Vector3(-2.4f,.13f,10),new Vector3(1.1f,.2f,1.1f),stone,-14);sigil.transform.SetParent(sight.transform,true);
        var stem=Box("Old seal silver cross",new Vector3(-2.4f,.238f,10),new Vector3(.055f,.012f,.6f),gold,false);stem.transform.rotation=Quaternion.Euler(0,-14,0);stem.transform.SetParent(sight.transform,true);
        var sigilCrossbar=Box("Old seal silver crossbar",new Vector3(-2.425f,.24f,10.1f),new Vector3(.38f,.012f,.055f),gold,false);sigilCrossbar.transform.rotation=Quaternion.Euler(0,-14,0);sigilCrossbar.transform.SetParent(sight.transform,true);
        var echoRing=Ring("Awakened old seal",new Vector3(-2.4f,.16f,10),.9f,veins,.07f);echoRing.transform.SetParent(sight.transform,true);
        SealClickSurface("Old hunter seal click surface",new Vector3(-2.4f,.2f,10),.95f,echo.GetComponent<DemoInteractable>(),decor);
        var perception=chapter.gameObject.AddComponent<CryptPerception>();perception.chapter=chapter;perception.bloodSight=sight;perception.echoInteractable=echo;perception.sealLight=sealLight;chapter.perception=perception;
        var guidance=chapter.gameObject.AddComponent<CryptGuidance>();guidance.chapter=chapter;guidance.route=points;guidance.pulseMaterial=veins;guidance.destination=echo.transform;
        chapter.gameObject.AddComponent<CryptInfectionPerformance>();
        sight.SetActive(false);echo.SetActive(false);chapter.gameObject.AddComponent<CryptSoundscape>();
        // The one arena mechanic: a telegraphed ground pulse, interruptible at its source.
        var source=new GameObject("Ritual pulse source");source.transform.SetParent(decor);source.transform.position=new Vector3(0,0,48.8f);
        // A short three-shard cluster reads as a blood conduit; the earlier single 2.2m needle looked like an unexplained red spike.
        var crystal=Spike("Living blood conduit",source.transform,new Vector3(0,.2f,0),new Vector3(.5f,1.1f,.5f),veins);crystal.transform.rotation=Quaternion.Euler(3,0,-5);
        Spike("Blood conduit shard",source.transform,new Vector3(-.3f,.12f,.08f),new Vector3(.19f,.5f,.19f),veins).transform.rotation=Quaternion.Euler(-7,24,-14);
        Spike("Blood conduit shard",source.transform,new Vector3(.28f,.1f,-.06f),new Vector3(.16f,.4f,.16f),veins).transform.rotation=Quaternion.Euler(6,-18,12);
        var supplyRing=Ring("Ritual supply well",new Vector3(0,.16f,48.8f),.8f,veins,.06f);supplyRing.transform.SetParent(source.transform,true);
        Vein("Guardian power line",source.transform,new[]{new Vector3(0,.15f,48.8f),new Vector3(-1,.15f,47.7f),new Vector3(0,.15f,46),new Vector3(0,.15f,45)},.05f);
        LightAt(new Vector3(0,1.7f,48.8f),new Color(1f,.07f,.18f),3.8f,8.5f).transform.SetParent(source.transform,true);
        var ritual=source.AddComponent<CryptRitualPulse>();ritual.chapter=chapter;chapter.ritual=ritual;
        BuildSetPieces(chapter, gateBars, points);
        // Recognizable village belongings carry the investigation into the ritual chamber.
        for(int i=0;i<5;i++){var belongings=Box("Discarded villagers' belongings",new Vector3(7.1f+i*.27f,.18f,50+i*.35f),new Vector3(.3f,.2f,.22f),i%2==0?cloth:iron,false);belongings.transform.rotation=Quaternion.Euler(0,i*37,10);}
        PolishAltarAndBelongings(chapter);
    }
    static void SealClickSurface(string name,Vector3 point,float radius,DemoInteractable target,Transform parent)
    {
        var surface=GameObject.CreatePrimitive(PrimitiveType.Cylinder);surface.name=name;surface.layer=2;surface.transform.SetParent(parent);surface.transform.position=point;surface.transform.localScale=new Vector3(radius*2,.08f,radius*2);
        UnityEngine.Object.DestroyImmediate(surface.GetComponent<Collider>());surface.GetComponent<Renderer>().enabled=false;
        var collider=surface.AddComponent<MeshCollider>();collider.sharedMesh=surface.GetComponent<MeshFilter>().sharedMesh;collider.convex=true;collider.isTrigger=true;
        surface.AddComponent<CryptClickTarget>().target=target;
    }
    static void Vein(string name,Transform parent,Vector3[] points,float width,bool branch=false)
    {
        // Round grout corners locally; retain the route and let fine fractures enter broken stone edges.
        var knots=new System.Collections.Generic.List<Vector3>{points[0]};
        for(int i=1;i<points.Length-1;i++)
        {
            Vector3 before=Vector3.MoveTowards(points[i],points[i-1],Mathf.Min(.18f,Vector3.Distance(points[i],points[i-1])*.3f));
            Vector3 after=Vector3.MoveTowards(points[i],points[i+1],Mathf.Min(.18f,Vector3.Distance(points[i],points[i+1])*.3f));
            knots.Add(before);
            for(int j=1;j<=5;j++){float t=j/5f;knots.Add((1-t)*(1-t)*before+2*(1-t)*t*points[i]+t*t*after);}
        }
        knots.Add(points[points.Length-1]);
        var path=new System.Collections.Generic.List<Vector3>();
        for(int segment=0;segment<knots.Count-1;segment++)
        {
            var direction=knots[segment+1]-knots[segment];int steps=Mathf.Max(1,Mathf.CeilToInt(direction.magnitude/.11f));
            var side=Vector3.Cross(direction.normalized,Vector3.up);if(side.sqrMagnitude<.01f)side=Vector3.forward;
            for(int i=0;i<steps;i++){float t=i/(float)steps;var p=Vector3.Lerp(knots[segment],knots[segment+1],t);path.Add(p+side*Mathf.Sin(t*Mathf.PI)*Mathf.Sin(p.z*14+p.x*19)*.016f);}
        }
        path.Add(points[points.Length-1]);
        var go=new GameObject(name);go.transform.SetParent(parent,false);
        var core=VeinRibbon(path,go.transform,width,branch,false);Asset(core,Root+"Vein_"+veinIndex+".asset");
        go.AddComponent<MeshFilter>().sharedMesh=core;go.AddComponent<MeshRenderer>().sharedMaterial=branch?veinBranches:veins;
        var crack=new GameObject("Blood-dark fissure");crack.transform.SetParent(go.transform,false);
        var backing=VeinRibbon(path,go.transform,width*3.2f,branch,true);Asset(backing,Root+"VeinCrack_"+veinIndex+".asset");veinIndex++;
        crack.AddComponent<MeshFilter>().sharedMesh=backing;crack.AddComponent<MeshRenderer>().sharedMaterial=veinCrack;
    }
    static Mesh VeinRibbon(System.Collections.Generic.List<Vector3> path,Transform owner,float width,bool branch,bool backing)
    {
        var vertices=new Vector3[path.Count*2];var uv=new Vector2[vertices.Length];var colors=new Color[vertices.Length];var triangles=new int[(path.Count-1)*6];float distance=0;
        for(int i=0;i<path.Count;i++)
        {
            if(i>0)distance+=Vector3.Distance(path[i],path[i-1]);
            Vector3 tangent=path[Mathf.Min(i+1,path.Count-1)]-path[Mathf.Max(0,i-1)];
            Vector3 normal=Mathf.Abs(path[i].x)>7.8f && path[i].y>.08f?Vector3.right*-Mathf.Sign(path[i].x):Vector3.up;
            Vector3 side=Vector3.Cross(tangent.normalized,normal).normalized;
            float taper=branch?Mathf.Lerp(1,.12f,i/(float)(path.Count-1)):.85f;
            float uneven=.78f+.22f*Mathf.PerlinNoise(path[i].x*17,path[i].z*13);
            Vector3 p=path[i]+normal*(backing?-.003f:.003f);
            vertices[i*2]=owner.InverseTransformPoint(p-side*width*taper*uneven*.5f);vertices[i*2+1]=owner.InverseTransformPoint(p+side*width*taper*uneven*.5f);
            uv[i*2]=new Vector2(distance,0);uv[i*2+1]=new Vector2(distance,1);colors[i*2]=colors[i*2+1]=Color.white;
            if(i==path.Count-1)continue;
            int n=i*2,j=i*6;triangles[j]=n;triangles[j+1]=n+1;triangles[j+2]=n+2;triangles[j+3]=n+1;triangles[j+4]=n+3;triangles[j+5]=n+2;
        }
        var mesh=new Mesh{name=backing?"Irregular stone fissure":"Blood inside stone seam"};mesh.vertices=vertices;mesh.uv=uv;mesh.colors=colors;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
    }
    static Mesh SpireMesh()
    {
        const int sides=8;var vertices=new Vector3[sides+2];var uv=new Vector2[sides+2];var colors=new Color[sides+2];var triangles=new int[sides*6];
        vertices[sides]=Vector3.up;vertices[sides+1]=Vector3.zero;
        for(int i=0;i<sides;i++){float a=i*Mathf.PI*2/sides;vertices[i]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));uv[i]=new Vector2(i/(float)sides,0);int next=(i+1)%sides;triangles[i*6]=i;triangles[i*6+1]=sides;triangles[i*6+2]=next;triangles[i*6+3]=next;triangles[i*6+4]=sides+1;triangles[i*6+5]=i;}
        uv[sides]=new Vector2(.5f,1);for(int i=0;i<colors.Length;i++)colors[i]=Color.white;
        var mesh=new Mesh{name="Original eight-sided ritual spire"};mesh.vertices=vertices;mesh.uv=uv;mesh.colors=colors;mesh.triangles=triangles;mesh.RecalculateNormals();return mesh;
    }
    static GameObject Spike(string name,Transform parent,Vector3 position,Vector3 size,Material material)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);
        go.transform.position=parent.position+parent.rotation*position;
        var scale=parent.lossyScale;go.transform.localScale=new Vector3(size.x/Mathf.Max(.001f,Mathf.Abs(scale.x)),size.y/Mathf.Max(.001f,Mathf.Abs(scale.y)),size.z/Mathf.Max(.001f,Mathf.Abs(scale.z)));
        go.AddComponent<MeshFilter>().sharedMesh=spire;go.AddComponent<MeshRenderer>().sharedMaterial=material;return go;
    }
    static void DressGuardian(CryptElite elite,GameObject visual)
    {
        wardenIron=Mat("Warden blackened armor",new Color(.205f,.255f,.305f),.5f);wardenIron.SetFloat("_Smoothness",.42f);
        wardenEdge=Mat("Warden worn cold steel",new Color(.4f,.485f,.565f),.55f,new Color(.035f,.06f,.085f));
        foreach(var renderer in visual.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if(renderer.name.Contains("Steel_") || renderer.name.Contains("Steal_"))renderer.sharedMaterial=wardenIron;
        }
        foreach(var renderer in visual.GetComponentsInChildren<Renderer>(true))if(renderer.name.Contains("Dagger"))renderer.enabled=false;
        foreach(var t in visual.GetComponentsInChildren<Transform>(true))if(t.name=="Hunter Left Torch")t.gameObject.SetActive(false);
        var animator=elite.animator;
        if(!animator || !animator.isHuman)return;
        foreach(var side in new[]{HumanBodyBones.LeftUpperArm,HumanBodyBones.RightUpperArm})
        {
            var bone=animator.GetBoneTransform(side);if(!bone)continue;
            float sign=side==HumanBodyBones.LeftUpperArm?-1:1;
            for(int i=0;i<3;i++){var spike=Spike("Warden shoulder thorn",bone,new Vector3(sign*.08f,.1f,i*.09f),new Vector3(.09f,.4f-i*.06f,.09f),wardenEdge);spike.transform.rotation=Quaternion.Euler(0,0,sign*-25);}
        }
        var chest=animator.GetBoneTransform(HumanBodyBones.Chest);
        if(chest){var core=Spike("Warden exposed blood core",chest,new Vector3(0,.02f,.16f),new Vector3(.06f,.16f,.06f),veins);core.transform.localRotation=Quaternion.Euler(0,0,180);}
        var head=animator.GetBoneTransform(HumanBodyBones.Head);
        if(head)for(int i=-1;i<=1;i++){var horn=Spike("Warden crown",head,new Vector3(i*.13f,.17f,0),new Vector3(.055f,.25f+(.1f*(i==0?1:0)),.055f),wardenEdge);horn.transform.localRotation=Quaternion.Euler(12,0,i*-20);}
        var hand=animator.GetBoneTransform(HumanBodyBones.RightHand);
        if(hand)
        {
            var cleaver=Box("Ritual cleaver",hand.position,new Vector3(.12f,.85f,.22f),wardenIron,false);cleaver.transform.SetParent(hand,true);cleaver.transform.position=hand.position+hand.rotation*new Vector3(0,.2f,.08f);cleaver.transform.rotation=hand.rotation*Quaternion.Euler(0,0,25);
            var edge=Box("Ritual cleaver worn edge",cleaver.transform.position,new Vector3(.035f,.78f,.024f),wardenEdge,false);edge.transform.rotation=cleaver.transform.rotation;edge.transform.position+=cleaver.transform.right*.065f+cleaver.transform.forward*.115f;edge.transform.SetParent(cleaver.transform,true);
        }
        elite.transform.localScale=new Vector3(1.34f,1.18f,1.34f);
        var rim=new GameObject("Warden cold silhouette light").AddComponent<Light>();rim.transform.SetParent(elite.transform,false);rim.transform.localPosition=new Vector3(-1.6f,2,-.6f);rim.type=LightType.Point;rim.color=new Color(.38f,.59f,.8f);rim.intensity=4.8f;rim.range=5.6f;rim.shadows=LightShadows.None;
        var fill=new GameObject("Warden warm fill").AddComponent<Light>();fill.transform.SetParent(elite.transform,false);fill.transform.localPosition=new Vector3(1.3f,1.2f,1.1f);fill.type=LightType.Point;fill.color=new Color(1f,.52f,.3f);fill.intensity=.9f;fill.range=3.4f;fill.shadows=LightShadows.None;
    }
}
