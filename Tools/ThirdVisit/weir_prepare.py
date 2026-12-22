"""Generate the Second Wash route survey from the existing controller test."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
s=(t/'GradeSaved.cs.txt').read_text(encoding='utf-8-sig')
tag=sys.argv[1]
head=s[:s.index('var f=filters.Single')].replace('GradeSaved',tag)
tail=s[s.index('System.IO.File.WriteAllLines(outdir+"Cameras.tsv"'):]
views='''
Shot("Above",P(1021,56,-1438),P(1021,.2f,-1438.05f),72);
Shot("Dock",P(1039,1.78f,-1426),P(1029,.6f,-1440),72);
Shot("Farm",P(1038,1.76f,-1443),P(1011,.54f,-1443),71);
Shot("Between",P(1021,1.99f,-1443),P(1021.2f,.12f,-1437),65);
Shot("Gauge",P(1068,3.55f,-1422),P(1054,2f,-1411),66);
Shot("North",P(1055,3.58f,-1409),P(1041,1,-1412),68);
Shot("Ramp",P(1048,2.15f,-1409),P(1041,.58f,-1415),72);
Shot("Water",P(1021,-.65f,-1443),P(1020,-1.45f,-1438),74);
'''
if tag=='WeirSurvey':
 body=r'''try{
 var index9=filters.ToLookup(g=>g.sharedMesh);
 foreach(var piece in filters){
  var r=piece.GetComponent<MeshRenderer>();var c=r.bounds.center;var b=piece.sharedMesh;
  if(!piece.gameObject.activeInHierarchy||c.x<928||c.x>1098||c.z> -1366||c.z< -1490||c.y>16||c.y< -11)continue;
  report.Add(string.Join("\t",piece.name,b.name,r.enabled,c.ToString("F2"),r.bounds.size.ToString("F2"),cols[b].Count(),index9[b].Count(),b.vertexCount,r.sharedMaterial.name,AssetDatabase.GetAssetPath(b),string.Join(",",b.GetVertexAttributes().Select(a=>a.ToString())),piece.transform.position));
 }
''' +views
if tag=='WeirStock':
 body=r'''try{
 var gs=sc.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LODGroup>(true)).Where(g=>g.enabled&&g.gameObject.activeInHierarchy).ToArray();
 var list9=new[]{"Wash Batea 0 0","Wash far Batea 0 0","Gossamer Wash far Batea 0 0","Wash Thinning boards","Wash Batea 1 0","Wash Batea 1 1","Wash Batea 0 1","Wash Batea 1 2","Wash Batea 1 3"};
 for(int idx=0;idx<list9.Length;idx++){
  var piece=filters.Single(a=>a.sharedMesh.name==list9[idx]);var r=piece.GetComponent<MeshRenderer>();var b=piece.sharedMesh;
  var col=cols[b].FirstOrDefault();
  report.Add(string.Join("\t",idx,b.name,b.vertexCount,b.triangles.Length/3,AssetDatabase.GetAssetPath(b),b.GetVertexBufferStride(0),col?col.name+" "+col.enabled+" "+col.gameObject.layer:"none",r.lightmapIndex,b.bounds,string.Join(" ",b.GetVertexAttributes().Select(v=>v.ToString()))));
  Dump("Deck"+idx,b);
  foreach(var g in gs){
   var ls=g.GetLODs();
   if(!ls.Any(l=>l.renderers.Contains(r)))continue;
   report.Add(string.Join("\t",idx,g.name,g.size,g.transform.TransformPoint(g.localReferencePoint),string.Join(" | ",ls.Select(l=>(g.size/l.screenRelativeTransitionHeight).ToString("F1")+":"+string.Join(";",l.renderers.Select(rr=>rr.name))))));
   if(idx==0){var rr=ls.Last().renderers.Single();var ff=rr.GetComponent<MeshFilter>();var mm=ff.sharedMesh;Dump("Deck9",mm);
    report.Add(string.Join("\t","9",mm.name,mm.vertexCount,mm.triangles.Length/3,AssetDatabase.GetAssetPath(mm),mm.GetVertexBufferStride(0),rr.transform.position,rr.transform.lossyScale,rr.transform.eulerAngles,string.Join(" ",mm.GetVertexAttributes().Select(v=>v.ToString()))));}
  }
 }
 Shot("Pilot",P(1021,1.96f,-1443),P(1019,.61f,-1439),70);
 Shot("Aisle",P(1019,7,-1438),P(1019,.12f,-1438.05f),69);
 Shot("Along",P(1031,1.92f,-1443),P(1020,.91f,-1440),59);
'''
if tag in ['WeirPilot','WeirFloat','WeirTrial','WeirSave','WeirSaved']:
 pilot=tag=='WeirPilot'
 body=r'''
var dir9=directory+"WeirStock/";
var preview9=tag!="WeirSaved";
var swaps9=new Dictionary<MeshCollider,Mesh>();
var originals9=new List<Mesh>();
var cohort9=new[]{"Wash Batea 0 0","Wash far Batea 0 0","Gossamer Wash far Batea 0 0","Long view 1382"};
var undo9=Undo.GetCurrentGroup();
var phase9=tag=="WeirPilot"?1:4;
var rail9=filters.Single(z=>z.sharedMesh.name=="Long view 1382");
var oldPivot9=rail9.transform.position;
System.IO.File.WriteAllText(dir9+"Pivot.tsv",string.Join("\t",oldPivot9.x.ToString("R"),oldPivot9.y.ToString("R"),oldPivot9.z.ToString("R")));
try{
 for(int j=0;j<phase9;j++){
  int id9=j==3?9:j;
  var piece=filters.Single(z=>z.sharedMesh.name==cohort9[j]);
  var baseMesh=piece.sharedMesh;
  var key9="Deck"+id9;
  Dump(key9,baseMesh);
  if(!System.IO.File.ReadAllBytes(outdir+key9+".bin").SequenceEqual(System.IO.File.ReadAllBytes(dir9+(preview9?key9:"Boat"+id9)+".bin")))throw new Exception("Unexpected buffer "+piece.name);
  report.Add(string.Join("\t",id9,baseMesh.vertexCount,baseMesh.GetIndexCount(0)/3,baseMesh.name,cols[baseMesh].Count(),AssetDatabase.GetAssetPath(baseMesh)));
  if(filters.Count(x=>x.sharedMesh==baseMesh)!=1||EditorUtility.IsDirty(baseMesh)||baseMesh.subMeshCount!=1||cols[baseMesh].Count()!=(j==0?1:0))throw new Exception("Unexpected ownership");
  if(!preview9)continue;
  using(var b=new System.IO.BinaryReader(System.IO.File.OpenRead(dir9+"Boat"+id9+".bin"))){
''' + s[s.index(' int nv=b.ReadInt32()'):s.index('re.Add(f,m);')].replace('Instantiate(m)','Instantiate(baseMesh)')+r'''
   re.Add(piece,baseMesh);piece.sharedMesh=tmp;
   foreach(var col in cols[baseMesh]){swaps9.Add(col,baseMesh);col.sharedMesh=tmp;}
  }
 }
 Physics.SyncTransforms();
 Shot("Pilot",P(1021,1.96f,-1443),P(1020.66f,.91f,-1439),70);
 Shot("Aisle",P(1019,7,-1438),P(1019,.12f,-1438.05f),69);
 Shot("Along",P(1031,1.92f,-1443),P(1020,.91f,-1440),59);
 Shot("Load",P(1020.62f,1.89f,-1441.3f),P(1021.69f,1.12f,-1439.55f),69);
 Shot("Sort",P(1020.55f,1.78f,-1440.72f),P(1019.98f,.699f,-1439.45f),63);
 Shot("Bow",P(1017,.94f,-1432),P(1020.74f,1.047f,-1438.38f),55);
''' 
 if not pilot:body+=views
 body+=s[s.index('var walk=new List<string>();'):s.index('foreach(float offset in new[]{0f,-.5f,.5f})')]+r'''
foreach(float offset in (phase9==1?new[]{0f}:new[]{0f,-.152f,.152f})){
 var x=1020.66f+offset;
 Pathway("Board",new[]{P(x,.329f,-1443),P(x,.336f,-1440.5f),P(x,.336f,-1438.01f)},offset);
}
''' 
 if not pilot:body+=s[s.index('foreach(float offset in new[]{0f,-.5f,.5f})'):s.index(' }finally{UnityEngine.Object.DestroyImmediate(foot);}')].split(' }finally{UnityEngine.Object.DestroyImmediate(foot);}',1)[0]
 body+=s[s.index(' }finally{UnityEngine.Object.DestroyImmediate(foot);}'):s.index('var gr=new List<string>();')]
 body+=r'''
 if(phase9>1){
''' + (t/'WeirChecks.cs.txt').read_text(encoding='utf-8-sig')+r'''
 }
'''
 tail=tail.replace(' foreach(var kv in re)', ' foreach(var q9 in swaps9)q9.Key.sharedMesh=q9.Value;\n foreach(var kv in re)').replace('count=report.Count,item=report.FirstOrDefault()','count=report.Count,undo=undo9==Undo.GetCurrentGroup(),restored=swaps9.All(p=>p.Key.sharedMesh==p.Value)')

(o/(tag+'.cs.txt')).write_text(head+body+tail,encoding='utf8')

