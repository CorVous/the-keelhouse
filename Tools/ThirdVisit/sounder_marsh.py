from sounder_prepare import o,t
s=(t/'FiddlerBefore.cs.txt').read_text(encoding='utf-8-sig')
pre=s[:s.index('Vector3 D(')].replace('FiddlerBefore','SounderMarsh')
body='''try{
 var sd=sc.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<MonoBehaviour>()).FirstOrDefault(x=>x&&x.GetType().Name=="VRCSceneDescriptor");
 if(sd){
   var field=sd.GetType().GetField("spawns");
   if(field!=null)foreach(var pose in (Transform[])field.GetValue(sd))if(pose)report.Add(string.Join("\\t","Start",pose.position,pose.forward,-pose.right));
 }
 foreach(var f in filters){
  var r=f.GetComponent<MeshRenderer>();
  var center=r.bounds.center;
  if(f.name.StartsWith("Bloom Red fen")||f.name.Contains("burrows")||f.name.Contains("Reed island")||f.name.Contains("Reed beds")||
    (r.enabled&&f.gameObject.activeInHierarchy&&center.y<26&&center.y> -8&&center.x>-315&&center.x<105&&center.z> -120&&center.z<190&&r.bounds.size.magnitude>3.5f)){
   report.Add(string.Join("\\t",f.name,f.sharedMesh.name,r.enabled,f.gameObject.activeInHierarchy,center,r.bounds.size));
  }
 }
 Shot("Dock",P(0,1.63f,-5.5f),P(-8,1.63f,4),82);
 Shot("Wetland",P(-43,6.62f,66),P(-144,1,15),67);
 Shot("Fork",P(-69,3.62f,-49),P(-89,1.56f,-24),65);
 Shot("Reeds",P(-121,1.94f,-7.6f),P(-110,1.8f,-14),58);
 Shot("Beds",P(-221,40,82),P(-149,2,11),60);
 Shot("Low",P(-91,2.62f,-16),P(-158,3,16),68);
 Shot("East",P(-91,2.62f,-16),P(-91,2.81f,1),59);
 Shot("Mud",P(694,2.25f,-595.1f),P(695.8f,.1f,-597.62f),71);
 Shot("Flat",P(694,21,-595.1f),P(708,0,-583),76);
'''
tail=s[s.index('System.IO.File.WriteAllLines(outdir+"Cameras.tsv"'):].replace(' foreach(var kv in re){var tmp=kv.Key.sharedMesh;kv.Key.sharedMesh=kv.Value;UnityEngine.Object.DestroyImmediate(tmp);}','')
(o/'SounderMarsh.cs.txt').write_text(pre+body+tail)

