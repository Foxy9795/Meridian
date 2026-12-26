using UnityEngine;
using System.Collections.Generic;
public class Runner : MonoBehaviour {
    Transform model; string previousMode = ""; float modeTime; readonly Dictionary<string,Quaternion> bind = new Dictionary<string,Quaternion>(); readonly Dictionary<string,Transform> joints = new Dictionary<string,Transform>();
    public Vector3 Wrist { get { Transform e; return joints.TryGetValue("Glove.001", out e) ? e.position : transform.position + transform.up * 1.3f; } }
    void Awake() {
        var prefab = Resources.Load<GameObject>("Runner");
        if (!prefab) return;
        model = Instantiate(prefab, transform).transform;
        foreach (var t in model.GetComponentsInChildren<Transform>()) if (!joints.ContainsKey(t.name)) { joints.Add(t.name,t); bind.Add(t.name,t.localRotation); }
        foreach (var renderer in model.GetComponentsInChildren<Renderer>()) foreach (var material in renderer.materials) { var shader = Resources.Load<Shader>("FlightSuit"); if (shader && (material.name.Contains("textile") || material.name.Contains("fabric"))) { material.shader = shader; material.SetFloat("_Glossiness", .18f); } else { shader = Shader.Find("Standard"); if (shader) material.shader = shader; } }
    }
    void Set(string name, float x, float y=0, float z=0) { Transform t; if (joints.TryGetValue(name,out t)) t.localRotation = Quaternion.Slerp(t.localRotation, bind[name] * Quaternion.Euler(x,y,z), 1f - Mathf.Exp(-14f * Time.deltaTime)); }
    public void Pose(string mode, float speed, float phase, Vector3 target) {
        if (!model) return;
        modeTime = mode == previousMode ? modeTime + Time.deltaTime : 0f; previousMode = mode;
        float settle = Mathf.SmoothStep(0, 1, Mathf.Clamp01(modeTime / .22f));
        float somersault = mode=="roll"?Mathf.SmoothStep(0,1,phase/.6f)*360f:0;
        var flip=Quaternion.AngleAxis(somersault,Vector3.right);
        model.localRotation=flip*bind[model.name];
        model.localPosition=Vector3.up*.96f-flip*(Vector3.up*.96f);
        float cycle = Mathf.Sin(phase * Mathf.Lerp(6, 11, Mathf.Clamp01(speed / 12f))); float a=0, b=0, la=0, lb=0, bend=0, pitch=0, roll=0, armSpread=10;
        switch (mode) {
            case "charge": pitch=38;la=-68;lb=-47;bend=79;a=42;b=35;break;
            case "run": a=cycle*48-15; b=-cycle*48-15; la=-cycle*48; lb=cycle*48; bend=12; pitch=8+Mathf.Abs(cycle)*3; roll=cycle*4; break;
            case "jump": a=Mathf.Lerp(-70,-135,settle); b=Mathf.Lerp(-45,-105,settle); la=Mathf.Lerp(-55,25,settle); lb=Mathf.Lerp(-40,-48,settle); bend=Mathf.Lerp(85,38,settle); pitch=Mathf.Lerp(28,-8,settle); break;
            case "fall": a=-50; b=-50; armSpread=52; la=18; lb=-15; roll=4*Mathf.Sin(phase*2); break;
            case "dive": pitch=70; a=-145; b=-145; la=10; lb=-10; break;
            case "glide": pitch=65; a=-45; b=-45; armSpread=80; la=8; lb=-8; roll=4*Mathf.Sin(phase*2); break;
            case "swing": a=-40-35*cycle; b=-155; la=18+cycle*23; lb=-51+cycle*18; bend=41; pitch=-11; roll=cycle*8;armSpread=26;break;
            case "zip": a=-154;b=-140;la=30;lb=-40;bend=40;pitch=38; break;
            case "wall": case "climb": a=-112+cycle*24; b=-112-cycle*24; la=cycle*32-12; lb=-cycle*32-12; bend=48; pitch=8; armSpread=32; roll=cycle*5; break;
            case "land": pitch=28*(1-settle*.35f); la=-52+settle*12; lb=-42+settle*10; bend=82-settle*20; a=-48+settle*12; b=-30; break;
            case "attack": a=-35; b=-125+25*Mathf.Sin(modeTime*12); pitch=20; roll=12*Mathf.Sin(modeTime*9); la=18; lb=-35; break;
            case "roll": pitch=25; la=-55; lb=-55; bend=90; a=-80; b=-80; break;
            default: a=4*Mathf.Sin(phase*2); b=-a; break;
        }
        Set("Torso",pitch,mode=="run" ? cycle*5 : 0,roll); Set("ArmL",a,0,-armSpread); Set("ArmR",b,0,armSpread); Set("ElbowL",mode=="run" ? -65-cycle*8 : mode=="wall"||mode=="climb" ? -55 : -22); Set("ElbowR",mode=="run" ? -65+cycle*8 : mode=="wall"||mode=="climb" ? -55 : -22); Set("LegL",la); Set("LegR",lb); Set("KneeL",bend+Mathf.Max(0,la*.85f)); Set("KneeR",bend+Mathf.Max(0,lb*.85f)); Set("Head",-pitch*.28f,0,-roll*.35f);
        if (mode == "swing" || mode == "zip") {
            Transform shoulder;
            if (joints.TryGetValue("ArmR", out shoulder)) {
                Vector3 from = Wrist - shoulder.position, to = target - shoulder.position;
                if (from.sqrMagnitude > .0001f && to.sqrMagnitude > .0001f)
                    shoulder.rotation = Quaternion.Slerp(shoulder.rotation, Quaternion.FromToRotation(from, to) * shoulder.rotation, 1f - Mathf.Exp(-18f * Time.deltaTime));
            }
        }
    }
}
