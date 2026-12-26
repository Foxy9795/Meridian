using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
public static class Forge {
 public static void Build(){
 Physics.simulationMode=SimulationMode.FixedUpdate;
 var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
 new GameObject("Meridian").AddComponent<Flight>();
 EditorSceneManager.SaveScene(s,"Assets/Manhattan.unity");
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(s.path,true)};
 PlayerSettings.companyName="Dawn Dispatch";PlayerSettings.productName="Meridian";
 PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
 PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
 PlayerSettings.runInBackground=true;PlayerSettings.usePlayerLog=true;
 PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
 PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
 var result=BuildPipeline.BuildPlayer(new[]{"Assets/Manhattan.unity"},"Build/Meridian.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
 Debug.Log("Build completed "+result.summary.result);
 if(result.summary.totalErrors!=0||result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
 }
}

