using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public static partial class CryptBuilder
{
    static Material veins,veinBranches,wet,wardenIron;
    static Mesh spire;
    static void BuildExperienceWorld(CryptChapter chapter,Light sealLight)
    {
        veins=new Material(Shader.Find("VampireHunter/CryptEnergy"));veins.color=new Color(.48f,.006f,.014f,.65f);Asset(veins,Root+"RevealedVeins.mat");
        veinBranches=new Material(veins);veinBranches.color=new Color(.2f,.003f,.008f,.4f);Asset(veinBranches,Root+"VeinBranches.mat");
        wet=Mat("Still water",new Color(.045f,.06f,.075f),.35f);wet.SetFloat("_Smoothness",.92f);
        spire=SpireMesh();Asset(spire,Root+"RitualSpire.asset");
        var seal=GameObject.Find("Ancient seal — investigate");if(seal)seal.GetComponent<Renderer>().enabled=false;
        var plinth=GameObject.CreatePrimitive(PrimitiveType.Cylinder);plinth.name="Carved circular blood-seal plinth";plinth.transform.SetParent(architecture);plinth.transform.position=new Vector3(0,.18f,21);plinth.transform.localScale=new Vector3(2.3f,.18f,2.3f);plinth.GetComponent<Renderer>().sharedMaterial=stone;
        Ring("Seal inlaid brass",new Vector3(0,.37f,21),1.02f,gold,.035f);
        // Fallen stones bend the route without introducing a maze or an unreachable clue.
        var collapsed=Box("Collapsed burial pier",new Vector3(0,.45f,9),new Vector3(3.1f,.9f,1.7f),dark,true);collapsed.transform.rotation=Quaternion.Euler(0,-12,0);
        for(int i=0;i<7;i++)Box("Scattered vault fragment",new Vector3(-1+(float)random.NextDouble()*2,.1f,7.5f+(float)random.NextDouble()*3),new Vector3(.25f,.2f,.35f),stone,false).transform.rotation=Quaternion.Euler(5,random.Next(180),12);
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
        for(int i=0;i<9;i++){var bar=Box("Ancient gate bar",new Vector3(-2.6f+i*.65f,1.4f,27),new Vector3(.065f,2.8f,.065f),iron,false);bar.transform.SetParent(gate.transform,true);}
        chapter.echoGate=gate;gate.SetActive(false);
        var sight=new GameObject("Blood sight — invisible before infection");sight.transform.SetParent(decor);
        var innerSeal=Ring("Blood inside the carved seal",new Vector3(0,.38f,21),.72f,veins,.055f);innerSeal.transform.SetParent(sight.transform,true);
        var points=new[]{new Vector3(0,.39f,21),new Vector3(-1.2f,.065f,21),new Vector3(-2,.065f,21),new Vector3(-2,.065f,18),new Vector3(0,.065f,18),new Vector3(0,.065f,16),new Vector3(-2,.065f,16),new Vector3(-2,.065f,13),new Vector3(-3,.065f,13),new Vector3(-3,.065f,10),new Vector3(-2.4f,.16f,10)};
        Vein("Veins toward the forgotten seal",sight.transform,points,.027f);
        Vein("Veins inside the left burial wall",sight.transform,new[]{new Vector3(-2,.065f,18),new Vector3(-5,.065f,18),new Vector3(-5,.065f,19),new Vector3(-7.96f,.065f,19),new Vector3(-7.96f,.9f,19),new Vector3(-7.96f,1.7f,19.1f)},.016f,true);
        Vein("Veins inside the right burial wall",sight.transform,new[]{new Vector3(0,.39f,21),new Vector3(1.2f,.065f,21),new Vector3(4,.065f,21),new Vector3(4,.065f,23),new Vector3(7.96f,.065f,23),new Vector3(7.96f,1.6f,23.1f)},.015f,true);
        foreach(var root in new[]{new Vector3(-2,.065f,14),new Vector3(0,.065f,17),new Vector3(-2,.065f,19),new Vector3(-3,.065f,11)})
            Vein("Branch of awakened blood",sight.transform,new[]{root,root+Vector3.left,root+Vector3.left+Vector3.forward*.6f},.012f,true);
        var echo=Interactable("Forgotten hunter seal — attune",new Vector3(-2.4f,.3f,10),new Vector3(.75f,.5f,.75f),"echo",blood);
        var echoRing=Ring("Awakened old seal",new Vector3(-2.4f,.16f,10),.9f,veins,.07f);echoRing.transform.SetParent(sight.transform,true);
        var perception=chapter.gameObject.AddComponent<CryptPerception>();perception.chapter=chapter;perception.bloodSight=sight;perception.echoInteractable=echo;perception.sealLight=sealLight;chapter.perception=perception;
        sight.SetActive(false);echo.SetActive(false);chapter.gameObject.AddComponent<CryptSoundscape>();
        // The one arena mechanic: a telegraphed ground pulse, interruptible at its source.
        var source=new GameObject("Ritual pulse source");source.transform.SetParent(decor);source.transform.position=new Vector3(0,0,48.8f);
        var crystal=Spike("Living blood conduit",source.transform,new Vector3(0,.25f,0),new Vector3(.38f,2.2f,.38f),veins);
        var supplyRing=Ring("Ritual supply well",new Vector3(0,.16f,48.8f),.8f,veins,.06f);supplyRing.transform.SetParent(source.transform,true);
        Vein("Guardian power line",source.transform,new[]{new Vector3(0,.15f,48.8f),new Vector3(-1,.15f,47.7f),new Vector3(0,.15f,46),new Vector3(0,.15f,45)},.04f);
        LightAt(new Vector3(0,1.7f,48.8f),new Color(.7f,.025f,.06f),2.2f,7).transform.SetParent(source.transform,true);
        var ritual=source.AddComponent<CryptRitualPulse>();ritual.chapter=chapter;chapter.ritual=ritual;
        // Recognizable village belongings carry the investigation into the ritual chamber.
        for(int i=0;i<5;i++){var belongings=Box("Discarded villagers' belongings",new Vector3(7.1f+i*.27f,.18f,50+i*.35f),new Vector3(.3f,.2f,.22f),i%2==0?cloth:iron,false);belongings.transform.rotation=Quaternion.Euler(0,i*37,10);}
    }
    static void Vein(string name,Transform parent,Vector3[] points,float width,bool branch=false)
    {
        var path=new System.Collections.Generic.List<Vector3>();
        for(int segment=0;segment<points.Length-1;segment++)
        {
            var direction=points[segment+1]-points[segment];int steps=Mathf.Max(3,Mathf.CeilToInt(direction.magnitude/.25f));
            var side=Vector3.Cross(direction.normalized,Vector3.up);if(side.sqrMagnitude<.01f)side=Vector3.forward;
            for(int i=0;i<steps;i++){float t=i/(float)steps;path.Add(Vector3.Lerp(points[segment],points[segment+1],t)+side*Mathf.Sin(t*Mathf.PI)*Mathf.Sin(t*11+segment*3)*.018f);}
        }
        path.Add(points[points.Length-1]);
        var go=new GameObject(name);go.transform.SetParent(parent);var line=go.AddComponent<LineRenderer>();line.useWorldSpace=true;line.positionCount=path.Count;line.SetPositions(path.ToArray());line.widthMultiplier=width;line.widthCurve=new AnimationCurve(new Keyframe(0,.45f),new Keyframe(.35f,1),new Keyframe(.7f,.65f),new Keyframe(1,.25f));line.numCornerVertices=3;line.numCapVertices=3;line.sharedMaterial=branch?veinBranches:veins;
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
        wardenIron=Mat("Warden blackened armor",new Color(.09f,.11f,.12f),.7f);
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
            for(int i=0;i<3;i++){var spike=Spike("Warden shoulder thorn",bone,new Vector3(sign*.08f,.1f,i*.09f),new Vector3(.09f,.4f-i*.06f,.09f),wardenIron);spike.transform.rotation=Quaternion.Euler(0,0,sign*-25);}
        }
        var chest=animator.GetBoneTransform(HumanBodyBones.Chest);
        if(chest){var core=Spike("Warden exposed blood core",chest,new Vector3(0,.02f,.16f),new Vector3(.1f,.3f,.1f),veins);core.transform.localRotation=Quaternion.Euler(0,0,180);}
        var head=animator.GetBoneTransform(HumanBodyBones.Head);
        if(head)for(int i=-1;i<=1;i++){var horn=Spike("Warden crown",head,new Vector3(i*.13f,.17f,0),new Vector3(.055f,.25f+(.1f*(i==0?1:0)),.055f),wardenIron);horn.transform.localRotation=Quaternion.Euler(12,0,i*-20);}
        var hand=animator.GetBoneTransform(HumanBodyBones.RightHand);
        if(hand)
        {
            var cleaver=Box("Ritual cleaver",hand.position,new Vector3(.12f,.85f,.22f),wardenIron,false);cleaver.transform.SetParent(hand,true);cleaver.transform.position=hand.position+hand.rotation*new Vector3(0,.2f,.08f);cleaver.transform.rotation=hand.rotation*Quaternion.Euler(0,0,25);
        }
        elite.transform.localScale=new Vector3(1.34f,1.18f,1.34f);
        var rim=new GameObject("Warden cold silhouette light").AddComponent<Light>();rim.transform.SetParent(elite.transform,false);rim.transform.localPosition=new Vector3(1.5f,2.6f,-1.2f);rim.type=LightType.Point;rim.color=new Color(.35f,.56f,.8f);rim.intensity=3;rim.range=4.5f;rim.shadows=LightShadows.None;
    }
}
