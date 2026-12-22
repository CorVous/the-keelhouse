"""Disentangle individual member changes at the first cloth bridge view."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
code=r'''
 var old87=pool.Concat(mirrors.Values).Distinct().ToDictionary(g=>g,g=>g.size);
 var sheet87=new List<string>{"index\tlevel\tslot\tpart\tmesh\ttriangles\tvertices\tcenter\tspan\tmaterial\tshader\tbatch\tmirror\tgroupCenter\trange\tnearest\tfragments\tdelta"};
 var views87=new List<string>{"name\tone\ttwo\tdiff\trepeat"};
 try{
 foreach(var kv in old87)kv.Key.size=kv.Value*1.5f/QualitySettings.lodBias;
 var pt87=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Lace/Final/Return/Eyes.tsv").Single(l=>l.StartsWith("RCloth15\t"));
 aim(pt87.Split('\t'),shot);var eye87=host.transform.position;
 ready=false;set(eye87,"RCloth15");cam.Render();var auto87=Snap();
 int idx=2921;var lv=members[idx];
 if(!lv[0].renderers.Any(r=>r.name=="Bloom Tuning forks"))throw new Exception("Wrong LOD");
 var pics87=new List<Color32[]>();
 for(int k=0;k<lv.Length;k++){
  OverrideLevel(idx,k);var cur=Snap();pics87.Add(cur);
  Save(cur,"View"+k);
  int slot=0;
  foreach(var raw in lv[k].renderers){
   var r=Shown(raw);var m=r.GetComponent<MeshFilter>().sharedMesh;
   bool before=r.forceRenderingOff;
   Color32[] test;
   try{r.forceRenderingOff=true;test=Snap();}
   finally{r.forceRenderingOff=before;}
   int v=Diff(cur,test);int change=0;int first=k==0?1:k-1;
   if(k>0){
    var other=pics87[first];
    for(int j=0;j<cur.Length;j++){
     bool D(Color32 x,Color32 y)=>Math.Abs(x.r-y.r)+Math.Abs(x.g-y.g)+Math.Abs(x.b-y.b)>60;
     if(D(cur[j],test[j])&&D(cur[j],other[j]))change++;
    }
   }
   sheet87.Add(string.Join("\t",idx,k,slot++,raw.name,m.name,(int)m.GetIndexCount(r.isPartOfStaticBatch?((MeshRenderer)r).subMeshStartIndex:0)/3,m.vertexCount,r.bounds.center.ToString("F2"),r.bounds.size.ToString("F2"),r.sharedMaterial.name,r.sharedMaterial.shader.name,r.isPartOfStaticBatch,r!=raw,centersLocal[idx].ToString("F2"),sizes[idx]/lv[k].screenRelativeTransitionHeight,Mathf.Sqrt(r.bounds.SqrDistance(eye87)),v,change));
  }
  ResetLevels();
 }
 for(int k=0;k<pics87.Count-1;k++){
  var x=pics87[k];var y=pics87[k+1];
  views87.Add(string.Join("\t","RCloth15",k,k+1,Diff(x,y),Diff(auto87,Snap())));
  var marks=new Color32[x.Length];
  for(int j=0;j<x.Length;j++){
   bool marked87=Math.Abs(x[j].r-y[j].r)+Math.Abs(x[j].g-y[j].g)+Math.Abs(x[j].b-y[j].b)>60;
   marks[j]=marked87?new Color32(255,64,0,255):new Color32((byte)(x[j].r*.35f),(byte)(x[j].g*.35f),(byte)(x[j].b*.35f),255);
  }
  Save(marks,"Cut"+k);
 }
 System.IO.File.WriteAllLines(outdir+"Members.tsv",sheet87);
 System.IO.File.WriteAllLines(outdir+"Views.tsv",views87);
 }finally{ResetLevels();foreach(var kv in old87)kv.Key.size=kv.Value;}
'''
(o/'Spans.cs.txt').write_text((s[:a]+code+s[b:]).replace('WalkProfiles','Spans'),encoding='utf8')
