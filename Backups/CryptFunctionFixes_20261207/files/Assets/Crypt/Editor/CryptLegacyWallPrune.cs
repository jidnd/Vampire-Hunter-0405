using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class CryptLegacyWallPrune
{
    public static int Apply(Bounds[] wallBounds,Action<Renderer> remember)
    {
        var allowed=wallBounds.Select(b=>{b.Expand(new Vector3(.082f,.02f,.082f));return b;}).ToArray();int removed=0;
        foreach(var renderer in UnityEngine.Object.FindObjectsOfType<MeshRenderer>().Where(r=>r.name=="Static stone chunk" && r.bounds.size.y>.2f))
        {
            var filter=renderer.GetComponent<MeshFilter>();var mesh=filter.sharedMesh;var vertices=mesh.vertices;var triangles=mesh.triangles;
            var parents=Enumerable.Range(0,vertices.Length).ToArray();
            Func<int,int> find=null;find=i=>{while(parents[i]!=i){parents[i]=parents[parents[i]];i=parents[i];}return i;};
            Action<int,int> join=(a,b)=>{a=find(a);b=find(b);if(a!=b)parents[a]=b;};
            for(int i=0;i<triangles.Length;i+=3){join(triangles[i],triangles[i+1]);join(triangles[i],triangles[i+2]);}
            // Unity cubes duplicate vertices across hard-normal and UV seams. Weld positions
            // for connectivity only, then preserve every original attribute in kept geometry.
            var positions=new Dictionary<Vector3Int,int>();var world=vertices.Select(v=>filter.transform.TransformPoint(v)).ToArray();
            for(int i=0;i<vertices.Length;i++)
            {
                var p=world[i];var key=new Vector3Int(Mathf.RoundToInt(p.x*10000),Mathf.RoundToInt(p.y*10000),Mathf.RoundToInt(p.z*10000));
                if(positions.TryGetValue(key,out int prior))join(i,prior);else positions[key]=i;
            }
            var bounds=new Dictionary<int,Bounds>();
            for(int i=0;i<vertices.Length;i++){int root=find(i);if(bounds.TryGetValue(root,out var b)){b.Encapsulate(world[i]);bounds[root]=b;}else bounds[root]=new Bounds(world[i],Vector3.zero);}
            var discard=new HashSet<int>(bounds.Where(pair=>pair.Value.size.y>.2f && allowed.Any(b=>b.Contains(pair.Value.min) && b.Contains(pair.Value.max))).Select(pair=>pair.Key));
            var kept=new List<int>();int count=0;
            for(int i=0;i<triangles.Length;i+=3){if(discard.Contains(find(triangles[i]))){count++;continue;}kept.Add(triangles[i]);kept.Add(triangles[i+1]);kept.Add(triangles[i+2]);}
            if(count==0)continue;remember(renderer);removed+=count;
            if(kept.Count==0){renderer.enabled=false;continue;}
            var used=kept.Distinct().OrderBy(i=>i).ToArray();var map=new int[vertices.Length];for(int i=0;i<used.Length;i++)map[used[i]]=i;
            var result=new Mesh{name="Preserved non-wall portion of "+mesh.name};if(used.Length>65535)result.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            var sourceNormals=mesh.normals;var sourceUV=mesh.uv;
            result.vertices=used.Select(i=>vertices[i]).ToArray();result.normals=used.Select(i=>sourceNormals[i]).ToArray();result.uv=used.Select(i=>sourceUV[i]).ToArray();
            var uv2=mesh.uv2;if(uv2.Length==vertices.Length)result.uv2=used.Select(i=>uv2[i]).ToArray();var colors=mesh.colors;if(colors.Length==vertices.Length)result.colors=used.Select(i=>colors[i]).ToArray();
            result.triangles=kept.Select(i=>map[i]).ToArray();result.RecalculateTangents();result.RecalculateBounds();
            string name=Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(mesh));string path=CryptWallTorchPass.Prepared+"WT_Kept_"+name+".asset";
            var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old){EditorUtility.CopySerialized(result,old);UnityEngine.Object.DestroyImmediate(result);result=old;}else AssetDatabase.CreateAsset(result,path);
            filter.sharedMesh=result;
        }
        return removed;
    }
}
