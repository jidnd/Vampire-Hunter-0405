using System.Linq;
using UnityEngine;

public static partial class CryptBuilder
{
    static void CombineStoneChunks()
    {
        // Only decorative cubes; preserve walkable foundations, colliders, doors and cutaway ribs.
        var candidates=decor.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name=="Worn flagstone" || r.name=="Stone wall course").ToArray();
        var groups=candidates.GroupBy(r=>new {material=r.sharedMaterial,x=Mathf.FloorToInt(r.bounds.center.x/6),z=Mathf.FloorToInt(r.bounds.center.z/6)});
        int index=0;
        foreach(var group in groups)
        {
            var items=group.ToArray();if(items.Length<2)continue;
            var mesh=new Mesh{name="Crypt decorative stone chunk "+index};
            mesh.CombineMeshes(items.Select(r=>new CombineInstance{mesh=r.GetComponent<MeshFilter>().sharedMesh,transform=r.transform.localToWorldMatrix}).ToArray(),true,true);
            Asset(mesh,Root+"StoneChunk_"+index+".asset");index++;
            var go=new GameObject("Static stone chunk");go.transform.SetParent(decor);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=group.Key.material;
            foreach(var renderer in items)Object.DestroyImmediate(renderer.gameObject);
        }
    }
}
