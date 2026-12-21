"""Frozen 3.2 m hull rule. Run only after the pilot. Compare all route eyes and aim at each section."""
from pair_hull import emit,ext,body
body=body.replace('variants84.Count<10','variants84.Count!=26')
body=body[:body.index(' var modes81=')]+r''' var modes81=new[]{"Normal","Thin","Full"};
 var held86=new[]{"Right","Arc","Orchard","ReverseHomes","WatchOuter","Low"};
 var zones81=views.Select(a=>a[0]).ToList();
 var key86="_Udon_KeelIrradiance";var light86=Shader.GetGlobalVector(key86);
 var focus86=new Dictionary<string,MeshRenderer>();
 var sizes84=new List<string>{"mode\tname\tfaces\tsingle\tdouble\tindices\tmm"};
'''+body[body.index(' try{'):]
body=body[:body.index('  var out81=')]+r'''  var coverage86=new List<string>{"site\tmesh\teye\ttarget"};
  foreach(var r in opaque81.Where(r=>variants84.ContainsKey((meshes84[r],"Thin")))){
   foreach(var dir in new[]{"Below","Outer","Dim"}){
    var key=dir+focus86.Count;
    zones81.Add(key);focus86[key]=r;
   }
  }
  var out81=new List<string>{"zone\tmode\tpeak\tover2\tover8\tover32\ttotal"};
  foreach(var zone in zones81){
   if(!focus86.TryGetValue(zone,out var subject86))Ready(zone);
   else{
    var b=subject86.bounds;
    var distance=Mathf.Max(6,.95f*b.extents.magnitude);
    Vector3 outDir=new Vector3(b.center.x<430?-1:1,.5f,.14f).normalized;
    Vector3 angle86=zone.StartsWith("Below")?new Vector3(.16f,-1,.08f).normalized:zone.StartsWith("Outer")?outDir:-outDir;
    host.transform.position=b.center+angle86*distance;
    host.transform.LookAt(b.center);cam.fieldOfView=85;cam.targetTexture=shot;
    Shader.SetGlobalVector(key86,zone.StartsWith("Dim")?new Vector4(.2f,.25f,.38f,1):light86);
    ready=false;set(host.transform.position,zone);
    coverage86.Add(string.Join("\t",zone,meshes84[subject86].name,host.transform.position.ToString("F4"),b.center.ToString("F4")));
    cam.Render();cam.Render();sync();
   }
'''+body[body.index('   void Pick81'):]
body=body[:body.index('    if(key=="Normal"')]+r'''    if((held86.Contains(zone)||zone=="Below3"||zone=="Outer4"||zone=="Dim5"||b>0)&&key!="Full")System.IO.File.WriteAllBytes(outdir+zone+key+".jpg",pic.EncodeToJPG(92));
   }
   System.IO.File.WriteAllLines(outdir+"Images.tsv",out81);
   if(held86.Contains(zone))for(int j=0;j<6;j++){
    for(int k=0;k<modes81.Length;k++){
     string key=modes81[(j/2*3+(j%2==0?k:modes81.Length-1-k))%modes81.Length];
     Pick81(key);Measure(zone,key,j,36);
    }
    System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
   }
   Pick81("Normal");
   Shader.SetGlobalVector(key86,light86);
   System.IO.File.WriteAllLines(outdir+"Coverage.tsv",coverage86);
  }
 }finally{

  Shader.SetGlobalVector(key86,light86);
'''+body[body.index('  foreach(var kv in materials81)'):]
if __name__=='__main__': emit('HeldHull',ext,body)
