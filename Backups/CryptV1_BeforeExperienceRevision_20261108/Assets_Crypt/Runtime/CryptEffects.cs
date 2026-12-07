using UnityEngine;

namespace VampireHunter.Crypt
{
    public sealed class CryptEffects : MonoBehaviour
    {
        public static Material Template;
        public float lifetime=1, radius=3;
        float birth;
        LineRenderer ring;
        Material ownedMaterial;
        void Awake(){birth=Time.time;}
        public static void Burst(Vector3 point,Color color,float size=3)
        { Create(point,color,size,.65f); }
        public static void Telegraph(Vector3 point,float size,float seconds)
        { Create(point,new Color(.8f,.23f,.12f),size,seconds); }
        static void Create(Vector3 point,Color color,float size,float seconds)
        {
            var go=new GameObject("Blood pulse (temporary)");go.transform.position=point+Vector3.up*.07f;
            var fx=go.AddComponent<CryptEffects>();fx.radius=size;fx.lifetime=seconds;
            fx.ring=go.AddComponent<LineRenderer>();fx.ring.useWorldSpace=false;fx.ring.loop=true;fx.ring.positionCount=64;
            fx.ownedMaterial=Template ? new Material(Template) : new Material(Shader.Find("Universal Render Pipeline/Unlit"));fx.ownedMaterial.color=color;
            fx.ring.sharedMaterial=fx.ownedMaterial;fx.ring.widthMultiplier=.055f;
            for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64;fx.ring.SetPosition(i,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*size);}
        }
        void Update()
        {
            float t=(Time.time-birth)/lifetime;
            if(t>=1){Destroy(gameObject);return;}
            if(ring){ring.widthMultiplier=.065f*(1-t)+.012f;transform.localScale=Vector3.one*(.82f+.18f*t);}
        }
        void OnDestroy(){if(ownedMaterial)Destroy(ownedMaterial);}
    }
}
