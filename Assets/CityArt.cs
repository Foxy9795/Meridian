using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Builds one world-space draw mesh per streaming cell. Vertex colours encode facade palette;
// UVs are measured in metres so the shader can render windows without extra geometry.
public static class CityArt
{
    static Material surface;
    public static Material Surface {
        get {
            if (surface == null) {
                var shader = Resources.Load<Shader>("ArtCity");
                if (shader == null) shader = Shader.Find("Standard");
                surface = new Material(shader) { name = "City shared surface", enableInstancing = true };
                var brick=Resources.Load<Texture2D>("Brick"); var stone=Resources.Load<Texture2D>("Stone"); var sky=Resources.Load<Texture2D>("Sky");
                if(brick) surface.SetTexture("_Brick",brick); if(stone) surface.SetTexture("_Stone",stone); if(sky) surface.SetTexture("_Sky",sky);
            }
            return surface;
        }
    }
    static readonly Color[] palette = {
        new Color(.66f,.58f,.48f), new Color(.51f,.48f,.43f), new Color(.59f,.49f,.40f),
        new Color(.45f,.49f,.49f), new Color(.72f,.66f,.56f), new Color(.43f,.40f,.37f)
    };
    sealed class Builder {
        public readonly List<Vector3> v = new List<Vector3>();
        public readonly List<Vector2> uv = new List<Vector2>();
        public readonly List<Color> c = new List<Color>();
        public readonly List<int> t = new List<int>();
        public void Quad(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Color col, Vector2 size, bool facade) {
            int n = v.Count; v.Add(a); v.Add(b); v.Add(d); v.Add(e);
            // Negative UV y marks roofs and details as solid.
            float y = facade ? size.y : -1;
            uv.Add(new Vector2(0, facade ? 0 : -1)); uv.Add(new Vector2(size.x, facade ? 0 : -1));
            uv.Add(new Vector2(size.x,y)); uv.Add(new Vector2(0,y));
            for (int i=0;i<4;i++) c.Add(col);
            t.Add(n); t.Add(n+1); t.Add(n+2); t.Add(n); t.Add(n+2); t.Add(n+3);
        }
        public void Box(Vector3 center, float w, float h, float dep, Color col) {
            float x=w*.5f,z=dep*.5f; Vector3 a=center+new Vector3(-x,0,-z), b=center+new Vector3(x,0,-z), d=center+new Vector3(x,0,z), e=center+new Vector3(-x,0,z), up=Vector3.up*h;
            Quad(b,a,a+up,b+up,col,Vector2.one,false); Quad(d,b,b+up,d+up,col,Vector2.one,false); Quad(e,d,d+up,e+up,col,Vector2.one,false); Quad(a,e,e+up,a+up,col,Vector2.one,false); Quad(a+up,e+up,d+up,b+up,col,Vector2.one,false);
        }
        public void Prism(Vector3[] p, Vector3 center, float bottom, float top, float scale, Color col, bool windows) {
            int count=p.Length;
            for(int i=0;i<count;i++) {
                Vector3 a=Vector3.LerpUnclamped(center,p[i],scale), b=Vector3.LerpUnclamped(center,p[(i+1)%count],scale);
                a.y=bottom; b.y=bottom; Vector3 up=Vector3.up*(top-bottom);
                Quad(a,b,b+up,a+up,col,new Vector2(Vector3.Distance(a,b),top-bottom),windows);
            }
            // Ear clipping supports concave footprints; each cap vertex shares one roof normal.
            int first=v.Count; var ring=new List<int>(); float area=0;
            for(int i=0;i<count;i++) {
                Vector3 q=Vector3.LerpUnclamped(center,p[i],scale); q.y=top;
                v.Add(q); uv.Add(new Vector2(0,-1)); c.Add(col*.83f); ring.Add(i);
                Vector3 next=p[(i+1)%count]; area+=p[i].x*next.z-next.x*p[i].z;
            }
            if(area>0) ring.Reverse(); // clockwise in XZ gives an upward-facing cap
            int guard=count*count;
            while(ring.Count>2 && guard-->0) {
                bool found=false;
                for(int j=0;j<ring.Count;j++) {
                    int ia=ring[(j+ring.Count-1)%ring.Count], ib=ring[j], ic=ring[(j+1)%ring.Count];
                    Vector3 a=v[first+ia], q=v[first+ib], d=v[first+ic];
                    if(Cross(a,q,d)>=-0.0001f) continue;
                    bool inside=false;
                    for(int k=0;k<ring.Count;k++) { int ix=ring[k]; if(ix==ia||ix==ib||ix==ic) continue;
                        Vector3 test=v[first+ix];
                        if(Cross(a,q,test)<=0 && Cross(q,d,test)<=0 && Cross(d,a,test)<=0) {inside=true;break;}
                    }
                    if(inside) continue;
                    t.Add(first+ia); t.Add(first+ib); t.Add(first+ic); ring.RemoveAt(j); found=true; break;
                }
                if(!found) break;
            }
        }
        static float Cross(Vector3 a, Vector3 b, Vector3 c) { return (b.x-a.x)*(c.z-a.z)-(b.z-a.z)*(c.x-a.x); }
        public void Street(Vector3[] p, float ground, Color col, int seed, float height) {
            Color metal=new Color(.18f,.19f,.19f,1), glass=new Color(.15f,.21f,.23f,1);
            for(int i=0;i<p.Length;i++) {
                Vector3 a=p[i], d=p[(i+1)%p.Length]; Vector3 edge=d-a; edge.y=0; float len=edge.magnitude;
                if(len<5) continue;
                Vector3 dir=edge/len, outward=Vector3.Cross(dir,Vector3.up); a.y=ground; d.y=ground;
                // Limestone lintel and upright metal storefront frames.
                Vector3 aa=a+outward*.13f, dd=d+outward*.13f;
                Quad(aa+Vector3.up*3.7f,dd+Vector3.up*3.7f,dd+Vector3.up*4.02f,aa+Vector3.up*4.02f,col*.75f,Vector2.one,false);
                int bays=Mathf.Max(1,Mathf.FloorToInt(len/4.5f));
                for(int j=0;j<=bays;j++) {
                    Vector3 x=Vector3.Lerp(aa,dd,(float)j/bays);
                    Quad(x-dir*.045f,x+dir*.045f,x+dir*.045f+Vector3.up*3.7f,x-dir*.045f+Vector3.up*3.7f,metal,Vector2.one,false);
                }
                if(i==0 && len>8) {
                    Vector3 mid=(aa+dd)*.5f+outward*.035f; float half=1.2f;
                    Quad(mid-dir*half,mid+dir*half,mid+dir*half+Vector3.up*3.1f,mid-dir*half+Vector3.up*3.1f,glass,Vector2.one,false);
                    for(int k=-1;k<=1;k++) { Vector3 x=mid+dir*(k*half); Quad(x-dir*.045f,x+dir*.045f,x+dir*.045f+Vector3.up*3.1f,x-dir*.045f+Vector3.up*3.1f,metal,Vector2.one,false); }
                    Quad(mid-dir*half+Vector3.up*3.02f,mid+dir*half+Vector3.up*3.02f,mid+dir*half+Vector3.up*3.12f,mid-dir*half+Vector3.up*3.12f,metal,Vector2.one,false);
                }
                // A restrained exterior fire escape on a subset of older buildings.
                if(i==1 && seed%5==0 && height>18 && len>9) {
                    Vector3 mid=(a+d)*.5f; int floors=Mathf.Min(8,Mathf.FloorToInt((height-3)/3.5f));
                    for(int f=1;f<=floors;f++) { float y=f*3.5f; Vector3 x=mid+Vector3.up*y;
                        Quad(x-dir*1.35f+outward*.1f,x-dir*1.35f+outward*1.25f,x+dir*1.35f+outward*1.25f,x+dir*1.35f+outward*.1f,metal,Vector2.one,false);
                        Vector3 rail=x+outward*1.2f; Quad(rail-dir*1.35f+Vector3.up*.9f,rail+dir*1.35f+Vector3.up*.9f,rail+dir*1.35f+Vector3.up*.98f,rail-dir*1.35f+Vector3.up*.98f,metal,Vector2.one,false);
                        for(int k=-1;k<=1;k++) { Vector3 z=rail+dir*(k*1.3f); Quad(z-dir*.025f,z+dir*.025f,z+dir*.025f+Vector3.up*.95f,z-dir*.025f+Vector3.up*.95f,metal,Vector2.one,false); }
                    }
                }
            }
        }
        public void Tank(Vector3 center, Color col) {
            const int n=8; var ring=new Vector3[n];
            for(int i=0;i<n;i++) { float angle=-i*Mathf.PI*2/n; ring[i]=center+new Vector3(Mathf.Cos(angle)*1.25f,0,Mathf.Sin(angle)*1.25f); }
            Prism(ring,center,center.y+1,center.y+4,1,col,false);
            Box(center+new Vector3(-.8f,0,0),.16f,1,.16f,col); Box(center+new Vector3(.8f,0,0),.16f,1,.16f,col);

        }
    }
    public static Mesh Build(List<Lot> lots, int lod) {
        var b=new Builder();
        if (lots != null) foreach(var lot in lots) {
            if(lot == null || lot.points == null || lot.points.Length < 3 || lot.height <= 0) continue;
            int seed=lot.id & 0x7fffffff; Color col=palette[seed%palette.Length]; col.a=(seed%3+1)*.25f;
            float ground=lot.center.y, h=lot.height;
            // Setback massing breaks up the skyline and gives tall buildings recognisable profiles.
            bool setback=h>42 && (seed%3 != 0 || lot.landmark != 0);
            float shoulder=setback ? h*(lot.landmark != 0 ? .72f : .78f) : h;
            b.Prism(lot.points,lot.center,ground,ground+shoulder,1,col,true);
            if(setback) b.Prism(lot.points,lot.center,ground+shoulder,ground+h,.73f,col,true);
            if(h<180 && lot.points.Length>=4 && seed%3==0)
                b.Box(new Vector3(lot.center.x,ground+h,lot.center.z),3.5f,2.2f,3f,col*.63f);
            if(lod>0) {
                // Fine cornices and a rooftop mechanical enclosure provide depth at walking distance.
                b.Prism(lot.points,lot.center,ground+shoulder-.35f,ground+shoulder+.25f,1.015f,col*.78f,false);
                if(setback) b.Prism(lot.points,lot.center,ground+h-.3f,ground+h+.25f,.745f,col*.8f,false);
                
                if(lod>1) b.Street(lot.points,ground,col,seed,h);
                if(lod>1 && h<100) {
                    if(seed%4==0) b.Tank(new Vector3(lot.center.x-2,ground+h,lot.center.z),col*.7f);
                    b.Box(new Vector3(lot.center.x+2,ground+h,lot.center.z+1),1.2f,1.4f,1.2f,col*.55f);
                    if(seed%3==0) { b.Box(new Vector3(lot.center.x-1,ground+h,lot.center.z-2),2.2f,1.2f,1.4f,col*.65f); b.Box(new Vector3(lot.center.x-1,ground+h+1.2f,lot.center.z-2),1.4f,.15f,.8f,col*.4f); }
                }
            }
            if(lot.landmark != 0) {
                float y=ground+h;
                if(lot.landmark==1) { b.Prism(lot.points,lot.center,y,y+11,.48f,col,false); b.Prism(lot.points,lot.center,y+11,y+25,.27f,col,false); b.Box(new Vector3(lot.center.x,y+25,lot.center.z),1.5f,55,1.5f,col*.8f); }
                else if(lot.landmark==2) { b.Prism(lot.points,lot.center,y,y+9,.48f,col*.9f,false); b.Prism(lot.points,lot.center,y+9,y+20,.3f,col*.9f,false); b.Box(new Vector3(lot.center.x,y+20,lot.center.z),1.3f,36,1.3f,col); }
                else { b.Prism(lot.points,lot.center,y,y+8,.55f,col,false); b.Box(new Vector3(lot.center.x,y+8,lot.center.z),1.5f,116,1.5f,col*.8f); }
            }
        }
        var mesh=new Mesh { name="City cell LOD "+lod, indexFormat=IndexFormat.UInt32 };
        mesh.SetVertices(b.v); mesh.SetUVs(0,b.uv); mesh.SetColors(b.c); mesh.SetTriangles(b.t,0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }
}

