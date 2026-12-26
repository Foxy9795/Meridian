using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class Gardens {
    sealed class Batch {
        public List<Vector3> v=new List<Vector3>(); public List<Color> c=new List<Color>(); public List<int> t=new List<int>();
        public void Triangle(Vector3 a,Vector3 b,Vector3 d,Color color) { int n=v.Count; v.Add(a);v.Add(b);v.Add(d); c.Add(color);c.Add(color);c.Add(color); t.Add(n);t.Add(n+1);t.Add(n+2); }
        public void Quad(Vector3 a,Vector3 b,Vector3 d,Vector3 e,Color color) { Triangle(a,b,d,color);Triangle(a,d,e,color); }
        public void Box(Vector3 p,float width,float height,Color color) {
            float h=width*.5f; Vector3 a=p+new Vector3(-h,0,-h),b=p+new Vector3(h,0,-h),d=p+new Vector3(h,0,h),e=p+new Vector3(-h,0,h),up=Vector3.up*height;
            Quad(b,a,a+up,b+up,color); Quad(d,b,b+up,d+up,color); Quad(e,d,d+up,e+up,color); Quad(a,e,e+up,a+up,color);
        }
        public void Branch(Vector3 a,Vector3 b,float r0,float r1,Color color) {
            Vector3 axis=(b-a).normalized; Vector3 side=Vector3.Cross(axis,Vector3.forward);
            if(side.sqrMagnitude<.01f) side=Vector3.Cross(axis,Vector3.right);
            side.Normalize(); Vector3 other=Vector3.Cross(axis,side);
            const int sides=5;
            for(int i=0;i<sides;i++) {
                float t=i*Mathf.PI*2/sides, u=(i+1)*Mathf.PI*2/sides;
                Vector3 x=side*Mathf.Cos(t)+other*Mathf.Sin(t), y=side*Mathf.Cos(u)+other*Mathf.Sin(u);
                Quad(a+x*r0,a+y*r0,b+y*r1,b+x*r1,color*(i%2==0?1f:.86f));
            }
        }
        // Several overlapping rounded lobes break the silhouette into a natural canopy.
        public void Crown(Vector3 center,float radius,float height,Color color,float phase) {
            const int sides=7; const int bands=4;
            for(int j=0;j<bands;j++) {
                float lat0=-Mathf.PI*.5f+j*Mathf.PI/bands,lat1=-Mathf.PI*.5f+(j+1)*Mathf.PI/bands;
                for(int i=0;i<sides;i++) {
                    float a=phase+i*Mathf.PI*2/sides,b=phase+(i+1)*Mathf.PI*2/sides;
                    float variation=1+.10f*Mathf.Sin(i*4.1f+phase*3+j*.7f);
                    Vector3 p0=center+new Vector3(Mathf.Cos(a)*Mathf.Cos(lat0)*radius*variation,Mathf.Sin(lat0)*height*.5f,Mathf.Sin(a)*Mathf.Cos(lat0)*radius*variation);
                    Vector3 p1=center+new Vector3(Mathf.Cos(b)*Mathf.Cos(lat0)*radius,Mathf.Sin(lat0)*height*.5f,Mathf.Sin(b)*Mathf.Cos(lat0)*radius);
                    Vector3 p2=center+new Vector3(Mathf.Cos(b)*Mathf.Cos(lat1)*radius,Mathf.Sin(lat1)*height*.5f,Mathf.Sin(b)*Mathf.Cos(lat1)*radius);
                    Vector3 p3=center+new Vector3(Mathf.Cos(a)*Mathf.Cos(lat1)*radius*variation,Mathf.Sin(lat1)*height*.5f,Mathf.Sin(a)*Mathf.Cos(lat1)*radius*variation);
                    Color shade=color*(.83f+.17f*(j+1)/bands); Quad(p0,p1,p2,p3,shade);
                }
            }
        }
        public Mesh Mesh(string name) { var m=new Mesh { name=name,indexFormat=IndexFormat.UInt32 }; m.SetVertices(v);m.SetColors(c);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();m.UploadMeshData(true);return m; }
    }
    public static void Tick(Vector3 player) { } // Static cell batches need no per-frame update.
    public static void Create(Mesh parkMesh) {
        var root=new GameObject("Gardens and water");
        var vegetation=Resources.Load<Shader>("GardenLeaves");
        if(vegetation==null) vegetation=Shader.Find("Standard");
        var leafMat=new Material(vegetation) { name="Garden foliage" };
        if(parkMesh!=null) {
            Vector3[] v=parkMesh.vertices; int[] tris=parkMesh.triangles; var cells=new Dictionary<long,Batch>(); var random=new System.Random(91837); int treeCount=0;
            for(int i=0;i+2<tris.Length;i+=3) {
                Vector3 a=v[tris[i]],b=v[tris[i+1]],c=v[tris[i+2]]; float area=Vector3.Cross(b-a,c-a).magnitude*.5f;
                int count=Mathf.Min(1000,Mathf.FloorToInt(area/235f+(float)random.NextDouble()));
                for(int j=0;j<count;j++) {
                    float u=(float)random.NextDouble(),w=(float)random.NextDouble(); if(u+w>1){u=1-u;w=1-w;}
                    Vector3 p=a+(b-a)*u+(c-a)*w; p.y+=.03f;
                    int cx=Mathf.FloorToInt(p.x/128),cz=Mathf.FloorToInt(p.z/128); long key=((long)cx<<32)^(uint)cz; Batch batch;
                    if(!cells.TryGetValue(key,out batch)) cells[key]=batch=new Batch();
                    float scale=Mathf.Lerp(.75f,1.4f,(float)random.NextDouble());
                    if(treeCount<5200 && random.NextDouble()<.105) {
                        treeCount++;
                        float trunk=4.1f*scale; Color bark=new Color(.27f,.22f,.17f);
                        batch.Branch(p,p+Vector3.up*(trunk*1.3f),.24f*scale,.09f*scale,bark);
                        Color leaves=Color.Lerp(new Color(.18f,.27f,.13f),new Color(.34f,.39f,.19f),(float)random.NextDouble());
                        float phase=(float)random.NextDouble()*6.28f;
                        for(int branch=0;branch<4;branch++) {
                            float angle=phase+branch*Mathf.PI*.5f;
                            Vector3 tip=p+new Vector3(Mathf.Cos(angle)*1.5f*scale,trunk*(.9f+branch*.06f),Mathf.Sin(angle)*1.5f*scale);
                            batch.Branch(p+Vector3.up*(trunk*.48f),tip,.12f*scale,.04f*scale,bark);
                            batch.Crown(tip,1.55f*scale,2.7f*scale,leaves*(.9f+branch*.025f),phase+branch);
                        }
                        batch.Crown(p+Vector3.up*(trunk*1.3f),1.8f*scale,3.1f*scale,leaves,phase);
                    } else {
                        float h=Mathf.Lerp(.22f,.55f,(float)random.NextDouble()); Color grass=new Color(.31f,.38f,.16f);
                        batch.Quad(p+Vector3.left*.18f,p+Vector3.right*.18f,p+Vector3.up*h+Vector3.right*.05f,p+Vector3.up*h+Vector3.left*.05f,grass);
                        batch.Quad(p+Vector3.back*.18f,p+Vector3.forward*.18f,p+Vector3.up*h+Vector3.forward*.05f,p+Vector3.up*h+Vector3.back*.05f,grass);
                    }
                }
            }
            foreach(var pair in cells) {
                var go=new GameObject("Park vegetation");go.transform.SetParent(root.transform,false);
                go.AddComponent<MeshFilter>().sharedMesh=pair.Value.Mesh("Park cell vegetation"); var renderer=go.AddComponent<MeshRenderer>(); renderer.sharedMaterial=leafMat; renderer.shadowCastingMode=ShadowCastingMode.On; renderer.receiveShadows=true;
            }
        }
        var waterShader=Resources.Load<Shader>("GardenWater"); if(waterShader==null) waterShader=Shader.Find("Standard");
        var water=new GameObject("River water"); water.transform.SetParent(root.transform,false);
        var mesh=new Mesh { name="Water plane" }; mesh.vertices=new[]{new Vector3(-10000,-.55f,-12000),new Vector3(-10000,-.55f,20000),new Vector3(10000,-.55f,20000),new Vector3(10000,-.55f,-12000)};
        mesh.triangles=new[]{0,1,2,0,2,3}; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        water.AddComponent<MeshFilter>().sharedMesh=mesh; var wr=water.AddComponent<MeshRenderer>(); wr.sharedMaterial=new Material(waterShader){name="Water surface"};wr.shadowCastingMode=ShadowCastingMode.Off;wr.receiveShadows=true;
    }
}

