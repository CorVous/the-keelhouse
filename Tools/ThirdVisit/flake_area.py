"""Estimate area-based detail thresholds with the installed export in temporary copies."""
from pathlib import Path
T=Path(__file__).resolve().parent
O=T/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(O/'SpanReachWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(T/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
scan=read(T/'soundings.py').split("scan=r'''")[1].split("'''")[0]
scan=scan[scan.index(' var eye62='):scan.index(' var estimate62=')]
pilot=read(T/'shelter_view.py').split("test=r'''")[1].split("'''")[0]
common=pilot[:pilot.index('  int count105=')].replace('$SCAN',scan).replace('new[]{"Pier"}','new[]{"Pier","Bank"}')
bodies=read(T/'Costs/Caliper.cs.txt')
bodies=bodies[bodies.index('  var focal122='):bodies.index('    int small=0')].replace('if(!m.isReadable','if(r.isPartOfStaticBatch||r.additionalVertexStreams||!m.isReadable')
wrapper=r'''
  string[] modes123={"Control","Copy","Half","Two","Eight","Protected","Fine","Repeat"};
  var slots123=new List<(MeshRenderer r,MeshFilter f,Mesh m,Mesh trial,int[][] ix)>();
  var ledger158=new List<string>{"id\tname\tshader\tmaterial\tlayer\tdistrict\tfaces\tpieces\tminRange\tsafe\thalf\ttwo\teight\tprotected\tfine"};
  try{
'''
arms=read(T/'Costs/CaliperLimits.cs.txt')
limits=r'''
    var limits=new Dictionary<int,int>();
    string shader158=r.sharedMaterial.shader.name;
    bool safe158=shader158=="Nightjar/Outer Works"||shader158=="Nightjar/UnderCurrent"||shader158=="Nightjar/Undercurrent"||shader158=="Nightjar/Keelhouse Clay"||shader158=="Nightjar/Keelhouse Rivetwork"||shader158=="Nightjar/Low Road";
    string text158=(r.name+" "+r.sharedMaterial.name+" "+m.name).ToLowerInvariant();
    foreach(string cue in new[]{"letter","script","sign","marking","light","lamp","glow","guard","rail","cable","rope","wire","type","chain","signal","frame","wick","flame","beacon","label","screen","dial"})if(text158.Contains(cue))safe158=false;
    foreach(var kv in boxes){
      var b=kv.Value;
      float distance=Mathf.Max(.01f,Mathf.Sqrt(b.SqrDistance(eye62)));
      float scale=focal122/distance;
      float len=b.size.magnitude*scale;
      float area=areas[kv.Key]*scale*scale;
      int mask=0;
      if(distance>24){
        if(area<.5f&&len<4)mask|=4;
        if(area<2&&len<6)mask|=8;
        if(area<8&&len<10)mask|=16;
        if(safe158&&area<8&&len<5&&counts[kv.Key]>=8)mask|=32;
        if(safe158&&area<2&&len<3&&counts[kv.Key]>=8)mask|=64;
      }
      limits[kv.Key]=mask;
    }
'''
arms=limits+arms[arms.index('    if(!limits.Values'):]
arms=arms.replace('    var copy=UnityEngine.Object.Instantiate(m);',r'''    ledger158.Add(string.Join("\t",id,r.name,shader158,r.sharedMaterial.name,tier62.TryGetValue(r,out int tier158)?tier158:-1,Array.IndexOf(distant,r),indices.Length/3,boxes.Count,Mathf.Sqrt(r.bounds.SqrDistance(eye62)),safe158,string.Join("\t",variants.Skip(2).Take(5).Select(arr158=>(indices.Length-arr158.Length)/3))));
    var copy=UnityEngine.Object.Instantiate(m);''')
arms=arms.replace('   if(slots123.Count<100)','   System.IO.File.WriteAllLines(outdir+site62+"Parts.tsv",ledger158);\n   if(slots123.Count<40)').replace('j==0||j==4||j==5','j==0||j==4||j==5||j==6')
body=head+common+wrapper+bodies+arms+tail
out=body.replace('Tools/Visit/Output/bench/Output/SpanReachWalkD','Tools/ThirdVisit/Output/FlakeArea')
assert len(out)<50000 and 'SpanReachWalkD' not in out
(O/'FlakeArea.cs.txt').write_text(out,encoding='utf8')
