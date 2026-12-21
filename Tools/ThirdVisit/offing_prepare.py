"""Exercise the installed skyline controller against temporary build renderers."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
target=sys.argv[1]
tag=sys.argv[2] if len(sys.argv)>2 else 'Offing'
assert tag=='Offing' or (tag in ('Basin','Prism','Cove','PileDive','BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk') and target=='Course')
assert target in ('Verify','Course','Walk')
if target=='Course':
 raw=(o/(tag+'D.cs.txt')).read_text(encoding='utf-8-sig')
 if 'setupSky' not in raw:(o/(tag+'Base.cs.txt')).write_text(raw,encoding='utf8')
s=(o/('LintelWalk.cs.txt' if target=='Walk' else tag+'Base.cs.txt')).read_text(encoding='utf-8-sig')
assert 'setupSky' not in s
s=s.replace(' void set(Vector3 p,string name){',r'''
 Action<Vector3,string> setupSky=null;
 void set(Vector3 p,string name){
  setupSky?.Invoke(p,name);''')
s=s.replace(' IDisposable scope=null;',r'''
 var goSky=new GameObject("Offing test"){hideFlags=HideFlags.HideAndDontSave};
 var previewSky=UdonSharpEditor.UdonSharpComponentExtensions.AddUdonSharpComponent<Nightjar.KeelDistance>(goSky);
 // UdonSharp queues a hideFlags change on its backing component.
 // Keep this hidden test object through that tick, outside the transient mesh root.
 EditorApplication.delayCall+=()=>{if(goSky)UnityEngine.Object.DestroyImmediate(goSky);};
 previewSky.centers=driver.centers;
 previewSky.leaveSquared=leaveSquared;
 previewSky.enterSquared=enterSquared;
 previewSky.distant=distant;
 previewSky.details=details;
 previewSky.starts=starts;
 var previousSky=distant.Select(r=>r.GetComponent<MeshFilter>().sharedMesh).ToArray();
 IDisposable scope=null;''')
pos=s.index('  // Bake copies from the final callback output.')
s=s[:pos]+r'''
  var skyType=aspect.Assembly.GetType("Nightjar.KeelDistant");
  skyType.GetMethod("PrepareSkyline",methods).Invoke(null,new object[]{previewSky,distant,previousSky});
  int nSky=previewSky.skylineFilters.Length;
  if(nSky!=18)throw new Exception("Skyline profiles "+nSky+" "+string.Join(" ",previewSky.skylineDistricts));
  var executeSky=typeof(Nightjar.KeelDistance).GetMethod("Skyline",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
  var driveSky=(Action<Vector3>)Delegate.CreateDelegate(typeof(Action<Vector3>),previewSky,executeSky);
  var slotsSky=new List<string>{"index\tdistrict\tnear\tfar\tfull\treduced\tvertices\tbytes"};
  for(int j=0;j<nSky;j++){
   var m=previewSky.skylineReduced[j];
   var close=previewSky.skylineDetailed[j];
   int id=previewSky.skylineDistricts[j];
   int bytes=m.vertexCount*Enumerable.Range(0,m.vertexBufferCount).Sum(z=>m.GetVertexBufferStride(z))+(int)m.GetIndexCount(0)*(m.indexFormat==UnityEngine.Rendering.IndexFormat.UInt32?4:2);
   if(!m.GetVertexAttributes().SequenceEqual(close.GetVertexAttributes())||m.bounds!=close.bounds||m.GetIndexCount(0)==0||m.GetIndexCount(0)>=close.GetIndexCount(0))throw new Exception("Channels or bounds "+id);
   slotsSky.Add(string.Join("\t",j,id,Mathf.Sqrt(previewSky.skylineEntry[j]),Mathf.Sqrt(previewSky.skylineExit[j]),close.GetIndexCount(0)/3,m.GetIndexCount(0)/3,m.vertexCount,bytes));
  }
  System.IO.File.WriteAllLines(outdir+"Skyline.tsv",slotsSky);
  var pathSky=new List<string>{"view\tcount\tmask\tfaces_removed"};
  setupSky=(eye,title)=>{
   for(int j=0;j<nSky;j++)driveSky(eye);
   int countSky=0,flagsSky=0,deltaSky=0;
   for(int j=0;j<nSky;j++){
    int idx=previewSky.skylineDistricts[j];
    float d=(eye-centers[idx]).sqrMagnitude;
    var activeSky=previewSky.skylineFilters[j].sharedMesh;
    bool low=activeSky==previewSky.skylineReduced[j];
    if(!low&&activeSky!=previewSky.skylineDetailed[j])throw new Exception("Invalid reference "+title);
    if(low){countSky++;flagsSky|=1<<j;deltaSky+=(int)(previewSky.skylineDetailed[j].GetIndexCount(0)-activeSky.GetIndexCount(0))/3;}
    if((low&&d<previewSky.skylineEntry[j]-40000f)||(!low&&d>previewSky.skylineExit[j]+45000f))throw new Exception("Unexpected skyline tier "+title+" "+idx);
   }
   pathSky.Add(string.Join("\t",title,countSky,flagsSky,deltaSky));
  };
'''+s[pos:]
s=s.replace(' }finally{scope?.Dispose();',r'''
  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv",pathSky);
 }finally{
  if(previewSky.skylineFilters!=null)for(int j=0;j<previewSky.skylineFilters.Length;j++){
   previewSky.skylineFilters[j].sharedMesh=previewSky.skylineDetailed[j];
   UnityEngine.Object.DestroyImmediate(previewSky.skylineReduced[j]);
  }
  scope?.Dispose();''')
if target=='Verify':
 s=s[:s.index(' {\n  results.Clear();')]+(t/'OffingVerify.cs.txt').read_text(encoding='utf8')+s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
 s=s.replace('Tools/Visit/Output/bench/Output/OffingD','Tools/ThirdVisit/Output/OffingVerify')
if target=='Walk':s=s.replace('Output/LintelWalk','Output/OffingWalk')
(o/(tag+('D' if target=='Course' else target)+'.cs.txt')).write_text(s,encoding='utf8')

