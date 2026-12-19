"""Extend the unchanged Fifth desktop preview with paired camera probes.
Run from Nightjar, then execute Output/preview.cs.txt with the Unity bridge.
"""
from pathlib import Path
root=Path("Tools/SurfaceReview")
template=Path("Tools/Fifth/Output/Views.cs.txt").read_text(encoding="utf-8-sig")
def change(start,end):
    global template
    assert template.count(start)==1,start
    template=template.replace(start,end)
change('var outdir="Tools/Fifth/Output/";','var outdir="Tools/SurfaceReview/Output/verified/";')
change('if(sources.Count!=41||splits.Count!=198)return "Bays";',
       'if(sources.Count!=41||splits.Count!=199)return "Bays";')
change('if(parts.Count==0)continue;', '''if(parts.Count==0)continue;
  if(parts.Sum(p=>(int)p.GetIndexCount(0))!=m.GetIndexCount(0))throw new Exception("Missing faces in "+m.name);''')
change('foreach(var key in keys){',r'''
  var hand=System.IO.File.ReadAllLines("Tools/SurfaceReview/Selected.tsv").Where(x=>x.Length>1).Select(x=>x.Split('\t')).ToArray();
  views=views.Concat(hand).ToArray();
  var allKeys=keys.Concat(hand.Select(x=>x[0])).ToArray();
  var probes=new List<string>();
  probes.Add("name\tlevel\tfrom\tto\tx\ty\tz\ttx\tty\ttz\trange\tsize\tbias\tnearSamples\tfarSamples\tchangedSamples");
  void Frame(string filename){
   for(int j=0;j<4;j++)cam.Render();
   RenderTexture.active=shot;pic.ReadPixels(new Rect(0,0,1920,1080),0,0);pic.Apply();
   System.IO.File.WriteAllBytes(outdir+filename+".jpg",pic.EncodeToJPG(95));
  }
  // Read the thresholds AFTER all build hooks. Move the camera across the
  // real transition with fixed aim. A separate, discarded diagnostic render
  // removes only the measured level to confirm that it contributed pixels.
  var candidates=new List<(string title,int index,int first,int second,Vector3 pivot,float range,float radius,LODGroup group)>();
  int triangles(LOD lod){
   int total=0;
   foreach(var rr in lod.renderers)if(rr&&rr.TryGetComponent(out MeshFilter mf)&&mf.sharedMesh){
    var mm=mf.sharedMesh;
    for(int k=0;k<mm.subMeshCount;k++)total+=(int)mm.GetIndexCount(k)/3;
   }
   return total;
  }
  foreach(var gg in gs){
   if(!gg||!gg.enabled||gg.fadeMode!=LODFadeMode.None)continue;
   var ll=gg.GetLODs();
   if(ll.Length<2||ll[0].renderers.Length==0||!ll[0].renderers[0])continue;
   var rr=ll[0].renderers[0];
   var pivot=gg.transform.TransformPoint(gg.localReferencePoint);
   var scale=gg.transform.lossyScale;
   float diameter=gg.size*Mathf.Max(Mathf.Abs(scale.x),Mathf.Abs(scale.y),Mathf.Abs(scale.z));
   if(rr.bounds.extents.magnitude>160||rr.bounds.extents.magnitude<1)continue;
   for(int k=0;k<ll.Length-1;k++){
    float at=diameter*QualitySettings.lodBias/(2*Mathf.Tan(35*Mathf.Deg2Rad)*ll[k].screenRelativeTransitionHeight);
    if(at<8||at>850||at<rr.bounds.extents.magnitude*1.35f)continue;
    var n=triangles(ll[k]);var m=triangles(ll[k+1]);
    if(n>250&&m>0&&(n>m*1.4f||k==1&&rr.name=="Bloom White Forest shelves"))candidates.Add((rr.name,k,n,m,pivot,at,rr.bounds.extents.magnitude,gg));
   }
  }
  foreach(var key in allKeys){''')
change('System.IO.File.WriteAllBytes(outdir+key+"Default.png",pic.EncodeToPNG());',r'''
   System.IO.File.WriteAllBytes(outdir+key+".jpg",pic.EncodeToJPG(95));''')
change('}finally{scope?.Dispose();',r'''
  var retained=new HashSet<string>();
  var masks=new[]{"rail","horn","white","forest","bridge","bank","spat","wall","crane","cable","kite","tree","lamp","shell","market"};
  cam.fieldOfView=70;
  Color32[] Sample(){
   cam.Render();cam.Render();RenderTexture.active=shot;
   pic.ReadPixels(new Rect(0,0,1920,1080),0,0);pic.Apply();
   var pixels=pic.GetPixels32();
   var values=new Color32[480*270];
   for(int p=0;p<values.Length;p++)values[p]=pixels[(4*(p/480)+2)*1920+4*(p%480)+2];
   return values;
  }
  int Changed(Color32[] a,Color32[] b){
   int n=0;
   for(int p=0;p<a.Length;p++)if(Math.Abs(a[p].r-b[p].r)>12||Math.Abs(a[p].g-b[p].g)>12||Math.Abs(a[p].b-b[p].b)>12)n++;
   return n;
  }
  int attempts=0;
  foreach(string mask in masks){
   var sorted=candidates.Where(u=>u.title.IndexOf(mask,StringComparison.OrdinalIgnoreCase)>=0)
    .OrderByDescending(u=>u.radius/u.range);
   bool found=false;
   foreach(var u in sorted.Take(5)){
    if(!retained.Add(u.title))continue;
    foreach(var ray in new[]{new Vector3(.58f,.15f,-.8f).normalized,new Vector3(-.84f,.4f,.38f).normalized,new Vector3(.25f,.68f,.7f).normalized}){
    attempts++;
    var point=u.pivot+ray*u.range;
    int sample=probes.Count;
    string key="Cut"+sample.ToString("00");
    var nPixel=new int[2];var frames=new Color32[2][];
    var probeLevels=u.group.GetLODs();
    foreach(int sign in new[]{-1,1}){
     int slot=sign<0?0:1;
     host.transform.position=point+ray*sign*Mathf.Max(.003f,u.range*.0003f);
     host.transform.LookAt(u.pivot);
     ready=false;set(host.transform.position,key);
     var test=probeLevels[u.index+slot].renderers.Where(o=>o&&o.enabled&&!o.forceRenderingOff).Distinct().ToArray();
     if(test.Length==0)break;
     frames[slot]=Sample();
     try{
      foreach(var o in test)o.forceRenderingOff=true;
      nPixel[slot]=Changed(frames[slot],Sample());
     }finally{foreach(var o in test)o.forceRenderingOff=false;}
     if(nPixel[slot]<45)break;
     Frame(key+(sign<0?"Near":"Far"));
    }
    if(nPixel.Min()<45)continue;
    probes.Add(string.Join("\t",u.title,u.index,u.first,u.second,point.x,point.y,point.z,u.pivot.x,u.pivot.y,u.pivot.z,u.range,u.radius,QualitySettings.lodBias,nPixel[0],nPixel[1],Changed(frames[0],frames[1])));
    found=true;
    break;
    }
    if(found)break;
   }
  }
  System.IO.File.WriteAllText(outdir+"Attempts.txt",attempts.ToString());
  System.IO.File.WriteAllLines(outdir+"Cuts.tsv",probes);
  System.IO.File.WriteAllLines(outdir+"Settled.tsv",settle);
 }finally{scope?.Dispose();''')
(root/'Output/preview.cs.txt').write_text(template,encoding="utf8")
change('Output/verified/','Output/snapshot/')
change('  var hand=',(root/'Snapshot.cs.txt').read_text(encoding='utf-8-sig')+'\n  var hand=')
(root/'Output/snapshot.cs.txt').write_text(template,encoding='utf8')
change('Output/snapshot/','Output/yaw/')
change('Selected.tsv','Yaw.tsv')
change('var allKeys=keys.Concat(hand.Select(x=>x[0])).ToArray();','var allKeys=hand.Select(x=>x[0]).ToArray();')
change('   for(int i=0;i<5;i++)cam.Render();','''   int slot=key.StartsWith("Yaw2")?202:201;
   var yawSlot=live[slot];
   settle.Add(key+" slot "+slot+" distant "+yawSlot.r.enabled);
   for(int i=0;i<5;i++)cam.Render();''')
change('System.IO.File.WriteAllBytes(outdir+key+".jpg",pic.EncodeToJPG(95));','''System.IO.File.WriteAllBytes(outdir+key+".jpg",pic.EncodeToJPG(95));
   if(key.EndsWith("0")){
    bool old=yawSlot.r.enabled;
    yawSlot.r.enabled=!old;
    foreach(var member in yawSlot.p)member.forceRenderingOff=!old;
    try{ Frame(key+"Alternate"); }
    finally{yawSlot.r.enabled=old;foreach(var member in yawSlot.p)member.forceRenderingOff=old;}
   }''')
template=template[:template.index('  var retained=new HashSet<string>();')]+template[template.index('  System.IO.File.WriteAllLines(outdir+"Settled.tsv"'):]
(root/'Output/yaw.cs.txt').write_text(template,encoding='utf8')

