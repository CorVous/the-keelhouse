"""Inspect the actual chalk mesh topology before considering any face changes."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'LaceWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]

body=r'''
 var opaque81=allr.Where(r=>r.sharedMaterial.renderQueue<=2500&&r.sharedMaterials.Length==1&&r.sharedMaterial.shader.name=="Nightjar/Keelhouse Clay").ToArray();
 var materials81=opaque81.ToDictionary(r=>r,r=>r.sharedMaterial);
 var copies81=new Dictionary<(Material,string),Material>();
 var index83=new List<string>{"index\tmesh\tmaterial\tverts\tfaces\tcull\tsection\toff\tbatch\tpieces"};
 using(var stream83=new System.IO.BinaryWriter(System.IO.File.Create(outdir+"Forms.bin"))){
  foreach(var r in opaque81){
   if(r.isPartOfStaticBatch)continue;
   var f=r.GetComponent<MeshFilter>().sharedMesh;
   if(!f.isReadable||f.subMeshCount!=1||f.GetTopology(0)!=MeshTopology.Triangles)continue;
   var p=f.vertices;var a=f.triangles;
   string name=f.name;
   index83.Add(string.Join("\t",index83.Count-1,name,r.sharedMaterial.name,p.Length,a.Length/3,r.sharedMaterial.GetFloat("_KeelSolidCull"),splits.Contains(r),r.forceRenderingOff,r.isPartOfStaticBatch,sources.Contains(r)));
   foreach(var pt in p){stream83.Write(pt.x);stream83.Write(pt.y);stream83.Write(pt.z);}
   foreach(int id in a)stream83.Write(id);
  }
 }
 System.IO.File.WriteAllLines(outdir+"Forms.tsv",index83);
 var modes81=new[]{"Normal","Copy","Vault","Frame","Both","Pipes","Other","All","Full"};
 var zones81=new[]{"Pier","Start"};
 var grouping83=opaque81.ToDictionary(r=>r,r=>{
  string name=r.GetComponent<MeshFilter>().sharedMesh.name;
  if(name.Contains("Daylight vault")||name.Contains("Oculus"))return "Vault";
  if(name.Contains("Transverse")||name.Contains("Arch webs")||name.Contains("Shell seams"))return "Frame";
  if(name.Contains("headers")||name.Contains("Pipe shoes")||name.Contains("Flood head"))return "Pipes";
  return "Other";
 });
 try{
  Material Variant81(Material source,string mode){
   if(copies81.TryGetValue((source,mode),out var r))return r;
   var dst=new Material(source);
   copies81[(source,mode)]=dst;
   if(mode=="Back")dst.SetFloat("_KeelSolidCull",2);
   return dst;
  }
  var out81=new List<string>{"zone\tmode\tpeak\tover2\tover8\tover32\ttotal"};
  foreach(var zone in zones81){
   Ready(zone);
   var slot=opaque81;
   void Pick81(string mode){
    foreach(var r in slot){
     var original=materials81[r];
     r.sharedMaterial=mode=="Normal"||mode=="Full"?original:Variant81(original,mode=="All"||grouping83[r]==mode||mode=="Both"&&(grouping83[r]=="Frame"||grouping83[r]=="Vault")?"Back":"Copy");
    }
   }
   Color32[] base81=null;
   foreach(var key in modes81){
    Pick81(key);
    cam.Render();cam.Render();sync();pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);
    var pixels=pic.GetPixels32();
    if(base81==null)base81=pixels;
    int peak=0,a=0,b=0,c=0;long tally=0;
    for(int j=0;j<pixels.Length;j++){
     var x=base81[j];var y=pixels[j];
     int delta=Math.Max(Math.Abs(x.r-y.r),Math.Max(Math.Abs(x.g-y.g),Math.Abs(x.b-y.b)));
     if(delta>2)a++;if(delta>8)b++;if(delta>32)c++;peak=Math.Max(peak,delta);tally+=delta;
    }
    out81.Add(string.Join("\t",zone,key,peak,a,b,c,tally));
    if(key=="Normal"||key=="Both"||key=="All")System.IO.File.WriteAllBytes(outdir+zone+key+".jpg",pic.EncodeToJPG(92));
   }
   System.IO.File.WriteAllLines(outdir+"Images.tsv",out81);
   for(int j=0;j<6;j++){
    for(int k=0;k<modes81.Length;k++){
     string key=modes81[(j/2*3+(j%2==0?k:modes81.Length-1-k))%modes81.Length];
     Pick81(key);Measure(zone,key,j,36);
    }
    System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
   }
   Pick81("Normal");
  }
 }finally{

  foreach(var kv in materials81)kv.Key.sharedMaterial=kv.Value;
  foreach(var p in copies81.Values)if(p)UnityEngine.Object.DestroyImmediate(p);

 }
 if(materials81.Any(kv=>kv.Key.sharedMaterial!=kv.Value))throw new Exception("Restore");
'''
(o/'VaultFaces.cs.txt').write_text((head+body+tail).replace('Tools/Visit/Output/bench/Output/LaceWalkD','Tools/ThirdVisit/Output/VaultFaces'),encoding='utf8')
