using UnityEngine;
[RequireComponent(typeof(Camera))]
public class Optics:MonoBehaviour {
 Material image;
 void Awake(){GetComponent<Camera>().depthTextureMode=DepthTextureMode.Depth;image=new Material(Resources.Load<Shader>("Optics"));}
 void OnRenderImage(RenderTexture source,RenderTexture dest){Graphics.Blit(source,dest,image);}
 void OnDestroy(){Destroy(image);}
}
