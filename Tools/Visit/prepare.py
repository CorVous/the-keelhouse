from pathlib import Path
here=Path('Tools/Visit')
up=Path('Tools/UpperVisit/UpperVisit.cs.txt').read_text(encoding='utf-8-sig')
s=up.replace('The high watch','The things we carry').replace('Tools/UpperVisit/Upper.bin','Tools/Visit/Freight.bin').replace('"Watch "',' "Carried "').replace('upper','carried').replace('Upper','Carried').replace('1.45f,5f','1.05f,3.4f').replace('.025f,new Renderer', '.030f,new Renderer')
(here/'Carried.cs.txt').write_text(s,encoding='utf8')
code='''var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(active.path!="Assets/Scenes/Keelhouse.unity"||active.isDirty||UnityEngine.SceneManagement.SceneManager.sceneCount!=1||Lightmapping.isRunning||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isUpdating||EditorApplication.isCompiling||BuildPipeline.isBuildingPlayer)return "Editor busy";
var report="Tools/Visit/Output/install.txt";
var roots=new[]{"Harbour visit","Carried measures","Eleven wet trades","Work over water","The high watch","Outside workshops","The things we carry"};
var present=active.GetRootGameObjects().Where(g=>roots.Contains(g.name)).ToArray();
if(present.Length>0)return "Existing visit";
var calls=new[]{"Keelhouse.BuildHarbourVisit","Keelhouse.BuildInlayVisit","BelowWorks.Apply","PierVisit.Apply"};
var methods=calls.Select(s=>{
 var tokens=s.Split('.');
 var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Nightjar."+tokens[0])).First(t=>t!=null);
 return type.GetMethod(tokens[1],System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public);
}).ToArray();
if(methods.Any(m=>m==null))return "Missing authoring code";
var log=new List<string>();
void Record(string line){log.Add(line);System.IO.File.WriteAllLines(report,log);}
'''
for i,script in enumerate([up,Path('Tools/FleeceVisit/FleeceVisit.cs.txt').read_text(encoding='utf-8-sig'),s]):
 code+='string Mount'+str(i)+'(){\n'+script.replace('||scene.isDirty','')+'\n}\n'
code+='''
try{
 for(int j=0;j<methods.Length;j++){
  Physics.SyncTransforms();
  var m=methods[j];m.Invoke(null,m.GetParameters().Select(a=>a.DefaultValue).ToArray());
  Record(calls[j]+" OK");
 }
 foreach(var mount in new Func<string>[]{Mount0,Mount1,Mount2}){
  var result=mount();Record(result);
  if(!result.Contains(" triangles"))return "Stop "+result;
 }
 Physics.SyncTransforms();AssetDatabase.SaveAssets();
 foreach(var name in roots){
  var g=active.GetRootGameObjects().Single(o=>o.name==name);
  var filters=g.GetComponentsInChildren<MeshFilter>(true);
  if(filters.Length==0||filters.Any(f=>!f.sharedMesh||!AssetDatabase.Contains(f.sharedMesh)||!f.GetComponent<MeshRenderer>()||!f.GetComponent<MeshRenderer>().sharedMaterial))return "Missing meshes "+name;
  Record(name+" "+filters.Length+" "+filters.Sum(f=>f.sharedMesh.triangles.Length/3));
 }
 Record("Checked");return new{active.isDirty,log};
}catch(Exception e){Record("Failed "+e.GetBaseException().ToString());return log.Last();}
'''
(here/'Install.cs.txt').write_text(code,encoding='utf8')

