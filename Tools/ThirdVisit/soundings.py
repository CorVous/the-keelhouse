"""Local material and geometry diagnostics on the Vela route. Nothing saved in the scene."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'VelaD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
def write(tag,part):
 s=(head+part+'\n'+tail).replace('Tools/Visit/Output/bench/Output/VelaD','Tools/ThirdVisit/Output/'+tag)
 (o/(tag+'.cs.txt')).write_text(s,encoding='utf8')
scan=r'''
 var site62="Pier";
 Ready(site62);
 var eye62=host.transform.position;
 var planes62=GeometryUtility.CalculateFrustumPlanes(cam);
 var hidden62=new HashSet<Renderer>();
 var tier62=new Dictionary<Renderer,int>();
 foreach(var g62 in scene.GetRootGameObjects().SelectMany(go=>go.GetComponentsInChildren<LODGroup>(true)).Concat(root.GetComponentsInChildren<LODGroup>(true)).Distinct()){
  if(!g62.enabled||!g62.gameObject.activeInHierarchy)continue;
  var s62=g62.transform.lossyScale;
  float span62=g62.size*Mathf.Max(Mathf.Abs(s62.x),Mathf.Abs(s62.y),Mathf.Abs(s62.z));
  float range62=Vector3.Distance(eye62,g62.transform.TransformPoint(g62.localReferencePoint));
  var levels62=g62.GetLODs();
  int selected62=Array.FindIndex(levels62,l=>span62*QualitySettings.lodBias>=range62*2*Mathf.Tan(Mathf.Deg2Rad*cam.fieldOfView*.5f)*l.screenRelativeTransitionHeight);
  for(int j=0;j<levels62.Length;j++)foreach(var r in levels62[j].renderers)if(r){
   if(j!=selected62)hidden62.Add(r);
   tier62[r]=j;
  }
 }
 var active62=allr.Where(r=>r.enabled&&!r.forceRenderingOff).ToArray();
 var estimate62=new List<string>{"name\tmesh\tmaterial\tshader\tqueue\ttier\tdist\tclearance\tverts\tfaces\tbatch\tdistrict"};
 foreach(var r in active62){
  if(hidden62.Contains(r)||!GeometryUtility.TestPlanesAABB(planes62,r.bounds))continue;
  var m62=r.GetComponent<MeshFilter>().sharedMesh;
  int faces62=0;
  if(r.isPartOfStaticBatch)faces62=(int)m62.GetIndexCount(r.subMeshStartIndex)/3;
  else for(int j=0;j<m62.subMeshCount;j++)faces62+=(int)m62.GetIndexCount(j)/3;
  estimate62.Add(string.Join("\t",r.name,m62.name,r.sharedMaterial.name,r.sharedMaterial.shader.name,r.sharedMaterial.renderQueue,tier62.TryGetValue(r,out int tierVal62)?tierVal62:-1,
     Vector3.Distance(eye62,r.bounds.center),Mathf.Sqrt(r.bounds.SqrDistance(eye62)),r.isPartOfStaticBatch?m62.GetSubMesh(r.subMeshStartIndex).vertexCount:m62.vertexCount,faces62,r.isPartOfStaticBatch,distant.Contains(r)));
 }
 System.IO.File.WriteAllLines(outdir+"Visible.tsv",estimate62);
 var selections62=new Dictionary<string,MeshRenderer[]>();
 void Add62(string label,Func<MeshRenderer,bool> yes){selections62.Add(label,active62.Where(yes).ToArray());}
 Add62("Normal",r=>false);
 Add62("Half",r=>false);
 Add62("Depth",r=>false);
 Add62("Local",r=>r.sharedMaterial.name.StartsWith("Lockwater daylight"));
 Add62("Works",r=>r.sharedMaterial.shader.name=="Nightjar/Outer Works");
 Add62("Bank",r=>r.sharedMaterial.shader.name=="Nightjar/Bank nacre");
 Add62("Hull",r=>r.sharedMaterial.shader.name=="Nightjar/Keelhouse Clay");
 Add62("Water",r=>r.sharedMaterial.shader.name.Contains("Water"));
 Add62("Proxy",r=>distant.Contains(r));
 Add62("Over200",r=>r.bounds.SqrDistance(eye62)>40000);
 Add62("Over80",r=>r.bounds.SqrDistance(eye62)>6400);
 Add62("Opaque",r=>r.sharedMaterial.renderQueue<=2500);
 Add62("Alpha",r=>r.sharedMaterial.renderQueue>2500);
 Add62("Full",r=>false);
 var reduced62=RenderTexture.GetTemporary(960,540,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
 var original62=cam.depthTextureMode;
 var keys62=selections62.Keys.Where(k=>k!="Normal"&&k!="Full").ToArray();
 SaveFrame("Pier");
 try{
  for(int q=0;q<6;q++){
   for(int j=-1;j<=keys62.Length;j++){
    string key62=j<0?"Normal":j==keys62.Length?"Full":keys62[(j+q*5)%keys62.Length];
    try{
     if(key62=="Half")cam.targetTexture=reduced62;
     if(key62=="Depth")cam.depthTextureMode=DepthTextureMode.None;
     foreach(var r in selections62[key62])r.forceRenderingOff=true;
     Measure(site62,key62,q,36);
    }finally{
     cam.targetTexture=shot;cam.depthTextureMode=original62;
     foreach(var r in selections62[key62])r.forceRenderingOff=false;
    }
   }
   System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
  }
 }finally{
   RenderTexture.ReleaseTemporary(reduced62);
 }
 if(active62.Any(r=>r.forceRenderingOff))throw new Exception("Unexpected visibility left behind");
'''
write('SoundingsCost',scan)

order=r'''
 var site62="Pier";
 Ready(site62);
 var eye62=host.transform.position;
 var objects62=allr.Where(r=>r.enabled&&!r.forceRenderingOff&&r.sharedMaterials.Length==1&&r.sharedMaterial.renderQueue==2000).ToArray();
 var restore62=objects62.ToDictionary(r=>r,r=>r.sharedMaterial);
 var clones62=new Dictionary<(Material,int,bool),Material>();
 var sort62=cam.opaqueSortMode;
 var planes62=GeometryUtility.CalculateFrustumPlanes(cam);
 var rows62=new List<string>{"site\tmode\tpeak\tabove2\tabove8\tabove32\tmean"};
 var modes62=new[]{"Clone","Layers","Hull","Works","Bands","Fine","NoSort","Front","NoDepthLocal","NoDepthFar","NoDepthHull","NearFirst"};
 var opaque62=new Dictionary<string,Material[]>();
 var async62=ShaderUtil.allowAsyncCompilation;
 try{
 ShaderUtil.allowAsyncCompilation=false;
 foreach(string name62 in modes62){
  var a62=new List<Material>();
  foreach(var r in objects62){
   Material m=restore62[r];
   int q=2000;bool depth=true;
   bool hull=m.shader.name=="Nightjar/Keelhouse Clay";
   bool works=m.shader.name=="Nightjar/Outer Works";
   float distance=Mathf.Sqrt(r.bounds.SqrDistance(eye62));
   if(name62=="Hull"&&hull)q=2010;
   if(name62=="Works"&&works)q=1990;
   if(name62=="Layers")q=hull?2010:m.name.StartsWith("Lockwater daylight")?1990:2000;
   if(name62=="Bands")q=distance<20?1997:distance<70?1998:distance<180?1999:distance<400?2000:2001;
   if(name62=="Fine")q=2000+Mathf.Min(400,(int)(distance/10f));
   if(name62=="NearFirst"&&distance<55)q=1999;
   if(name62=="NoDepthLocal"&&works||name62=="NoDepthFar"&&distance>80||name62=="NoDepthHull"&&hull)depth=false;
   if(!clones62.TryGetValue((m,q,depth),out var clone)){
    clone=new Material(m){hideFlags=HideFlags.HideAndDontSave};
    clone.renderQueue=q;
    if(!depth)clone.SetShaderPassEnabled("ShadowCaster",false);
    clones62.Add((m,q,depth),clone);
   }
   a62.Add(clone);
  }
  opaque62.Add(name62,a62.ToArray());
 }
 void Pick62(string key){
  cam.opaqueSortMode=key=="Front"?UnityEngine.Rendering.OpaqueSortMode.FrontToBack:key=="NoSort"?UnityEngine.Rendering.OpaqueSortMode.NoDistanceSort:sort62;
  bool orig=!opaque62.TryGetValue(key,out var a);
  for(int j=0;j<objects62.Length;j++)objects62[j].sharedMaterial=orig?restore62[objects62[j]]:a[j];
 }
 Color32[] reference62=null;
 foreach(var part in new[]{"Normal"}.Concat(modes62).Concat(new[]{"Full"})){
  Pick62(part);cam.Render();cam.Render();sync();
  pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);
  var rgb=pic.GetPixels32();if(reference62==null)reference62=rgb;
  int n=0,w=0,u=0,peak=0;long total=0;
  for(int j=0;j<rgb.Length;j++){
   var x=rgb[j];var y=reference62[j];
   int d=Math.Max(Math.Abs(x.r-y.r),Math.Max(Math.Abs(x.g-y.g),Math.Abs(x.b-y.b)));
   if(d>2)n++;if(d>8)w++;if(d>32)u++;peak=Math.Max(peak,d);total+=d;
  }
  rows62.Add(string.Join("\t",site62,part,peak,n,w,u,total/(double)rgb.Length));
 }
 System.IO.File.WriteAllLines(outdir+"Pixels.tsv",rows62);
 for(int q=0;q<6;q++){
  for(int j=-1;j<=modes62.Length;j++){
   var mode62=j<0?"Normal":j==modes62.Length?"Full":modes62[(j+q*5)%modes62.Length];
   Pick62(mode62);Measure(site62,mode62,q,42);
  }
  System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
 }
 }finally{
  ShaderUtil.allowAsyncCompilation=async62;cam.opaqueSortMode=sort62;
  foreach(var kv in restore62)kv.Key.sharedMaterial=kv.Value;
  foreach(var m in clones62.Values)UnityEngine.Object.DestroyImmediate(m);
 }
 if(restore62.Any(z=>z.Key.sharedMaterial!=z.Value))throw new Exception("Unrestored materials");
'''
write("SoundingsOrder",order)
compare=r'''
 int Family62(Material m){
  if(!m||m.renderQueue!=2000)return 0;
  if(m.shader.name=="Nightjar/Keelhouse Clay")return 1;
  if(m.shader.name=="Nightjar/Outer Works"&&(m.name=="Lockwater daylight"||m.name=="Lockwater daylight (checked faces)"))return 2;
  return 0;
 }
 var objects62=allr.Where(r=>Family62(r.sharedMaterial)!=0&&r.sharedMaterials.Length==1).ToArray();
 var restore62=objects62.ToDictionary(r=>r,r=>r.sharedMaterial);
 var clones62=new Dictionary<(Material,int),Material>();
 var rows62=new List<string>{"site\tmode\tpeak\tabove2\tabove8\tabove32\tmean"};
 var material62=new List<string>{"name\tshader\tgroup\tuses\tunique_renderers"};
 var modes62=new[]{"Clone","Layers","Hull","Early"};
 var opaque62=new Dictionary<string,Material[]>();
 var async62=ShaderUtil.allowAsyncCompilation;
 try{
 ShaderUtil.allowAsyncCompilation=false;
 foreach(var g62 in objects62.GroupBy(r=>r.sharedMaterial)){
  var m=g62.Key;
  material62.Add(string.Join("\t",m.name,m.shader.name,Family62(m),g62.Count(),g62.Count(r=>!r.isPartOfStaticBatch)));
 }
 System.IO.File.WriteAllLines(outdir+"Materials.tsv",material62);
 foreach(string name62 in modes62){
  var a62=new List<Material>();
  foreach(var r in objects62){
   Material m=restore62[r];int family=Family62(m);
   int q=2000;
   if(name62=="Layers"||name62=="Hull"&&family==1||name62=="Early"&&family==2)q=family==1?2010:1990;
   if(q==2000&&name62!="Clone"){a62.Add(m);continue;}
   if(!clones62.TryGetValue((m,q),out var clone)){
    clone=new Material(m){name=m.name,hideFlags=HideFlags.HideAndDontSave};clone.renderQueue=q;
    clones62.Add((m,q),clone);
   }
   a62.Add(clone);
  }
  opaque62.Add(name62,a62.ToArray());
 }
 void Pick62(string key){
  bool orig=!opaque62.TryGetValue(key,out var a);
  for(int j=0;j<objects62.Length;j++)objects62[j].sharedMaterial=orig?restore62[objects62[j]]:a[j];
 }
 foreach(var site62 in new[]{"Pier","Right","Orchard","ReverseHomes","Arc","Rail2_2","West","Rain","Water_Diving","WatchFar"}){
  Pick62("Normal");Ready(site62);
  Color32[] reference62=null;
  foreach(var part in new[]{"Normal"}.Concat(modes62).Concat(new[]{"Full"})){
   Pick62(part);cam.Render();cam.Render();sync();
   pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);
   var rgb=pic.GetPixels32();if(reference62==null)reference62=rgb;
   int n=0,w=0,u=0,peak=0;long total=0;
   for(int j=0;j<rgb.Length;j++){
    var x=rgb[j];var y=reference62[j];
    int d=Math.Max(Math.Abs(x.r-y.r),Math.Max(Math.Abs(x.g-y.g),Math.Abs(x.b-y.b)));
    if(d>2)n++;if(d>8)w++;if(d>32)u++;peak=Math.Max(peak,d);total+=d;
   }
   if(part=="Normal"||part=="Layers"||w>50)System.IO.File.WriteAllBytes(outdir+site62+part+".jpg",pic.EncodeToJPG(93));
   rows62.Add(string.Join("\t",site62,part,peak,n,w,u,total/(double)rgb.Length));
  }
  System.IO.File.WriteAllLines(outdir+"Pixels.tsv",rows62);
  for(int q=0;q<4;q++){
   for(int j=-1;j<=modes62.Length;j++){
    var mode62=j<0?"Normal":j==modes62.Length?"Full":modes62[(j+q)%modes62.Length];
    Pick62(mode62);Measure(site62,mode62,q,42);
   }
  }
  System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
 }
 }finally{
  ShaderUtil.allowAsyncCompilation=async62;
  foreach(var kv in restore62)kv.Key.sharedMaterial=kv.Value;
  foreach(var m in clones62.Values)UnityEngine.Object.DestroyImmediate(m);
 }
 if(restore62.Any(z=>z.Key.sharedMaterial!=z.Value))throw new Exception("Unrestored materials");
'''
write("SoundingsCompare",compare)
# For the probe only, inline alternative depth passes into temporary shader copies.
depth=read(t/'Costs/Materials.cs.txt').replace('new[]{"Works","Keelhouse","KeelPools","KeelRunoff","KeelSea"}',
 'new[]{"Works","Keelhouse","Littoral","Bloom","Fen","LastMat","WalkingWood","Soundings","Galleries","Molt","Undertone"}')
depth+=r'''
  var sites72=new[]{"Pier"};int rounds72=8,frames72=46;var capture72=new[]{0};
  foreach(string tag64 in new[]{"Recompile","Inline","Position","Only","Pass"}){
   foreach(string name64 in panel){
    NewVariant(tag64,name64,src=>{
     src=src.Replace("\"DeckGrain.cginc\"","\"Assets/Nightjar/DeckGrain.cginc\"");
     string core64="UsePass ""Hidden/Nightjar/";
     int j64=src.IndexOf(core64,StringComparison.Ordinal);
     if(j64<0)throw new Exception("Missing depth "+name64);
     string pass64=src.Substring(j64,src.IndexOf('\n',j64)-j64).TrimEnd();
     bool solid64=pass64.Contains("Solid");
     string raw64=System.IO.File.ReadAllText("Assets/Nightjar/"+(solid64?"Solid":"Yard")+"Depth.shader");
     raw64=raw64.Substring(raw64.IndexOf("Pass {",StringComparison.Ordinal));
     raw64=raw64.Substring(0,raw64.IndexOf("ENDCG",StringComparison.Ordinal)+5)+"\n  }";
     if(tag64=="Recompile")return src+"\n ";
     if(tag64=="Position")raw64=raw64.Replace("TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)","TRANSFER_SHADOW_CASTER(o)");
     if(tag64=="Only"||tag64=="Pass"){
      raw64=raw64.Replace("TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)","o.pos=UnityObjectToClipPos(v.vertex);").Replace("SHADOW_CASTER_FRAGMENT(i)","return 0;").Replace("#pragma multi_compile_shadowcaster","").Replace("V2F_SHADOW_CASTER;","float4 pos:SV_POSITION;");
      if(tag64=="Pass")raw64=raw64.Replace("float4 depthFrag(DepthOutput i):SV_Target","void depthFrag(DepthOutput i)").Replace("return 0;","");
     }
     return src.Replace(pass64,raw64);
    });
   }
  }
'''
depth=depth.replace('string core64="UsePass ""Hidden','string core64=@"UsePass ""Hidden')
runner=read(t/'BollardRun.cs.txt').replace('Standard','Normal').replace('Repeat','Full')
depth=depth.replace('sets["Standard"]','sets["Normal"]')
assert 'sets["Normal"]' in depth and 'Pick72("Normal")' in runner
write('SoundingsDepth',depth+runner)

hold=depth.replace('new[]{"Pier"}','new[]{"ReverseCrest","Rail0_9","Start","Water_Down","Canal","ReverseRain","Right"}').replace("int rounds72=8","int rounds72=4")
assert hold!=depth
write('SoundingsDepthHold',hold+runner)

