using System.Collections.Generic;
using UnityEngine;

// A bounded, collider-free population sampled from the same segments as the roads.
public class StreetLife : MonoBehaviour {
    struct Road { public Vector3 a,b,dir; public float length,width; }
    sealed class Agent {
        public Transform root; public int road; public float along, speed, lane; public int direction; public bool car;
        public float phase, turnTimer; public Transform leftLeg, rightLeg, leftArm, rightArm;
    }
    readonly Dictionary<Vector2Int,List<int>> routes=new Dictionary<Vector2Int,List<int>>();
    readonly List<Road> roads = new List<Road>();
    readonly List<Agent> agents = new List<Agent>();
    readonly Dictionary<long,List<int>> junctions = new Dictionary<long,List<int>>();
    Material body, dark, skin, glass, wheel, carPaint;
    Material[] clothes, paints, skins; Material hair, tail, headlight, taxiSign;
    bool initialized;
    const int PedCount=16, CarCount=8;
    static long Key(Vector3 p) { unchecked { return ((long)Mathf.RoundToInt(p.x*2)<<32) ^ (uint)Mathf.RoundToInt(p.z*2); } }
    public void Register(Vector3 a, Vector3 b, float width) {
        Vector3 d=b-a; d.y=0; float length=d.magnitude;
        if(length<8 || width<=0) return;
        int i=roads.Count; roads.Add(new Road { a=a,b=b,dir=d/length,length=length,width=width });
        AddEnd(a,i); AddEnd(b,i);
        var key=Borough.Key((a+b)*.5f);
        if(!routes.TryGetValue(key,out var near))routes[key]=near=new List<int>();near.Add(i);
    }
    void AddEnd(Vector3 p,int road) { long key=Key(p); List<int> list; if(!junctions.TryGetValue(key,out list)) junctions[key]=list=new List<int>(); list.Add(road); }
    static Material Mat(string name,Color c,float smooth=0.1f) {
        var m=new Material(Shader.Find("Standard")); m.name=name; m.color=c; m.SetFloat("_Glossiness",smooth); m.enableInstancing=true; return m;
    }
    static Transform Part(Transform parent,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat) {
        GameObject obj=GameObject.CreatePrimitive(type); obj.transform.SetParent(parent,false); obj.transform.localPosition=pos; obj.transform.localScale=scale;
        var collider=obj.GetComponent<Collider>(); if(collider) Destroy(collider);
        obj.GetComponent<Renderer>().sharedMaterial=mat; return obj.transform;
    }
    void Initialize() {
        initialized=true;
        body=Mat("Pedestrian clothing",new Color(.26f,.30f,.32f)); dark=Mat("Street dark",new Color(.10f,.11f,.12f));
        skin=Mat("Pedestrian skin",new Color(.66f,.46f,.34f)); glass=Mat("Car glass",new Color(.16f,.25f,.28f),.65f);
        wheel=Mat("Tires",new Color(.075f,.075f,.075f)); carPaint=Mat("Vehicle paint",new Color(.37f,.40f,.38f),.65f);
        clothes=new[] { body, Mat("Jacket blue",new Color(.12f,.25f,.37f)), Mat("Jacket rust",new Color(.48f,.22f,.14f)), Mat("Jacket cream",new Color(.72f,.68f,.57f)), Mat("Jacket olive",new Color(.26f,.34f,.23f)), Mat("Jacket burgundy",new Color(.37f,.14f,.20f)) };
        paints=new[] { carPaint, Mat("Taxi yellow",new Color(1f,.63f,.05f),.5f), Mat("Car blue",new Color(.13f,.28f,.39f),.6f), Mat("Car red",new Color(.55f,.12f,.10f),.6f), Mat("Car ivory",new Color(.72f,.72f,.66f),.6f) };
        skins=new[] { skin, Mat("Skin warm",new Color(.48f,.29f,.20f)), Mat("Skin deep",new Color(.27f,.16f,.12f)), Mat("Skin light",new Color(.78f,.60f,.48f)) };
        hair=Mat("Hair",new Color(.08f,.065f,.055f)); tail=Mat("Tail lights",new Color(.8f,.035f,.02f)); headlight=Mat("Headlights",new Color(.9f,.88f,.68f)); taxiSign=Mat("Taxi sign",new Color(1f,.83f,.24f));
        for(int i=0;i<PedCount+CarCount;i++) {
            bool car=i>=PedCount; GameObject go=new GameObject(car?"Civilian vehicle":"Pedestrian"); go.transform.SetParent(transform,false);
            var agent=new Agent { root=go.transform,car=car,road=-1,phase=i*1.37f,speed=car?Random.Range(7f,12f):Random.Range(1.0f,1.8f),direction=i%2==0?1:-1,lane=i%2==0?1:-1 };
            if(car) {
                int variant=(i-PedCount)%paints.Length; var paint=paints[variant];
                Part(go.transform,PrimitiveType.Cube,new Vector3(0,.59f,0),new Vector3(1.8f,.52f,4.15f),paint);
                Part(go.transform,PrimitiveType.Cube,new Vector3(0,.91f,-.22f),new Vector3(1.62f,.37f,2.25f),paint);
                Part(go.transform,PrimitiveType.Cube,new Vector3(0,1.11f,-.22f),new Vector3(1.51f,.33f,1.85f),glass);
                Part(go.transform,PrimitiveType.Cube,new Vector3(0,1.31f,-.22f),new Vector3(1.55f,.09f,1.95f),paint);
                for(int side=-1;side<=1;side+=2) {
                    Part(go.transform,PrimitiveType.Cube,new Vector3(side*.59f,.65f,-2.09f),new Vector3(.42f,.16f,.05f),tail);
                    Part(go.transform,PrimitiveType.Cube,new Vector3(side*.59f,.65f,2.09f),new Vector3(.42f,.16f,.05f),headlight);
                    for(int end=-1;end<=1;end+=2) {
                        var tire=Part(go.transform,PrimitiveType.Cylinder,new Vector3(side*.91f,.31f,end*1.3f),new Vector3(.58f,.13f,.58f),wheel); tire.localRotation=Quaternion.Euler(0,0,90);
                    }
                }
                if(variant==1) Part(go.transform,PrimitiveType.Cube,new Vector3(0,1.43f,-.18f),new Vector3(.5f,.16f,.3f),taxiSign);
            } else {
                Material clothing=clothes[i%clothes.Length], complexion=skins[(i/2)%skins.Length];
                float breadth=i%3==0?.53f:.45f; float height=i%4==0?.75f:.66f;
                Part(go.transform,PrimitiveType.Capsule,new Vector3(0,1.18f,0),new Vector3(breadth,height*.55f,.29f),clothing);
                Part(go.transform,PrimitiveType.Sphere,new Vector3(0,1.73f,0),new Vector3(.28f,.32f,.27f),complexion);
                Part(go.transform,PrimitiveType.Sphere,new Vector3(0,1.84f,-.025f),new Vector3(.29f,.16f,.28f),hair);
                agent.leftLeg=new GameObject("Left leg").transform; agent.leftLeg.SetParent(go.transform,false); agent.leftLeg.localPosition=new Vector3(-.12f,.81f,0);
                agent.rightLeg=new GameObject("Right leg").transform; agent.rightLeg.SetParent(go.transform,false); agent.rightLeg.localPosition=new Vector3(.12f,.81f,0);
                foreach(var leg in new[]{agent.leftLeg,agent.rightLeg}) { Part(leg,PrimitiveType.Capsule,new Vector3(0,-.36f,0),new Vector3(.18f,.4f,.20f),dark); Part(leg,PrimitiveType.Cube,new Vector3(0,-.73f,.055f),new Vector3(.19f,.14f,.32f),hair); }
                agent.leftArm=new GameObject("Left arm").transform; agent.leftArm.SetParent(go.transform,false); agent.leftArm.localPosition=new Vector3(-breadth*.56f,1.43f,0);
                agent.rightArm=new GameObject("Right arm").transform; agent.rightArm.SetParent(go.transform,false); agent.rightArm.localPosition=new Vector3(breadth*.56f,1.43f,0);
                foreach(var arm in new[]{agent.leftArm,agent.rightArm}) { Part(arm,PrimitiveType.Capsule,new Vector3(0,-.27f,0),new Vector3(.14f,.30f,.16f),clothing); Part(arm,PrimitiveType.Sphere,new Vector3(0,-.55f,0),new Vector3(.14f,.14f,.14f),complexion); }
            }
            agents.Add(agent);
        }
    }
    void PlaceNear(Agent a,Vector3 player) {
        int best=-1; float bestScore=float.MaxValue;
        var key=Borough.Key(player);
        for(int k=0;k<18;k++) {
            Vector2Int offset=k<6?Vector2Int.zero:new Vector2Int(Random.Range(-1,2),Random.Range(-1,2));
            if(!routes.TryGetValue(key+offset,out var options))continue;
            int i=options[Random.Range(0,options.Count)]; Road r=roads[i]; Vector3 mid=(r.a+r.b)*.5f; float distance=(mid-player).sqrMagnitude; float score=Mathf.Abs(distance-2600)+Random.value*700;
            if(score<bestScore) {bestScore=score;best=i;} }
        if(best<0) {a.root.gameObject.SetActive(false);a.road=-1;return;} a.road=best; Road road=roads[best];
        a.along=Mathf.Clamp(Vector3.Dot(player-road.a,road.dir)+Random.Range(-55f,55f),2,road.length-2);
        a.root.gameObject.SetActive(true); UpdatePosition(a,0);
    }
    void AdvanceJunction(Agent a) {
        Road old=roads[a.road]; Vector3 end=a.direction>0?old.b:old.a; List<int> options;
        if(!junctions.TryGetValue(Key(end),out options) || options.Count<2) { a.direction=-a.direction; a.along=Mathf.Clamp(a.along,0,old.length); return; }
        int chosen=a.road; float best=-999;
        Vector3 forward=old.dir*a.direction;
        foreach(int index in options) { if(index==a.road) continue; Road next=roads[index]; bool start=(next.a-end).sqrMagnitude<(next.b-end).sqrMagnitude;
            Vector3 heading=next.dir*(start?1:-1); float score=Vector3.Dot(forward,heading)*.7f+Random.value;
            if(score>best) {best=score;chosen=index;} }
        if(chosen==a.road) {a.direction=-a.direction;return;}
        Road r=roads[chosen]; bool fromStart=(r.a-end).sqrMagnitude<(r.b-end).sqrMagnitude;
        a.road=chosen; a.direction=fromStart?1:-1; a.along=fromStart?0:r.length;
    }
    void UpdatePosition(Agent a,float dt) {
        Road r=roads[a.road]; Vector3 right=new Vector3(r.dir.z,0,-r.dir.x);
        float offset=a.car ? Mathf.Min(r.width*.23f,3.2f)*a.direction : (r.width*.5f+1.3f)*a.lane;
        Vector3 pos=r.a+r.dir*a.along+right*offset; pos.y+=a.car?.05f:.03f;
        a.root.position=pos; Quaternion rot=Quaternion.LookRotation(r.dir*a.direction,Vector3.up);
        a.root.rotation=dt>0?Quaternion.Slerp(a.root.rotation,rot,Mathf.Min(1,dt*5)):rot;
        if(!a.car && a.leftLeg) { float walk=Mathf.Sin(a.phase)*28; a.leftLeg.localRotation=Quaternion.Euler(walk,0,0); a.rightLeg.localRotation=Quaternion.Euler(-walk,0,0); a.leftArm.localRotation=Quaternion.Euler(-walk*.65f,0,0); a.rightArm.localRotation=Quaternion.Euler(walk*.65f,0,0); }
    }
    public void Tick(Vector3 player,float dt) {
        if(roads.Count==0) return; if(!initialized) Initialize(); dt=Mathf.Clamp(dt,0,.1f);
        for(int i=0;i<agents.Count;i++) {
            Agent a=agents[i]; if(a.road<0 || (a.root.position-new Vector3(player.x,0,player.z)).sqrMagnitude>180*180) { PlaceNear(a,player); continue; }
            float speed=a.speed; Vector3 forward=roads[a.road].dir*a.direction; Vector3 delta=player-a.root.position; float ahead=Vector3.Dot(delta,forward);
            if(ahead>0 && ahead<(a.car?10:2) && (delta-forward*ahead).sqrMagnitude<(a.car?5:1)) speed*=a.car?.12f:.3f;
            for(int j=0;j<i;j++) { Agent other=agents[j]; if(other.car!=a.car || other.road!=a.road || other.direction!=a.direction) continue;
                float separation=(other.along-a.along)*a.direction; if(separation>0 && separation<(a.car?8:1.1f) && Mathf.Abs(other.lane-a.lane)<.1f) speed*=.25f; }
            a.phase+=dt*speed*5; a.along+=a.direction*speed*dt;
            if(a.along<0 || a.along>roads[a.road].length) AdvanceJunction(a);
            UpdatePosition(a,dt);
        }
    }
    void OnDestroy() { if(body) Destroy(body); if(dark) Destroy(dark); if(skin) Destroy(skin); if(glass) Destroy(glass); if(wheel) Destroy(wheel); if(carPaint) Destroy(carPaint); if(clothes!=null) foreach(var m in clothes) if(m && m!=body) Destroy(m); if(paints!=null) foreach(var m in paints) if(m && m!=carPaint) Destroy(m); if(skins!=null) foreach(var m in skins) if(m && m!=skin) Destroy(m); if(hair) Destroy(hair); if(tail) Destroy(tail); if(headlight) Destroy(headlight); if(taxiSign) Destroy(taxiSign); }
}

