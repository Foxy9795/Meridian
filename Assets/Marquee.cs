using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class Marquee {
    public static void Install(List<Lot> lots) {
        if(lots==null) return;
        var shader=Resources.Load<Shader>("Marquee"); if(shader==null) return;
        var material=new Material(shader) { name="Times Square luminous panels" };
        var verts=new List<Vector3>(); var uv=new List<Vector2>(); var colors=new List<Color>(); var tris=new List<int>();
        int count=0;
        foreach(var lot in lots) {
            if(lot==null||lot.points==null||lot.points.Length<3||lot.height<10) continue;
            int seed=lot.id & 0x7fffffff;
            if(seed%3==0) continue;
            int chosen=-1; float best=0;
            for(int i=0;i<lot.points.Length;i++) {
                Vector3 a=lot.points[i], b=lot.points[(i+1)%lot.points.Length]; Vector3 edge=b-a; edge.y=0;
                float length=edge.magnitude; if(length<8) continue;
                Vector3 outward=Vector3.Cross(edge.normalized,Vector3.up);
                Vector3 towardCenter=-(a+b)*.5f; towardCenter.y=0;
                float score=length*(.65f+.35f*Mathf.Max(0,Vector3.Dot(outward,towardCenter.normalized)));
                if(score>best){best=score;chosen=i;}
            }
            if(chosen<0) continue;
            Vector3 p=lot.points[chosen],q=lot.points[(chosen+1)%lot.points.Length]; Vector3 along=q-p;along.y=0;
            float len=along.magnitude; along/=len; Vector3 outwards=Vector3.Cross(along,Vector3.up);
            float width=Mathf.Min(len*.68f,18f), height=Mathf.Min(lot.height*.20f,12f);
            if(height<2) continue;
            Vector3 center=(p+q)*.5f+outwards*.12f; center.y=lot.center.y+Mathf.Min(8+height*.5f,lot.height-height*.5f-1);
            Vector3 left=center-along*width*.5f-Vector3.up*height*.5f, right=left+along*width;
            int n=verts.Count; verts.Add(left);verts.Add(right);verts.Add(right+Vector3.up*height);verts.Add(left+Vector3.up*height);
            uv.Add(new Vector2(0,0));uv.Add(new Vector2(1,0));uv.Add(new Vector2(1,1));uv.Add(new Vector2(0,1));
            Color data=new Color((seed%7)/6f, (seed%5)/4f,0,1); for(int i=0;i<4;i++) colors.Add(data);
            tris.Add(n);tris.Add(n+1);tris.Add(n+2);tris.Add(n);tris.Add(n+2);tris.Add(n+3);
            if(++count>=80) break;
        }
        if(count==0) {Object.Destroy(material);return;}
        var mesh=new Mesh {name="Original illuminated signs",indexFormat=IndexFormat.UInt32}; mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetColors(colors);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        var go=new GameObject("Times Square marquees");go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
    }
}
