using System.Linq;
using UnityEngine;

public static partial class CryptBuilder
{
    static void CombineStoneChunks()
    {
        // Only decorative cubes; preserve walkable foundations, colliders, doors and cutaway ribs.
        var candidates=decor.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name=="Worn flagstone" || r.name=="Stone wall course").ToArray();
        var groups=candidates.GroupBy(r=>new {material=r.sharedMaterial,x=Mathf.FloorToInt(r.bounds.center.x/6),z=Mathf.FloorToInt(r.bounds.center.z/6)});
        if(candidates.Length==0)return;
        var cube=candidates[0].GetComponent<MeshFilter>().sharedMesh;
        // A small set of UV offsets lets neighboring blocks sample different areas of the same maps.
        var variants=new Mesh[16];
        var dampCourses=new Mesh[16];
        var flags=new Mesh[16];
        var vertices=cube.vertices;
        var normals=cube.normals;
        var cubeUV=cube.uv;
        for(int i=0;i<variants.Length;i++)
        {
            var offset=new Vector2(i%4*.239f,i/4*.227f);
            variants[i]=Object.Instantiate(cube);
            variants[i].uv=cubeUV.Select(uv=>uv+offset).ToArray();
            dampCourses[i]=Object.Instantiate(cube);
            dampCourses[i].uv=vertices.Select((point, index)=>
            {
                var normal=normals[index];
                if(Mathf.Abs(normal.y)>.5f)return cubeUV[index]+offset;
                float along=Mathf.Abs(normal.x)>.5f?point.z:point.x;
                return new Vector2(along*.88f+offset.x+offset.y*.51f, .035f+(.5f+point.y)*.93f);
            }).ToArray();
            dampCourses[i].RecalculateTangents();
            flags[i]=HewnStoneMesh("Hewn flagstone",Vector3.one,i%4,i%3==0?.064f:.017f,
                offset.x+offset.y*.57f,false,false,.053f);
        }
        int index=0;
        foreach(var group in groups)
        {
            var items=group.ToArray();if(items.Length<2)continue;
            var mesh=new Mesh{name="Crypt decorative stone chunk "+index};
            mesh.CombineMeshes(items.Select(r=>
            {
                var p=r.transform.position*37;
                int sample=Mathf.RoundToInt(p.x*3+p.y*5+p.z*7)&15;
                var source=r.name=="Worn flagstone"?flags[sample]:r.sharedMaterial==dampStone?dampCourses[sample]:variants[sample];
                return new CombineInstance{mesh=source,transform=r.transform.localToWorldMatrix};
            }).ToArray(),true,true);
            Asset(mesh,Root+"StoneChunk_"+index+".asset");index++;
            var go=new GameObject("Static stone chunk");go.transform.SetParent(decor);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=group.Key.material;
            foreach(var renderer in items)Object.DestroyImmediate(renderer.gameObject);
        }
        foreach(var variant in variants)Object.DestroyImmediate(variant);
        foreach(var course in dampCourses)Object.DestroyImmediate(course);
        foreach(var flag in flags)Object.DestroyImmediate(flag);
    }
}
