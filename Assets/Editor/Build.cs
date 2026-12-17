using UnityEditor; using UnityEngine; using UnityEditor.SceneManagement; using UnityEditor.Animations;
public class Build {
 static void Controller(){
  var clips=AssetDatabase.LoadAllAssetsAtPath("Assets/Resources/Personagens/Casual_Male.fbx");
  AnimationClip idle=null, walk=null;
  foreach(var a in clips){ var c=a as AnimationClip; if(c==null) continue;
    if(c.name.EndsWith("Idle")) idle=c; if(c.name.EndsWith("|Walk")||c.name=="Walk") walk=c;
    Debug.Log("CLIP "+c.name); }
  var ctrl=AnimatorController.CreateAnimatorControllerAtPath("Assets/Resources/PersonagemController.controller");
  ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
  var sm=ctrl.layers[0].stateMachine;
  var st=sm.AddState("Locomocao");
  var bt=new BlendTree(); bt.blendType=BlendTreeType.Simple1D; bt.blendParameter="Speed";
  bt.AddChild(idle,0f); bt.AddChild(walk,2.5f);
  var rapido=new ChildMotion{motion=walk,threshold=5.5f,timeScale=1.9f};
  var filhos=bt.children; System.Array.Resize(ref filhos,3); filhos[2]=rapido; bt.children=filhos;
  AssetDatabase.AddObjectToAsset(bt,ctrl);
  st.motion=bt; sm.defaultState=st;
  AssetDatabase.SaveAssets();
  Debug.Log("CONTROLLER idle="+(idle!=null)+" walk="+(walk!=null));
 }
 static void Cena(){Controller();var c=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  new GameObject("CidadeNova").AddComponent<CidadeNova>();
  var cam=new GameObject("Main Camera");cam.tag="MainCamera";cam.AddComponent<Camera>();cam.AddComponent<AudioListener>();
  System.IO.Directory.CreateDirectory("Assets/Scenes");EditorSceneManager.SaveScene(c,"Assets/Scenes/Main.unity");}
 public static void Linux(){Cena();
  PlayerSettings.productName="Cidade Nova RP";PlayerSettings.companyName="Rodrigo";
  PlayerSettings.bundleVersion="0.1";
  PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone,ScriptingImplementation.Mono2x);
  var r=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/Main.unity"},System.Environment.GetEnvironmentVariable("LINUX_SAIDA"),BuildTarget.StandaloneLinux64,BuildOptions.None);
  Debug.Log("BUILD_RESULTADO: "+r.summary.result+" erros="+r.summary.totalErrors);EditorApplication.Exit(r.summary.totalErrors==0?0:1);}
}
