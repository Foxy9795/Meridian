using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Split long collision edges without altering the visual mesh or the world boundary.
public static class CollisionMesh {
 public static Mesh Prepare(Mesh source){
  var size=source.bounds.size;
  if(size.sqrMagnitude<490*490)return source;
  var vertices=new List<Vector3>(source.vertices);var indices=source.triangles;
  var result=new List<int>();bool split=false;
  void Triangle(int a,int b,int c){
   float ab=(vertices[a]-vertices[b]).sqrMagnitude,bc=(vertices[b]-vertices[c]).sqrMagnitude,ca=(vertices[c]-vertices[a]).sqrMagnitude;
   if(Mathf.Max(ab,Mathf.Max(bc,ca))<480*480){result.Add(a);result.Add(b);result.Add(c);return;}
   if(bc>=ab&&bc>=ca)(a,b,c)=(b,c,a);
   else if(ca>=ab&&ca>=bc)(a,b,c)=(c,a,b);
   int mid=vertices.Count;vertices.Add((vertices[a]+vertices[b])*.5f);
   split=true;Triangle(a,mid,c);Triangle(mid,b,c);
  }
  for(int i=0;i<indices.Length;i+=3)Triangle(indices[i],indices[i+1],indices[i+2]);
  if(!split)return source;
  Mesh mesh=new Mesh{name="Subdivided "+source.name,indexFormat=IndexFormat.UInt32};
  mesh.SetVertices(vertices);mesh.SetTriangles(result,0);return mesh;
 }
}
