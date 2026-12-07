using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

// Convex clipping keeps fracture caps closed and normals outward, without physics meshes.
public static class CryptFracturedStoneMesh
{
    sealed class Face {public List<Vector3> points;public int material;}
    public sealed class Solid
    {
        internal object data;
        public Solid Clone(){return new Solid{data=((List<Face>)data).Select(f=>new Face{points=new List<Vector3>(f.points),material=f.material}).ToList()};}
    }
    public static Solid Rock(Vector3 size,int seed,bool wedge=false)
    {
        var e=size/2;var faces=new List<Face>();
        foreach(var normal in new[]{Vector3.right,Vector3.left,Vector3.up,Vector3.down,Vector3.forward,Vector3.back})
        {
            var u=Mathf.Abs(normal.y)<.8f?Vector3.Cross(normal,Vector3.up):Vector3.Cross(normal,Vector3.right);var v=Vector3.Cross(normal,u);
            var points=new List<Vector3>();foreach(var s in new[]{new Vector2(-1,-1),new Vector2(1,-1),new Vector2(1,1),new Vector2(-1,1)})points.Add(Vector3.Scale(normal+u*s.x+v*s.y,e));
            faces.Add(new Face{points=points,material=0});
        }
        var solid=new Solid{data=faces};var rng=new System.Random(seed);
        for(int a=0;a<3;a++)for(int b=a+1;b<3;b++)for(int signA=-1;signA<=1;signA+=2)for(int signB=-1;signB<=1;signB+=2)
        {
            var n=Vector3.zero;n[a]=signA;n[b]=signB;
            float bevel=Mathf.Min(size[a],size[b])*(.07f+(float)rng.NextDouble()*.09f);
            Clip(solid,n,e[a]+e[b]-bevel);
        }
        for(int i=0;i<3;i++)
        {
            var n=new Vector3((seed+i)%2==0?1:-1,i==0?1:-1,(seed+i)%3==0?-1:1);
            float chip=Mathf.Min(size.x,Mathf.Min(size.y,size.z))*(.22f+(float)rng.NextDouble()*.32f);
            Clip(solid,n,e.x+e.y+e.z-chip);
        }
        if(wedge)Clip(solid,new Vector3(.35f,.85f,.42f),size.y*.13f+size.x*.12f+size.z*.10f);
        return solid;
    }
    public static void Clip(Solid solid,Vector3 normal,float distance)
    {
        float length=normal.magnitude;normal/=length;distance/=length;
        var result=new List<Face>();var cap=new List<Vector3>();
        foreach(var face in (List<Face>)solid.data)
        {
            var clipped=new List<Vector3>();
            for(int i=0;i<face.points.Count;i++)
            {
                var a=face.points[i];var b=face.points[(i+1)%face.points.Count];float da=Vector3.Dot(normal,a)-distance,db=Vector3.Dot(normal,b)-distance;
                if(da<=.00001f)clipped.Add(a);
                if((da<0 && db>0) || (da>0 && db<0))
                {
                    var p=Vector3.Lerp(a,b,da/(da-db));clipped.Add(p);
                    if(!cap.Any(x=>(x-p).sqrMagnitude<.00000001f))cap.Add(p);
                }
            }
            if(clipped.Count>=3)result.Add(new Face{points=clipped,material=face.material});
        }
        if(cap.Count>=3)
        {
            var center=cap.Aggregate(Vector3.zero,(a,b)=>a+b)/cap.Count;
            var u=Vector3.Cross(normal,Mathf.Abs(normal.y)<.8f?Vector3.up:Vector3.right).normalized;var v=Vector3.Cross(normal,u);
            cap=cap.OrderBy(p=>Mathf.Atan2(Vector3.Dot(p-center,v),Vector3.Dot(p-center,u))).ToList();
            result.Add(new Face{points=cap,material=1});
        }
        solid.data=result;
    }
    public static Mesh Mesh(Solid solid,string name)
    {
        var vertices=new List<Vector3>();var uv=new List<Vector2>();var triangles=new[]{new List<int>(),new List<int>()};
        foreach(var face in (List<Face>)solid.data)
        {
            int start=vertices.Count;var n=Vector3.Cross(face.points[1]-face.points[0],face.points[2]-face.points[0]).normalized;
            var u=Vector3.Cross(n,Mathf.Abs(n.y)<.8f?Vector3.up:Vector3.right).normalized;var v=Vector3.Cross(n,u);
            foreach(var point in face.points){vertices.Add(point);uv.Add(new Vector2(Vector3.Dot(point,u),Vector3.Dot(point,v))*.8f);}
            for(int i=1;i<face.points.Count-1;i++)triangles[face.material].AddRange(new[]{start,start+i,start+i+1});
        }
        var mesh=new Mesh{name=name,subMeshCount=2};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles[0],0);mesh.SetTriangles(triangles[1],1);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
    }
}
