using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VampireHunter.Crypt;

public static partial class CryptBuilder
{
    static int detailMeshIndex;
    static GameObject CarvedBlock(string name,Vector3 center,Vector3 size,Material material,float angle=0)
    {
        float bevel=Mathf.Min(size.x,size.z)*.14f;float x=size.x*.5f,z=size.z*.5f;
        var outline=new[]{new Vector2(-x+bevel,-z),new Vector2(x-bevel,-z),new Vector2(x,-z+bevel),new Vector2(x,z-bevel),new Vector2(x-bevel,z),new Vector2(-x+bevel,z),new Vector2(-x,z-bevel),new Vector2(-x,-z+bevel)};
        var vertices=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();
        float[] heights={-.5f,-.32f,.28f,.5f},scales={.88f,1,1,.87f};
        for(int ring=0;ring<4;ring++)foreach(var point in outline){vertices.Add(new Vector3(point.x*scales[ring],heights[ring]*size.y,point.y*scales[ring]));uv.Add(new Vector2(point.x,point.y));}
        for(int ring=0;ring<3;ring++)for(int i=0;i<8;i++){int a=ring*8+i,b=ring*8+(i+1)%8;triangles.AddRange(new[]{a,b,a+8,b,b+8,a+8});}
        for(int i=1;i<7;i++){triangles.AddRange(new[]{0,i+1,i,24,24+i,25+i});}
        for(int i=0;i<triangles.Count;i+=3){int swap=triangles[i+1];triangles[i+1]=triangles[i+2];triangles[i+2]=swap;}
        var mesh=new Mesh{name=name};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        Asset(mesh,Root+"CarvedDetail_"+(detailMeshIndex++)+".asset");
        var go=new GameObject(name);go.transform.SetParent(decor);go.transform.SetPositionAndRotation(center,Quaternion.Euler(0,angle,0));go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;return go;
    }
    static void CoffinMark(Vector3 p,Quaternion rotation,Vector3 offset,Vector3 size,Material material,string name)
    {var mark=Box(name,p+rotation*offset,size,material,false);mark.transform.rotation=rotation;}
    static void PolishAltarAndBelongings(CryptChapter chapter)
    {
        foreach(string name in new[]{"Ritual altar base","Ritual altar slab"}){var old=GameObject.Find(name);if(old)old.GetComponent<Renderer>().enabled=false;}
        HewnBlock("Chamfered altar foundation",new Vector3(0,.23f,52),new Vector3(4.1f,.46f,2.1f),altarSoot,altarCut,0,0,.20f);
        HewnBlock("Carved ritual altar table",new Vector3(0,.76f,52),new Vector3(3.6f,.5f,1.6f),altarStone,altarCut,0,1,.31f,altarSoot);
        CarvedBlock("Inset altar inscription",new Vector3(0,.71f,51.18f),new Vector3(1.6f,.28f,.045f),altarSoot);
        for(int i=0;i<7;i++){var cut=Box("Worn altar inscription",new Vector3(-.6f+i*.2f,.73f,51.15f),new Vector3(.025f,.12f+(i%3)*.025f,.01f),gold,false);cut.transform.rotation=Quaternion.Euler(0,0,i%2==0?16:-12);}
        for(int i=0;i<3;i++)
        {
            var candle=GameObject.CreatePrimitive(PrimitiveType.Cylinder);candle.name="Spent ritual candle";candle.transform.SetParent(decor);candle.transform.position=new Vector3(-1.25f+i*.23f,1.08f,52.35f);candle.transform.localScale=new Vector3(.09f,.10f+i*.025f,.09f);Object.DestroyImmediate(candle.GetComponent<Collider>());candle.GetComponent<Renderer>().sharedMaterial=Mat("Aged candle wax",new Color(.48f,.40f,.29f));
        }
        chapter.fragmentObject.GetComponent<Renderer>().enabled=false;
        var glass=Mat("Antidote vial glass",new Color(.19f,.42f,.38f),.25f,new Color(.025f,.08f,.055f));
        var vial=GameObject.CreatePrimitive(PrimitiveType.Cylinder);vial.name="Sealed antidote vial";vial.transform.SetParent(chapter.fragmentObject.transform,false);vial.transform.localPosition=Vector3.zero;vial.transform.localScale=new Vector3(.7f,.32f,.7f);Object.DestroyImmediate(vial.GetComponent<Collider>());vial.GetComponent<Renderer>().sharedMaterial=glass;
        var cork=GameObject.CreatePrimitive(PrimitiveType.Cylinder);cork.name="Vial wax stopper";cork.transform.SetParent(chapter.fragmentObject.transform,false);cork.transform.localPosition=Vector3.up*.35f;cork.transform.localScale=new Vector3(.55f,.07f,.55f);Object.DestroyImmediate(cork.GetComponent<Collider>());cork.GetComponent<Renderer>().sharedMaterial=gold;
        foreach(var old in decor.GetComponentsInChildren<Renderer>().Where(r=>r.name=="Discarded villagers' belongings"))old.enabled=false;
        var leather=Mat("Worn village leather",new Color(.24f,.115f,.065f));
        for(int i=0;i<2;i++)
        {
            Vector3 p=new Vector3(8.1f+i*1.05f,.16f,49.6f+i*.3f);float angle=i==0?-18:24;
            CarvedBlock("Villager satchel",p,new Vector3(.58f,.3f,.4f),leather,angle);
            var strap=Box("Satchel worn strap",p+Vector3.up*.17f,new Vector3(.09f,.025f,.45f),iron,false);strap.transform.rotation=Quaternion.Euler(0,angle,0);
            CarvedBlock("Folded village shawl",p+new Vector3(-.28f,-.06f,.5f),new Vector3(.6f,.1f,.32f),cloth,angle+12);
            for(int j=0;j<2;j++)CarvedBlock("Abandoned worn shoe",p+new Vector3(.37f+j*.2f,-.06f,-.32f),new Vector3(.13f,.1f,.32f),leather,angle+j*7);
        }
        Box("Villager keepsake cross",new Vector3(8.45f,.12f,49.2f),new Vector3(.05f,.025f,.35f),gold,false);
        Box("Villager keepsake crossbar",new Vector3(8.45f,.13f,49.25f),new Vector3(.23f,.025f,.045f),gold,false);
    }
}
