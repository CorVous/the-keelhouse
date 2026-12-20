"""Temporary diagnostics for the additional cost of the longer sightlines."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
base=(o/'SillD.cs.txt').read_text(encoding='utf-8-sig')
walk=(o/'SillWalk.cs.txt').read_text(encoding='utf-8-sig')
s=base[:base.index(' {\n  results.Clear();')]
s+=(t/'Costs'/'Turn.cs.txt').read_text(encoding='utf-8-sig')
s+=walk[walk.index(' var pool=scene.'):walk.index(' var savedLayers=')]
s+=walk[walk.index(' var members=pool.'):walk.index(' int[] Compute(')]
s+=r'''
 var changes21=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Sill/Course/Bounds.tsv").Skip(1).Select(x=>x.Split('\t')).ToDictionary(r=>int.Parse(r[0]),r=>r[3].Split(' ').Select(float.Parse).ToArray());
 var family21=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Sill/Family.tsv").Skip(1).Select(x=>x.Split('\t')).ToDictionary(r=>int.Parse(r[0]),r=>r[1]);
 if(pool.Length!=4124||changes21.Count!=52||family21.Count!=92)throw new Exception("Roster");
 var data21=new List<string>{"site\tgroup\tfamily\tprevious\tcurrent\tvisible_renderers\tactive_triangles\tdistance"};
 var sites21=new[]{"Pier","ReverseCrest","Right","Arc","Orchard","Backwash","Rain","LineSound","Water_Backwash"};
 int[] Level21(float dist,float[] cuts21)=>new[]{Array.FindIndex(cuts21,l=>dist<=l)};
 var trials21=new[]{"Standard","OldBath","OldOther","OldRanges","Omit","Repeat"};
 var image21=new List<string>{"site\tmode\tpdiff60"};
 try{
 foreach(var scene21 in sites21){
  Ready(scene21);
  var old21=new Dictionary<int,int>();
  float ratio21=QualitySettings.lodBias/(2*Mathf.Tan(Mathf.Deg2Rad*.5f*cam.fieldOfView));
  var planes21=GeometryUtility.CalculateFrustumPlanes(cam);
  foreach(var kv in family21){
   int i=kv.Key;
   var x21=members[i];var dst21=Vector3.Distance(host.transform.position,centersLocal[i])/ratio21;
   var new21=Array.FindIndex(x21,a=>dst21*a.screenRelativeTransitionHeight<=sizes[i]);
   var prior21=changes21.ContainsKey(i)?Level21(dst21,changes21[i])[0]:new21;
   if(new21!=prior21)old21.Add(i,prior21);
   var active21=new21<0?Array.Empty<Renderer>():x21[new21].renderers.Where(r=>Shown(r).enabled&&!Shown(r).forceRenderingOff&&GeometryUtility.TestPlanesAABB(planes21,r.bounds)).ToArray();
   data21.Add(string.Join("\t",scene21,i,kv.Value,prior21,new21,active21.Length,active21.Sum(r=>(int)r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0)/3),dst21*ratio21));
  }
  void Pick21(string key){
    ResetLevels();
    if(key=="Omit"){foreach(var i in family21.Keys)OverrideLevel(i,-1);}
    else if(key.StartsWith("Old")){
     foreach(var kv in old21)
      if(key=="OldRanges"||(key=="OldBath")== (family21[kv.Key]=="bath"))OverrideLevel(kv.Key,kv.Value);
    }
  }
  Color32[] control21=null;
  foreach(var m21 in trials21){
    Pick21(m21);
    cam.Render();cam.Render();sync();
    pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);
    var rgb21=pic.GetPixels32();
    if(control21==null)control21=rgb21;
    int diff21=0;
    for(int i=0;i<rgb21.Length;i++){
     var a=rgb21[i];var b=control21[i];
     if(Math.Abs(a.r-b.r)+Math.Abs(a.g-b.g)+Math.Abs(a.b-b.b)>60)diff21++;
    }
    image21.Add(string.Join("\t",scene21,m21,diff21));
  }
  for(int k=0;k<4;k++){
    var mids=trials21.Skip(1).Take(4).ToArray();
    var order=new[]{"Standard"}.Concat(mids.Skip(k)).Concat(mids.Take(k)).Concat(new[]{"Repeat"});
    foreach(var m21 in order){
     Pick21(m21);Measure(scene21,m21,k,46);
    }
  }
  ResetLevels();
 }
 System.IO.File.WriteAllLines(outdir+"Sight.tsv",data21);
 System.IO.File.WriteAllLines(outdir+"Differences.tsv",image21);
 System.IO.File.WriteAllLines(outdir+"Intervals.tsv",results);
 }finally{ResetLevels();}
'''
s+=base[base.index(' }finally{scope?.Dispose()'):]
s=s.replace('Tools/Visit/Output/bench/Output/SillD','Tools/ThirdVisit/Output/SillCost')
(o/'SillCost.cs.txt').write_text(s,encoding='utf8')
