using UnityEngine;

namespace VampireHunter.Crypt
{
    public sealed class CryptEffects : MonoBehaviour
    {
        public static Material Template;
        public static Material BloodTemplate;
        public float lifetime=1, radius=3;
        float birth;
        bool warning,shatter;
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
        public static GameObject FanTelegraph(Vector3 origin,Vector3 direction,float range,float halfAngle,float seconds)
        {
            var go=Telegraph(origin,range,seconds);go.name="Guardian heavy strike warning";var fx=go.GetComponent<CryptEffects>();
            fx.fan=true;fx.fanDirection=direction.normalized;fx.fanHalfAngle=halfAngle;fx.ring.positionCount=66;fx.WriteShape(1);return go;
        }
        public static void Shatter(Vector3 point){Create(point,new Color(2,.05f,.12f),1.7f,.75f,false,true);}
        public static void Spark(Vector3 point){Create(point,new Color(1,.06f,.09f),.45f,.18f,false,true);}
        static GameObject Create(Vector3 point,Color color,float size,float seconds,bool warning,bool shatter)
        {
            var go=new GameObject("Blood pulse (temporary)");go.transform.position=point+Vector3.up*.07f;
            var fx=go.AddComponent<CryptEffects>();fx.radius=size;fx.lifetime=seconds;fx.warning=warning;fx.shatter=shatter;
            fx.ring=go.AddComponent<LineRenderer>();fx.ring.useWorldSpace=false;fx.ring.loop=true;fx.ring.positionCount=64;
            fx.ring.enabled=!shatter;
            fx.ownedMaterial=Template ? new Material(Template) : new Material(Shader.Find("Universal Render Pipeline/Unlit"));fx.ownedMaterial.color=color;
            fx.ring.sharedMaterial=fx.ownedMaterial;fx.ring.widthMultiplier=.055f;
            for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64;fx.ring.SetPosition(i,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*size);}
            if(!warning)
            {
                if(!shatter && BloodTemplate)fx.CreateCore();
                fx.rays=new LineRenderer[12];
                for(int i=0;i<12;i++)
                {
                    var ray=new GameObject("Blood shard").AddComponent<LineRenderer>();ray.transform.SetParent(go.transform,false);ray.useWorldSpace=false;ray.positionCount=2;ray.sharedMaterial=fx.ownedMaterial;ray.widthMultiplier=shatter?.04f:.08f;fx.rays[i]=ray;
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
            if(rays!=null)for(int i=0;i<rays.Length;i++)
            {
                float a=i*Mathf.PI*2/rays.Length+.1f*Mathf.Sin(i*3.7f);Vector3 direction=new Vector3(Mathf.Cos(a),.16f+.24f*Mathf.Abs(Mathf.Sin(i*2.3f)),Mathf.Sin(a));float length=.65f+.35f*Mathf.Abs(Mathf.Sin(i*4.1f));
                rays[i].SetPosition(0,direction*radius*t*.8f*length);rays[i].SetPosition(1,direction*radius*(t*.8f+.22f*(1-t))*length);rays[i].startColor=rays[i].endColor=new Color(1,1,1,1-t);
            }
            if(core){core.localScale=Vector3.one*Mathf.Lerp(.15f,radius*.78f,Mathf.Sqrt(t));coreMaterial.color=new Color(.16f,.004f,.008f,.8f*(1-t));}
            if(glow)glow.intensity=1.5f*Mathf.Pow(1-t,2);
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
            for(int i=0;i<count;i++){float a=i*Mathf.PI*2/count;vertices[i+1]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(.85f+.15f*Mathf.Sin(i*2.7f));colors[i+1]=new Color(1,1,1,.2f);triangles[i*3]=0;triangles[i*3+1]=i+1;triangles[i*3+2]=(i+1)%count+1;}
            ownedCore=new Mesh{name="Temporary dark blood core"};ownedCore.vertices=vertices;ownedCore.triangles=triangles;ownedCore.colors=colors;ownedCore.RecalculateBounds();
            var go=new GameObject("Dark blood burst core");core=go.transform;core.SetParent(transform,false);core.localPosition=Vector3.down*.015f;go.AddComponent<MeshFilter>().sharedMesh=ownedCore;
            coreMaterial=new Material(BloodTemplate);go.AddComponent<MeshRenderer>().sharedMaterial=coreMaterial;
        }
        void OnDestroy(){if(ownedMaterial)Destroy(ownedMaterial);if(ownedCore)Destroy(ownedCore);if(coreMaterial)Destroy(coreMaterial);}
    }
}
