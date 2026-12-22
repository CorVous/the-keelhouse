"""Run matched turns to separate range cost and mesh cost. Stock here is pre-reduction."""
from rib_check import o,t
s=(o/'RibD.cs.txt').read_text(encoding='utf-8-sig')
def part(a,b):
 i=s.index(a)
 return s[i:s.index(b,i)]
p=s[:s.index('  results.Clear();')].replace(' var originalLight=',r'''
 var ranges9=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Rib/SavedRanges.tsv").Skip(1).Select(x=>x.Split('\t')).ToDictionary(x=>x[1],x=>x[2].Split(' ').Select(y=>float.Parse(y)).ToArray());
 var stock9=batches.Select(g=>g.GetLODs().Last().renderers.FirstOrDefault()).Where(r=>r&&ranges9.ContainsKey(r.name)).Distinct().ToDictionary(r=>r.GetComponent<MeshFilter>(),r=>r.GetComponent<MeshFilter>().sharedMesh);
 if(stock9.Count!=14)throw new Exception("Unexpected stock count "+stock9.Count);
 var originalLight=''')
p+=r'''
 var current9=stock9.Keys.ToDictionary(f=>f,f=>f.sharedMesh);
 if(current9.Any(k=>!k.Value.name.Contains("supports")))throw new Exception("Profile mismatch");
 var fields9=batches.Where(g=>g.GetLODs().Last().renderers.Any(r=>r&&ranges9.ContainsKey(r.name))).ToDictionary(g=>g,g=>g.GetLODs());
 if(fields9.Count!=14)throw new Exception("Unexpected field count "+fields9.Count);
 void mode9(char m){
  foreach(var pair9 in fields9){
   var ll9=(LOD[])pair9.Value.Clone();
   if(m!='A'){
    var rr9=ranges9[ll9.Last().renderers[0].name];
    float scale9=pair9.Key.size*Mathf.Max(pair9.Key.transform.lossyScale.x,pair9.Key.transform.lossyScale.y,pair9.Key.transform.lossyScale.z);
    for(int j=0;j<ll9.Length;j++)ll9[j].screenRelativeTransitionHeight=scale9/rr9[j];
   }
   pair9.Key.SetLODs(ll9);
  }
  foreach(var pair9 in current9)pair9.Key.sharedMesh=m=='C'?stock9[pair9.Key]:pair9.Value;
 }
 var profile9=new List<string>{"site\tround\tmode\tposition\tms"};
 try{
''' +part('  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}\n  cursor=remaining',' var names=new[]{"ReverseHomes"')+r'''
 var keys9=new[]{"Pier","Rain","ReverseCrest","Right","LineSound","Orchard","Water_Backwash","Arc","Backwash","Start","Harp"};
 var combos9=new[]{"ABC","CBA","BCA","ACB","CAB","BAC"};
 for(int run=0;run<combos9.Length;run++){
 bool reverse=run%2==1;
 foreach(var key in reverse?keys9.Reverse():keys9.AsEnumerable()){
  var v=views.Single(x=>x[0]==key);
  aim(v,shot);ready=false;set(host.transform.position,key);
  var heading=host.transform.rotation;
  int pos9=0;
  foreach(char modeTag9 in combos9[run]){
   mode9(modeTag9);
   host.transform.rotation=heading;
'''+part('  for(int i=0;i<4;i++)cam.Render();\n  sync();\n  int N=repeatTurns','  for(int i=0;i<N;i++)results.Add')+r'''
   profile9.Add(string.Join("\t",key,run,modeTag9,pos9++,endAt[N-1]/N));
  }
 }
 }
 System.IO.File.WriteAllLines("Tools/ThirdVisit/Output/RibSaved/Paired.tsv",profile9);
 }finally{mode9('A');}
 }
'''+s[s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
(o/'RibPaired.cs.txt').write_text(p.replace('RibD','RibPaired'),encoding='utf-8')

