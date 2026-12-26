using UnityEngine;

public static class Cable {
    // Unilateral tether. Symmetric force kicks with a great-circle drift when taut.
    public static void Step(ref Vector3 p,ref Vector3 v,Vector3 a,float length,Vector3 force,float dt,bool arc=true){
        v+=force*(dt*.5f);
        Vector3 d=p-a;
        float r=d.magnitude;
        Vector3 n=d/Mathf.Max(.001f,r);
        if(arc && r>=length-.001f && Vector3.Dot(n,v)>=0){
            v=Vector3.ProjectOnPlane(v,n);
            float speed=v.magnitude;
            float theta=speed*dt/length;
            float c=Mathf.Cos(theta),s=Mathf.Sin(theta);
            p=a+length*(n*c+v.normalized*s);
            v=v*c-n*(speed*s);
        } else p+=v*dt;
        d=p-a;
        if(d.sqrMagnitude>=length*length-.0001f){
            n=d.normalized;
            p=a+n*length;
            v-=n*Mathf.Max(0,Vector3.Dot(v,n));
        }
        v+=force*(dt*.5f);
    }
}
