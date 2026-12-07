using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Clips imported triangles while interpolating the original UVs and normals.
// Vertices are welded by complete attributes; the source GLBs remain archived unchanged.
public static class CryptModelMeshClip
{
    struct Vertex : IEquatable<Vertex>
    {
        public Vector3 p,n; public Vector2 uv;
        public bool Equals(Vertex other) { return p.Equals(other.p) && n.Equals(other.n) && uv.Equals(other.uv); }
        public override bool Equals(object other) { return other is Vertex v && Equals(v); }
        public override int GetHashCode() { unchecked { return p.GetHashCode()*397 ^ n.GetHashCode()*31 ^ uv.GetHashCode(); } }
        public static Vertex Lerp(Vertex a,Vertex b,float t) { return new Vertex { p=Vector3.LerpUnclamped(a.p,b.p,t),n=Vector3.LerpUnclamped(a.n,b.n,t).normalized,uv=Vector2.LerpUnclamped(a.uv,b.uv,t) }; }
    }
    public static Mesh Build(CryptFreeAssetPass.PartSpec part,Vector3 min,Vector3 max,Vector3 scale,Vector3 translation,string name)
    {
        var source=new Vertex[part.vertices.Length/3];
        for(int i=0;i<source.Length;i++) source[i]=new Vertex {p=new Vector3(part.vertices[i*3],part.vertices[i*3+1],part.vertices[i*3+2]),n=new Vector3(part.normals[i*3],part.normals[i*3+1],part.normals[i*3+2]),uv=new Vector2(part.uv[i*2],part.uv[i*2+1])};
        var vertices=new List<Vector3>();var normals=new List<Vector3>();var uvs=new List<Vector2>();var indices=new List<int>();var lookup=new Dictionary<Vertex,int>();
        for(int i=0;i<part.triangles.Length;i+=3)
        {
            var polygon=new List<Vertex>{source[part.triangles[i]],source[part.triangles[i+1]],source[part.triangles[i+2]]};
            for(int axis=0;axis<3 && polygon.Count>0;axis++) { polygon=Plane(polygon,axis,min[axis],true);polygon=Plane(polygon,axis,max[axis],false); }
            for(int triangle=1;triangle+1<polygon.Count;triangle++)
            {
                if(Vector3.Cross(polygon[triangle].p-polygon[0].p,polygon[triangle+1].p-polygon[0].p).sqrMagnitude<1e-12f)continue;
                foreach(var point in new[]{polygon[0],polygon[triangle],polygon[triangle+1]})
                {
                    if(!lookup.TryGetValue(point,out int index))
                    {
                        index=vertices.Count;lookup.Add(point,index);vertices.Add(Vector3.Scale(point.p,scale)+translation);
                        normals.Add(new Vector3(point.n.x/scale.x,point.n.y/scale.y,point.n.z/scale.z).normalized);uvs.Add(point.uv);
                    }
                    indices.Add(index);
                }
            }
        }
        var mesh=new Mesh{name=name};if(vertices.Count>65535)mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetUVs(0,uvs);mesh.SetTriangles(indices,0);mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
    }
    static List<Vertex> Plane(List<Vertex> input,int axis,float value,bool keepGreater)
    {
        var output=new List<Vertex>();if(input.Count==0)return output;
        var previous=input[input.Count-1];float a=keepGreater?previous.p[axis]-value:value-previous.p[axis];
        foreach(var current in input)
        {
            float b=keepGreater?current.p[axis]-value:value-current.p[axis];
            if((a>=0)!=(b>=0)) output.Add(Vertex.Lerp(previous,current,a/(a-b)));
            if(b>=0)output.Add(current);previous=current;a=b;
        }
        return output;
    }
}
