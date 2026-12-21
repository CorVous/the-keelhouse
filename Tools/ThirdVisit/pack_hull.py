"""Compare conservative hull packing on copies. The generous width is a diagnostic only."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'LaceWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]

src=read(t.parents[1]/'Assets/Editor/Nightjar/KeelSolids.cs')
ext=src[src.index('        static int[] Exterior('):src.rindex('\n    }')]
ext=ext.replace('static int[] Exterior(Vector3[] vertices,int[] indices)','int[] Exterior84(Vector3[] vertices,int[] indices,float limit84)').replace('width >= 3.2f','width >= limit84')
body=r'''
 var opaque81=allr.Where(r=>!r.isPartOfStaticBatch&&r.sharedMaterial.renderQueue<=2500&&r.sharedMaterials.Length==1&&r.sharedMaterial.shader.name=="Nightjar/Keelhouse Clay"&&r.sharedMaterial.GetFloat("_KeelSolidCull")==0&&!sources.Contains(r)&&r.transform.localToWorldMatrix.determinant>0&&!r.HasPropertyBlock()&&!r.additionalVertexStreams).Where(r=>{
  var f=r.GetComponent<MeshFilter>().sharedMesh;
  return f.isReadable&&f.subMeshCount==1&&f.vertexCount>=256&&f.GetTopology(0)==MeshTopology.Triangles;
 }).ToArray();
 var materials81=opaque81.ToDictionary(r=>r,r=>r.sharedMaterial);
 var filters84=opaque81.ToDictionary(r=>r,r=>r.GetComponent<MeshFilter>());
 var meshes84=opaque81.ToDictionary(r=>r,r=>filters84[r].sharedMesh);
 var copies81=new Dictionary<(Material,string),Material>();
 var variants84=new Dictionary<(Mesh,string),Mesh>();
 var modes81=new[]{"Normal","Copy","Thin","Trim","Broad","Max","Back","Full"};
 var zones81=new[]{"Pier","Start"};
 var sizes84=new List<string>{"mode\tname\tfaces\tsingle\tdouble\tindices\tmm"};
 try{
  foreach(var mesh84 in meshes84.Values.Distinct()){
   var p=mesh84.vertices;var a=mesh84.triangles;
   foreach(var capMode84 in modes81){
    float cap=capMode84=="Thin"?3.2f:capMode84=="Trim"?12f:capMode84=="Broad"?32f:capMode84=="Max"?10000f:0;
    if(cap==0)continue;
    var b=Exterior84(p,a,cap);
    if(b==null)continue;
    var m84=UnityEngine.Object.Instantiate(mesh84);
    variants84.Add((mesh84,capMode84),m84);
    m84.SetIndices(b,MeshTopology.Triangles,0,false);
    sizes84.Add(string.Join("\t",capMode84,mesh84.name,a.Length/3,(a.Length*2-b.Length)/3,(b.Length-a.Length)/3,b.Length,(int)(1000*cap)));
   }
  }
  System.IO.File.WriteAllLines(outdir+"Packed.tsv",sizes84);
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
   void Pick81(string mode){
    foreach(var r in opaque81){
     var original=materials81[r];var m=meshes84[r];
     bool variant=variants84.TryGetValue((m,mode),out Mesh used);
     filters84[r].sharedMesh=variant?used:m;
     r.sharedMaterial=variant||mode=="Back"?Variant81(original,"Back"):mode=="Copy"?Variant81(original,"Copy"):original;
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
    if(key=="Normal"||key=="Trim"||key=="Max")System.IO.File.WriteAllBytes(outdir+zone+key+".jpg",pic.EncodeToJPG(92));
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

  foreach(var kv in materials81){kv.Key.sharedMaterial=kv.Value;filters84[kv.Key].sharedMesh=meshes84[kv.Key];}
  foreach(var m in variants84.Values)UnityEngine.Object.DestroyImmediate(m);
  foreach(var p in copies81.Values)if(p)UnityEngine.Object.DestroyImmediate(p);

 }
 if(materials81.Any(kv=>kv.Key.sharedMaterial!=kv.Value))throw new Exception("Restore");
'''
def emit(tag,logic,trial):
    result=(head+logic+'\n'+trial+tail).replace('Tools/Visit/Output/bench/Output/LaceWalkD','Tools/ThirdVisit/Output/'+tag)
    (o/(tag+'.cs.txt')).write_text(result,encoding='utf8')

if __name__=='__main__': emit('PackHull',ext,body)
