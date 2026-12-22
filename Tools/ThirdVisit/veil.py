"""Measure tangent envelopes with the original depth, lighting, draw order and screen resolution."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'ShoreWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')+read(t/'Costs/Veil.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
measures=read(t/'shelter_view.py')
head+=measures[measures.index(' byte[] take105()'):measures.index(' foreach(var site62 in new[]{"Pier"})')]
tag=sys.argv[1]
assert tag in ('VeilTry','VeilCheck','VeilEdges')
sites='"Pier","West","Rain"' if tag=='VeilTry' else '"Right","ReverseHomes","Orchard","Arc","Bank","ReverseCrest","Water_Backwash"'
test=r'''
 var fog108=allr.Where(r=>r.sharedMaterial.shader.name=="Nightjar/Sheltered mist").Select(r=>(r,f:r.GetComponent<MeshFilter>(),m:r.GetComponent<MeshFilter>().sharedMesh,b:r.localBounds)).ToArray();
 var tmp108=new Dictionary<Mesh,Mesh[]>();
 var info108=new List<string>{"source\tverts\ttria\tcoarse\tfine\tbounds\tbatch"};
 var frames108=new List<string>{"site\tangle\tmode\tpeak\tover2\tover8\tover32"};
 try{
  foreach(var m in fog108){
   if(!m.r.enabled||m.r.forceRenderingOff||m.r.isPartOfStaticBatch)throw new Exception("source status "+m.r.name);
   var ms=new[]{VeilMesh(m.m,8,2),VeilMesh(m.m,12,3)};
   tmp108[m.m]=ms;
   info108.Add(string.Join("\t",m.r.name,m.m.vertexCount,m.m.triangles.Length/3,ms[0].triangles.Length/3,ms[1].triangles.Length/3,m.b,m.r.isPartOfStaticBatch));
  }
  if(fog108.Length==0)throw new Exception("No mist");
  System.IO.File.WriteAllLines(outdir+"Layers.tsv",info108);
  void Apply108(string mode108){
   foreach(var m in fog108){
    m.f.sharedMesh=mode108=="Short"?tmp108[m.m][0]:mode108=="Round"?tmp108[m.m][1]:m.m;
    m.r.forceRenderingOff=mode108=="None";
    if(m.r.localBounds!=m.b)throw new Exception("Bounds changed "+m.r.name);
   }
  }
  var modes108=new[]{"Control","Round","None","Short","Repeat"};
  foreach(var site108 in new[]{@SITES@}){
   Ready(site108);
   var rot108=host.transform.rotation;
   foreach(var angle in new[]{0,-11,11,-5,6}){
    host.transform.rotation=Quaternion.AngleAxis(angle,Vector3.up)*rot108;
    Apply108("Control");cam.Render();var original108=take105();
    foreach(var mode108 in modes108){
     Apply108(mode108);cam.Render();var q=Score105(original108,take105());
     frames108.Add(string.Join("\t",site108,angle,mode108,q.peak,q.n2,q.n8,q.n32));
     if(angle==0||mode108!="None"&&q.n8>16)System.IO.File.WriteAllBytes(outdir+site108+mode108+angle+".jpg",pic.EncodeToJPG(95));
    }
   }
   host.transform.rotation=rot108;
   System.IO.File.WriteAllLines(outdir+"Frames.tsv",frames108);
   for(int i=0;i<10;i++){
    for(int k=0;k<modes108.Length;k++){
     string mode108=modes108[(i/2+(i%2==0?k:modes108.Length-1-k))%modes108.Length];
     Apply108(mode108);
     Measure(site108,mode108,i,44);
    }
   }
   Apply108("Control");
   System.IO.File.WriteAllLines(outdir+"Times.tsv",results);
  }
 }finally{
  foreach(var m in fog108){m.f.sharedMesh=m.m;m.r.forceRenderingOff=false;}
  foreach(var ms in tmp108.Values)foreach(var piece in ms)UnityEngine.Object.DestroyImmediate(piece);
 }
'''.replace('@SITES@',sites)
if tag!='VeilTry':
 test=test.replace('r.sharedMaterial.shader.name==','r.sharedMaterial.name=="Root air"&&r.sharedMaterial.shader.name==')
if tag=='VeilEdges':
 test=test[:test.index('  var modes108=')]+read(t/'Costs/VeilEdges.cs.txt')+test[test.index(' }finally{'):]
code=(head+test+tail).replace('Tools/Visit/Output/bench/Output/ShoreWalkD','Tools/ThirdVisit/Output/'+tag)
(o/(tag+'.cs.txt')).write_text(code,encoding='utf8')

