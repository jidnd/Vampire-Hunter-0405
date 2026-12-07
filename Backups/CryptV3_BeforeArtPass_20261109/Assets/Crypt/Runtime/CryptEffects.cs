using UnityEngine;

namespace VampireHunter.Crypt
{
    public sealed class CryptEffects : MonoBehaviour
    {
        public static Material Template;
        public static Material BloodTemplate;
        public float lifetime=1, radius=3;
        float birth;
        bool warning,shatter,aim;
        bool fan;
        float fanHalfAngle;
        Vector3 fanDirection;
        LineRenderer ring;
        Material ownedMaterial;
        LineRenderer[] rays;
        Light glow;
        Mesh ownedCore;
        Material coreMaterial;
        Transform core;
        void Awake(){birth=Time.time;}
        public static void Burst(Vector3 point,Color color,float size=3)
        { Create(point,new Color(.72f,.012f,.022f),size,.65f,false,false); }
        public static GameObject Telegraph(Vector3 point,float size,float seconds)
        { return Create(point,new Color(1.1f,.12f,.035f),size,seconds,true,false); }
        public static GameObject AimTelegraph(Vector3 point,float size,float seconds)
        {
            var go=Create(point,new Color(.5f,.007f,.014f),size,seconds,true,false);go.name="Blood Burst aim marks";
            var fx=go.GetComponent<CryptEffects>();fx.aim=true;fx.ring.enabled=false;fx.rays=new LineRenderer[5];
            for(int i=0;i<5;i++)
            {
                var mark=new GameObject("Broken blood aim arc").AddComponent<LineRenderer>();mark.transform.SetParent(go.transform,false);mark.useWorldSpace=false;mark.positionCount=7;mark.sharedMaterial=fx.ownedMaterial;mark.widthMultiplier=.025f;
                for(int j=0;j<7;j++){float a=(i*72-12+j*4)*Mathf.Deg2Rad;mark.SetPosition(j,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*size);}
                fx.rays[i]=mark;
            }
            return go;
        }
        public static GameObject FanTelegraph(Vector3 origin,Vector3 direction,float range,float halfAngle,float seconds)
        {
            var go=Telegraph(origin,range,seconds);go.name="Guardian heavy strike warning";var fx=go.GetComponent<CryptEffects>();
            fx.fan=true;fx.fanDirection=direction.normalized;fx.fanHalfAngle=halfAngle;fx.ring.positionCount=66;fx.WriteShape(1);return go;
        }
        public static void Shatter(Vector3 point){Create(point,new Color(1.1f,.17f,.065f),1.7f,.75f,false,true);}
        public static void Spark(Vector3 point){Create(point,new Color(1,.06f,.09f),.45f,.18f,false,true);}
        static GameObject Create(Vector3 point,Color color,float size,float seconds,bool warning,bool shatter)
        {
            var go=new GameObject("Blood pulse (temporary)");go.transform.position=point+Vector3.up*.09f;
            var fx=go.AddComponent<CryptEffects>();fx.radius=size;fx.lifetime=seconds;fx.warning=warning;fx.shatter=shatter;
            fx.ring=go.AddComponent<LineRenderer>();fx.ring.useWorldSpace=false;fx.ring.loop=true;fx.ring.positionCount=64;
            fx.ring.enabled=warning;
            fx.ownedMaterial=Template ? new Material(Template) : new Material(Shader.Find("Universal Render Pipeline/Unlit"));fx.ownedMaterial.color=color;
            fx.ring.sharedMaterial=fx.ownedMaterial;fx.ring.widthMultiplier=.055f;
            for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64;fx.ring.SetPosition(i,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*size);}
            if(!warning)
            {
                if(!shatter && BloodTemplate)fx.CreateCore();
                fx.rays=new LineRenderer[12];
                for(int i=0;i<12;i++)
                {
                    var ray=new GameObject(shatter?"Shield fracture shard":"Blood splinter").AddComponent<LineRenderer>();ray.transform.SetParent(go.transform,false);ray.useWorldSpace=false;ray.positionCount=shatter?4:3;ray.sharedMaterial=fx.ownedMaterial;ray.widthMultiplier=shatter?.045f:.095f;
                    ray.widthCurve=new AnimationCurve(new Keyframe(0,.05f),new Keyframe(.35f,1),new Keyframe(1,0));fx.rays[i]=ray;
                }
                fx.glow=go.AddComponent<Light>();fx.glow.color=new Color(.85f,.015f,.025f);fx.glow.range=size*1.5f;fx.glow.intensity=1.5f;
            }
            return go;
        }
        void Update()
        {
            float t=(Time.time-birth)/lifetime;
            if(t>=1){Destroy(gameObject);return;}
            if(ring)
            {
                float scale=warning?1:Mathf.Lerp(.15f,1,Mathf.Sqrt(t));
                WriteShape(scale);
                ring.widthMultiplier=warning?Mathf.Lerp(.035f,.14f,t):.085f*(1-t)+.012f;
                ring.startColor=ring.endColor=new Color(1,1,1,warning?.55f+.45f*t:Mathf.Pow(1-t,2));
            }
            if(aim && rays!=null)foreach(var mark in rays)mark.startColor=mark.endColor=new Color(1,1,1,.5f+.3f*t);
            else if(rays!=null)for(int i=0;i<rays.Length;i++)
            {
                float a=i*2.399963f;Vector3 direction=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)),side=Vector3.Cross(direction,Vector3.up);float length=.55f+.45f*Mathf.Abs(Mathf.Sin(i*4.1f));
                if(shatter)
                {
                    Vector3 p=direction*radius*(.38f+t*.65f)+Vector3.up*(Mathf.Sin(i*1.9f)*.55f+t*.9f-t*t*1.5f);
                    rays[i].SetPosition(0,p-side*.1f*length);rays[i].SetPosition(1,p+Vector3.up*.18f*length);rays[i].SetPosition(2,p+side*.13f*length);rays[i].SetPosition(3,p-side*.1f*length);
                }
                else
                {
                    float spread=radius*Mathf.Lerp(.12f,.95f,Mathf.Sqrt(t))*length;Vector3 p=direction*spread+Vector3.up*Mathf.Sin(t*Mathf.PI)*(.08f+.18f*length);
                    rays[i].SetPosition(0,p-direction*.22f*length);rays[i].SetPosition(1,p+side*.045f);rays[i].SetPosition(2,p+direction*.3f*length);
                }
                rays[i].startColor=rays[i].endColor=new Color(1,1,1,Mathf.Pow(1-t,1.7f));
            }
            if(core){core.localScale=Vector3.one*Mathf.Lerp(.15f,radius*.9f,Mathf.Sqrt(t));coreMaterial.color=new Color(.23f,.003f,.009f,.88f*Mathf.Pow(1-t,.6f));}
            if(glow)glow.intensity=1.5f*Mathf.Pow(Mathf.Clamp01(1-t*3),2);
        }
        void WriteShape(float scale)
        {
            if(fan)
            {
                ring.SetPosition(0,Vector3.zero);
                for(int i=0;i<=64;i++)ring.SetPosition(i+1,Quaternion.AngleAxis(Mathf.Lerp(-fanHalfAngle,fanHalfAngle,i/64f),Vector3.up)*fanDirection*radius);
            }
            else for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64;float irregular=warning?1:1+.04f*Mathf.Sin(a*5+1.2f)+.025f*Mathf.Sin(a*11+.5f);ring.SetPosition(i,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*radius*scale*irregular);}
        }
        void CreateCore()
        {
            const int count=24;var vertices=new Vector3[count+1];var triangles=new int[count*3];var colors=new Color[count+1];colors[0]=Color.white;
            for(int i=0;i<count;i++){float a=i*Mathf.PI*2/count;vertices[i+1]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(.78f+.12f*Mathf.Sin(i*2.7f)+.1f*Mathf.Sin(i*1.3f));colors[i+1]=new Color(1,1,1,.12f);triangles[i*3]=0;triangles[i*3+1]=i+1;triangles[i*3+2]=(i+1)%count+1;}
            ownedCore=new Mesh{name="Temporary dark blood core"};ownedCore.vertices=vertices;ownedCore.triangles=triangles;ownedCore.colors=colors;ownedCore.RecalculateBounds();
            var go=new GameObject("Dark blood burst core");core=go.transform;core.SetParent(transform,false);core.localPosition=Vector3.down*.015f;go.AddComponent<MeshFilter>().sharedMesh=ownedCore;
            coreMaterial=new Material(BloodTemplate);go.AddComponent<MeshRenderer>().sharedMaterial=coreMaterial;
        }
        void OnDestroy(){if(ownedMaterial)Destroy(ownedMaterial);if(ownedCore)Destroy(ownedCore);if(coreMaterial)Destroy(coreMaterial);}
    }
}
