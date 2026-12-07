using UnityEngine;

namespace VampireHunter.Crypt
{
    public sealed class CryptEffects : MonoBehaviour
    {
        public static Material Template;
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
        void Awake(){birth=Time.time;}
        public static void Burst(Vector3 point,Color color,float size=3)
        { Create(point,color*2,size,.65f,false,false); }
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
            fx.ownedMaterial=Template ? new Material(Template) : new Material(Shader.Find("Universal Render Pipeline/Unlit"));fx.ownedMaterial.color=color;
            fx.ring.sharedMaterial=fx.ownedMaterial;fx.ring.widthMultiplier=.055f;
            for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64;fx.ring.SetPosition(i,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*size);}
            if(!warning)
            {
                fx.rays=new LineRenderer[12];
                for(int i=0;i<12;i++)
                {
                    var ray=new GameObject("Blood shard").AddComponent<LineRenderer>();ray.transform.SetParent(go.transform,false);ray.useWorldSpace=false;ray.positionCount=2;ray.sharedMaterial=fx.ownedMaterial;ray.widthMultiplier=shatter?.04f:.08f;fx.rays[i]=ray;
                }
                fx.glow=go.AddComponent<Light>();fx.glow.color=new Color(.95f,.045f,.07f);fx.glow.range=size*2;fx.glow.intensity=2.4f;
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
                ring.widthMultiplier=warning?Mathf.Lerp(.035f,.19f,t):.28f*(1-t)+.025f;
                ring.startColor=ring.endColor=new Color(1,1,1,warning?.55f+.45f*t:1-t);
            }
            if(rays!=null)for(int i=0;i<rays.Length;i++)
            {
                float a=i*Mathf.PI*2/rays.Length;Vector3 direction=new Vector3(Mathf.Cos(a),shatter?.45f:1.1f,Mathf.Sin(a));
                rays[i].SetPosition(0,direction*radius*t*.8f);rays[i].SetPosition(1,direction*radius*(t*.8f+.15f*(1-t)));rays[i].startColor=rays[i].endColor=new Color(1,1,1,1-t);
            }
            if(glow)glow.intensity=2.4f*(1-t);
        }
        void WriteShape(float scale)
        {
            if(fan)
            {
                ring.SetPosition(0,Vector3.zero);
                for(int i=0;i<=64;i++)ring.SetPosition(i+1,Quaternion.AngleAxis(Mathf.Lerp(-fanHalfAngle,fanHalfAngle,i/64f),Vector3.up)*fanDirection*radius);
            }
            else for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64;ring.SetPosition(i,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*radius*scale);}
        }
        void OnDestroy(){if(ownedMaterial)Destroy(ownedMaterial);}
    }
}
