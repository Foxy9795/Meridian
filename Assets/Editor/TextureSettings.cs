using UnityEditor;
public class TextureSettings:AssetPostprocessor {
 void OnPreprocessTexture(){
  if(!assetPath.StartsWith("Assets/Resources/"))return;
  var imp=(TextureImporter)assetImporter;imp.mipmapEnabled=true;
  imp.anisoLevel=4;imp.maxTextureSize=assetPath.EndsWith("Sky.jpg")?4096:1024;
  if(assetPath.EndsWith("Normal.jpg"))imp.sRGBTexture=false;
 }
}
