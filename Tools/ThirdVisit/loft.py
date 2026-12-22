"""Outer Works and Clay cost study. All shader variants are disposable in-memory copies."""
from pathlib import Path
import sys,shutil,csv,statistics as st,collections
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'FarSideD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
materials=read(t/'Costs/Materials.cs.txt').replace('new[]{"Works","Keelhouse","KeelPools","KeelRunoff","KeelSea"}','new[]{"Works","Keelhouse"}').replace('sets["Standard"]','sets["Normal"]')
runner=read(t/'BollardRun.cs.txt').replace('Standard','Normal').replace('Repeat','Full')
def emit(tag,body,mat=materials):
 s=(head+mat+body+runner+'\n'+tail).replace('Tools/Visit/Output/bench/Output/FarSideD','Tools/ThirdVisit/Output/Loft'+tag)
 assert 'FarSideD' not in s and 'Output/Loft'+tag in s
 (o/('Loft'+tag+'.cs.txt')).write_text(s,encoding='utf8')
pilot=r'''
  var sites72=new[]{"Pier"};int rounds72=8,frames72=44;var capture72=new[]{0};
  foreach(string mode74 in new[]{"Recompile","NoLocal","NoNoise","NoMap","NoWear","SimpleWorks","SimpleClay","NoClayWear","SimpleBoth"}){
   foreach(string part74 in panel){
    NewVariant(mode74,part74,src=>{
     string b74=src+"\n ";
     bool works74=part74=="Works";
     if(mode74=="Recompile")return b74;
     if(works74){
      if(mode74=="NoLocal")return src.Replace("if(dist<45)col+=","if(false)col+=");
      if(mode74=="NoNoise")return src.Replace("noise(uv*.53)+noise(uv*3.1)*.42",".71");
      if(mode74=="NoMap")return src.Replace("if(_Map.z>0)","if(false)");
      if(mode74=="NoWear")return src.Replace("if(_FinishKind>.5)","if(false)");
      if(mode74=="SimpleBoth"||mode74=="SimpleWorks")return src.Replace("return half4(col,1);","return half4(i.c.rgb,1);");
     }else{
      if(mode74=="NoClayWear")return src.Replace("if(_FinishKind>.5&&_Water<.5)","if(false)");
      if(mode74=="SimpleBoth"||mode74=="SimpleClay")return src.Replace("return half4(color,1);","return half4(i.tint,1);");
     }
     return b74;
    });
   }
  }
'''
emit('Probe',pilot)

def audit(tag,sites,runs,n):
 p=o/('Loft'+tag)
 q=t/'Evidence/Loft'/tag
 msg=read(p.with_suffix('.txt'))
 assert all(x in msg for x in ['restored = True','same = True','isDirty = False','Count = 1370']),msg
 q.mkdir(parents=True,exist_ok=True)
 shutil.copyfile(p.with_suffix('.txt'),q/'Result.txt')
 for x in ('Visible Frames Probe' if tag in ['Geometry','Court','Seams','Held'] else 'Grid Properties Frames Probe').split(): shutil.copyfile(p/(x+'.tsv'),q/(x+'.tsv'))
 times=collections.defaultdict(list)
 cpu=collections.defaultdict(list)
 names=[]
 for line in read(p/'Probe.tsv').splitlines():
  site,mode,run,num,submit,duration=line.split('\t')
  key=site,mode,int(run)
  assert len(times[key])==int(num)
  times[key].append(float(duration));cpu[key].append(float(submit))
  if mode not in names:names.append(mode)
 assert len(times)==sites*runs*len(names) and all(len(v)==n for v in times.values())
 center={k:st.median(v[3:-2]) for k,v in times.items()}
 full={k:st.mean(v) for k,v in times.items()}
 rows=[['site','mode','central_ms','gain_vs_controls','gain_vs_compile','wins_vs_compile','rounds','inclusive_ms','inclusive_gain_vs_compile','submit_ms']]
 for site in dict.fromkeys(k[0] for k in times):
  for mode in names:
   keys=[(site,mode,i) for i in range(runs)]
   delta=[center[site,'Recompile',i]-center[k] for i,k in enumerate(keys)]
   ctrl=[(center[site,'Normal',i]+center[site,'Full',i])*.5-center[k] for i,k in enumerate(keys)]
   fullgain=[full[site,'Recompile',i]-full[k] for i,k in enumerate(keys)]
   r=[site,mode,st.median(center[k] for k in keys),st.median(ctrl),st.median(delta),sum(v>0 for v in delta),runs,st.mean(full[k] for k in keys),st.median(fullgain),st.median(x for k in keys for x in cpu[k][3:-2])]
   rows.append([round(x,4) if isinstance(x,float) else x for x in r])
   print(*rows[-1])
 with (q/'Cost.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 for site in dict.fromkeys(k[0] for k in times):
  for mode in (['Normal','Grouped','Early'] if tag=='Seams' or (tag=='Held' and site=='Rail2_2') else ['Normal','Fast']):
   path=p/(site+mode+'.jpg')
   if path.exists():shutil.copyfile(path,q/path.name)
if 'probe' in sys.argv:audit('Probe',1,8,44)

# Classification only. No renderer exclusions go into the product.
def survey():
 scan=read(t/'soundings.py').split("scan=r'''")[1].split("'''")[0]
 lines=scan[:scan.index(' Add62("Normal"')]
 lines=lines.replace('var site62="Pier";','var site62="Pier";')
 lines+=r'''
 Add62("Normal",r=>false);
 Add62("Recompile",r=>false);
 Add62("Under",r=>r.sharedMaterial.shader.name=="Nightjar/Undercurrent");
 Add62("Wet",r=>r.bounds.max.y<-.6f&&r.sharedMaterial.renderQueue<=2500);
 Add62("Fen",r=>r.sharedMaterial.shader.name=="Nightjar/Red Fen");
 Add62("Mat",r=>r.sharedMaterial.shader.name=="Nightjar/Last Mat");
 Add62("Deep",r=>r.bounds.SqrDistance(eye62)>160000&&r.sharedMaterial.renderQueue<=2500);
 Add62("ClayFar",r=>r.bounds.SqrDistance(eye62)>160000&&r.sharedMaterial.shader.name=="Nightjar/Keelhouse Clay");
 Add62("ClayNear",r=>r.bounds.SqrDistance(eye62)<=160000&&r.sharedMaterial.shader.name=="Nightjar/Keelhouse Clay");
 Add62("Rivets",r=>r.sharedMaterial.shader.name=="Nightjar/Keelhouse Rivetwork");
 Add62("LocalNear",r=>r.bounds.SqrDistance(eye62)<8100&&r.sharedMaterial.shader.name=="Nightjar/Outer Works");
 Add62("OtherWorks",r=>r.bounds.SqrDistance(eye62)>=8100&&r.sharedMaterial.shader.name=="Nightjar/Outer Works");
 Add62("Full",r=>false);
 var names74=selections62.Keys.ToArray();
 Color32[] baseline74=null;
 var diff74=new List<string>{"site\tangle\tmode\tpeak\tover2\tover8\tover32\ttotal"};
 for(int q=-1;q<6;q++){
  for(int i=0;i<names74.Length;i++){
   string tag=names74[q<0?i:(q/2*5+(q%2==0?i:names74.Length-1-i))%names74.Length];
   try{
    foreach(var r in selections62[tag])r.forceRenderingOff=true;
    if(q>=0)Measure(site62,tag,q,40);
    else{
      SaveFrame(site62+tag);
      var rgb74=pic.GetPixels32();if(baseline74==null)baseline74=rgb74;
      long sum=0;int peak=0,a2=0,a8=0,a32=0;
      for(int j=0;j<rgb74.Length;j++){
       var x=rgb74[j];var y=baseline74[j];int d=Math.Max(Math.Abs(x.r-y.r),Math.Max(Math.Abs(x.g-y.g),Math.Abs(x.b-y.b)));
       if(d>2)a2++;if(d>8)a8++;if(d>32)a32++;peak=Math.Max(peak,d);sum+=d;
      }
      diff74.Add(string.Join("\t",site62,0,tag,peak,a2,a8,a32,sum));
    }
   }finally{foreach(var r in selections62[tag])r.forceRenderingOff=false;}
  }
 }
 if(active62.Any(r=>r.forceRenderingOff))throw new Exception("Unexpected visibility left behind");
 System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
 System.IO.File.WriteAllLines(outdir+"Frames.tsv",diff74);
'''
 emit('Geometry','',lines)
oldrunner=runner
runner=''
survey()
runner=oldrunner
if 'geometry' in sys.argv:audit('Geometry',1,6,40)

pieces=materials.replace('"Works","Keelhouse"','"LastMat","Fen","Keelhouse/Swifts/Rivetwork","Keelhouse/Skein/Undercurrent","ShelteredMist"')
flat=r'''
  var sites72=new[]{"Pier"};int rounds72=6,frames72=42;var capture72=new[]{0};
  foreach(string mode74 in new[]{"Recompile","Mat","Fen","Rivets","Under","Mist","All"}){
   foreach(string file74 in panel){
    NewVariant(mode74,file74,src=>{
     if(mode74=="All"||mode74==new[]{"Mat","Fen","Rivets","Under","Mist"}[Array.IndexOf(panel,file74)]){
      if(file74=="ShelteredMist"){
       int start=src.IndexOf("float len=length(i.relative)");
       int stop=src.IndexOf("ENDCG",start);
       return src.Substring(0,start)+"return float4(.5,.65,.75,.001);\n}\n"+src.Substring(stop);
      }
      return src.Replace("return half4(rgb,1);","return half4(i.col,1);").Replace("return half4(col,1);","return half4(i.c.rgb,1);").Replace("return half4(color,1);","return half4(i.tint,1);");
     }
     return src+"\n ";
    });
   }
  }
'''
emit('Parts',flat,pieces)
if 'parts' in sys.argv:audit('Parts',1,6,42)

# Isolate the terminal court models from the author's near and district tiers.
court=r'''
 var flags75=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 var taper75=skyType.GetMethod("Taper",flags75);
 var compact75=skyType.GetMethod("Compact",flags75);
 var trim75=skyType.GetMethod("LongMembers",methods);
 var temp75=(IDisposable)Activator.CreateInstance(skyType,true);
 var source75=new Dictionary<MeshFilter,Mesh>();
 var variants75=new Dictionary<string,Dictionary<MeshFilter,Mesh>>();
 var rows75=new List<string>{"label\tdistrict\tmode\tfaces\tvertices\tbatch\tcenter\textents\ttrigger\tnear\tfar\tradius\teye"};
 var modes75=new[]{"Normal","Recompile","Snap15","Snap30","Length1","Length2","Length4","Full"};
 foreach(string opt75 in modes75)variants75[opt75]=new Dictionary<MeshFilter,Mesh>();
 try{
  Ready("Pier");
  foreach(var pair75 in pairs){
   var target75=pair75.Value;
   var src75=pair75.Key;
   if(!trial75.Contains(target75))continue;
   var mf75=target75.GetComponent<MeshFilter>();
   if(target75.isPartOfStaticBatch)throw new Exception("Still batched "+target75.name);
   var current75=mf75.sharedMesh;
   source75.Add(mf75,current75);
   int ix75=Array.IndexOf(driver.details,src75);
   int id75=ix75<0?-1:Enumerable.Range(0,distant.Length).First(d=>starts[d]<=ix75&&starts[d+1]>ix75);
   var origin75=id75<0?target75.bounds.center:centers[id75];
   var mat75=target75.localToWorldMatrix;
   var radius75=current75.vertices.Max(z=>Vector3.Distance(mat75.MultiplyPoint3x4(z),origin75));
   foreach(string opt75 in modes75){
    var mesh75=current75;
    if(opt75.StartsWith("Snap"))mesh75=(Mesh)taper75.Invoke(temp75,new object[]{target75,current75,opt75=="Snap15" ? .15f:.30f});
    if(opt75.StartsWith("Length")){
     var ids75=(int[])trim75.Invoke(null,new object[]{current75,mat75,float.Parse(opt75.Substring(6))});
     if(ids75.Length>0)mesh75=(Mesh)compact75.Invoke(temp75,new object[]{current75,ids75});
    }
    variants75[opt75].Add(mf75,mesh75);
    rows75.Add(string.Join("\t",src75.name,id75,opt75,mesh75.GetIndexCount(0)/3,mesh75.vertexCount,current75.vertexCount<65535,target75.bounds.center,target75.bounds.extents,origin75,id75<0?-1:Mathf.Sqrt(enterSquared[id75]),id75<0?-1:Mathf.Sqrt(leaveSquared[id75]),radius75,Vector3.Distance(host.transform.position,origin75)));
   }
  }
  System.IO.File.WriteAllLines(outdir+"Visible.tsv",rows75);
  void Use75(string opt75){foreach(var pair75 in variants75[opt75])pair75.Key.sharedMesh=pair75.Value;}
  var dif75=new List<string>{"site\tangle\tmode\tpeak\tover2\tover8\tover32\ttotal"};
  var look75=host.transform.rotation;
  foreach(int angle in new[]{0,-11,11}){
   host.transform.rotation=Quaternion.AngleAxis(angle,Vector3.up)*look75;
   Color32[] baseline=null;
   foreach(string opt75 in modes75){
    Use75(opt75);
    SaveFrame("Pier"+opt75+(angle==0?"":angle.ToString()));
    var rgb=pic.GetPixels32();if(baseline==null)baseline=rgb;
    long sum=0;int peak=0,a2=0,a8=0,a32=0;
    for(int j=0;j<rgb.Length;j++){
     var x=rgb[j];var y=baseline[j];int d=Math.Max(Math.Abs(x.r-y.r),Math.Max(Math.Abs(x.g-y.g),Math.Abs(x.b-y.b)));
     if(d>2)a2++;if(d>8)a8++;if(d>32)a32++;peak=Math.Max(peak,d);sum+=d;
    }
    dif75.Add(string.Join("\t","Pier",angle,opt75,peak,a2,a8,a32,sum));
   }
  }
  System.IO.File.WriteAllLines(outdir+"Frames.tsv",dif75);
  host.transform.rotation=look75;
  for(int q=0;q<8;q++){
   for(int k=0;k<modes75.Length;k++){
    string opt75=modes75[(q/2*3+(q%2==0?k:modes75.Length-1-k))%modes75.Length];
    Use75(opt75);Measure("Pier",opt75,q,42);
   }
  }
  System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
 }finally{
  foreach(var old in source75)old.Key.sharedMesh=old.Value;
  foreach(var copy in variants75.Values.SelectMany(d=>d.Values).Distinct().Where(m=>m&&!source75.ContainsValue(m)))UnityEngine.Object.DestroyImmediate(copy);
  temp75.Dispose();
 }
'''
pre=r'''
 bool Fit75(MeshRenderer r)=>r.sharedMaterial.name=="The Exchange"&&r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0)>=60000;
 var trial75=pairs.Values.Where(Fit75).ToHashSet();
 var objects=pairs.Values.Where(r=>!trial75.Contains(r)).OrderBy'''
code=(head+court+tail).replace('Tools/Visit/Output/bench/Output/FarSideD','Tools/ThirdVisit/Output/LoftCourt')
assert 'var objects=pairs.Values.OrderBy' in code
(o/'LoftCourt.cs.txt').write_text(code.replace('var objects=pairs.Values.OrderBy',pre),encoding='utf8')
if 'court' in sys.argv:audit('Court',1,8,42)

def across():
 scan=read(t/'soundings.py').split("scan=r'''")[1].split("'''")[0]
 a=scan.index(" var site62=")
 b=scan.index(" var selections62")
 scan=scan[a:b]
 scan=scan.replace('var site62="Pier";\n Ready(site62);','''var estimates76=new List<string>();
 var kinds76=new List<string>();
 var source76=new Dictionary<Renderer,MeshRenderer>();
 foreach(var p76 in pairs)source76.Add(p76.Value,p76.Key);
 var owners76=new Dictionary<Renderer,int>();
 for(int j76=0;j76<distant.Length;j76++){
  owners76[distant[j76]]=j76;
  for(int k76=starts[j76];k76<starts[j76+1];k76++)owners76[details[k76]]=j76;
 }
 var lods76=scene.GetRootGameObjects().SelectMany(go=>go.GetComponentsInChildren<LODGroup>(true)).Concat(root.GetComponentsInChildren<LODGroup>(true)).Distinct().Where(g=>g.enabled&&g.gameObject.activeInHierarchy).ToDictionary(g=>g,g=>g.GetLODs());
 foreach(bool reverse76 in new[]{false,true}){
 foreach(var x76 in live){x76.r.enabled=false;foreach(var item76 in x76.p)item76.forceRenderingOff=false;}
 cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
 foreach(var pose76 in reverse76?views.Reverse():views.AsEnumerable()){
 string site62=pose76[0];
 aim(pose76,shot);ready=false;set(host.transform.position,site62);''')
 scan=scan.replace('foreach(var g62 in scene.GetRootGameObjects().SelectMany(go=>go.GetComponentsInChildren<LODGroup>(true)).Concat(root.GetComponentsInChildren<LODGroup>(true)).Distinct()){','foreach(var g62 in lods76.Keys){').replace('var levels62=g62.GetLODs();','var levels62=lods76[g62];')
 scan=scan.replace('var estimate62=new List<string>{"name','if(estimates76.Count==0)estimates76.Add("site\\treverse\\tdistrict_id\\tname').replace(r'batch\tdistrict"};',r'batch\tdistrict");')
 scan=scan.replace('estimate62.Add(string.Join("\\t",r.name,','''Renderer src76=source76.TryGetValue(r,out var author76)?author76:r;
  int gid76=owners76.TryGetValue(src76,out int match76)?match76:-1;
  estimates76.Add(string.Join("\\t",site62,reverse76?1:0,gid76,src76.name,''')
 scan=scan.replace(' System.IO.File.WriteAllLines(outdir+"Visible.tsv",estimate62);',''' }
 }
 System.IO.File.WriteAllLines(outdir+"Limits.tsv",estimates76);''')
 assert 'estimate62' not in scan
 code=(head+scan+tail).replace('Tools/Visit/Output/bench/Output/FarSideD','Tools/ThirdVisit/Output/LoftAcross')
 (o/'LoftAcross.cs.txt').write_text(code,encoding='utf8')
across()

seams=r'''
 int[] blocks77={314,316,317,318,319,320,325,500};
 var slots77=blocks77.ToDictionary(id=>id,id=>Array.IndexOf(previewSky.skylineDistricts,id));
 var visible77=new List<string>{"site\tid\tfar\tdistance\tenter\tleave\tfaces_full\tfaces_sparse"};
 var dif77=new List<string>{"site\tangle\tmode\tpeak\tover2\tover8\tover32\ttotal"};
 var modes77=new[]{"Normal","Recompile","Grouped","Sparse","Early","Omit","Full"};
 foreach(var v77 in views){
  aim(v77,shot);ready=false;set(host.transform.position,v77[0]);
  var site77=v77[0];if(!new[]{"Pier","Bank","ReverseHomes"}.Contains(site77))continue;
  var flags77=blocks77.ToDictionary(j=>j,j=>distant[j].enabled);
  var original77=blocks77.ToDictionary(j=>j,j=>previewSky.skylineFilters[slots77[j]].sharedMesh);
  foreach(var j in blocks77){
   int z=slots77[j];
   visible77.Add(string.Join("\t",site77,j,flags77[j],Vector3.Distance(host.transform.position,centers[j]),Mathf.Sqrt(enterSquared[j]),Mathf.Sqrt(leaveSquared[j]),previewSky.skylineDetailed[z].GetIndexCount(0)/3,previewSky.skylineReduced[z].GetIndexCount(0)/3));
  }
  var look77=host.transform.rotation;
  void Use77(string label){
    foreach(int j in blocks77){
     bool omit=label=="Omit";
     int z=slots77[j];
     bool grouped=flags77[j]||label=="Grouped"||label=="Early";
     distant[j].enabled=grouped&&!omit;
     for(int i=starts[j];i<starts[j+1];i++)details[i].forceRenderingOff=grouped||omit;
     previewSky.skylineFilters[z].sharedMesh=label=="Sparse"||label=="Early"?previewSky.skylineReduced[z]:original77[j];
    }
  }
  try{
   foreach(int angle in new[]{0,-11,11}){
    host.transform.rotation=Quaternion.AngleAxis(angle,Vector3.up)*look77;
    Color32[] baseline=null;
    foreach(string opt77 in modes77){
     Use77(opt77);
     SaveFrame(site77+opt77+(angle==0?"":angle.ToString()));
     var rgb=pic.GetPixels32();if(baseline==null)baseline=rgb;
     long sum=0;int peak=0,a2=0,a8=0,a32=0;
     for(int j=0;j<rgb.Length;j++){
      var x=rgb[j];var y=baseline[j];int d=Math.Max(Math.Abs(x.r-y.r),Math.Max(Math.Abs(x.g-y.g),Math.Abs(x.b-y.b)));
      if(d>2)a2++;if(d>8)a8++;if(d>32)a32++;peak=Math.Max(peak,d);sum+=d;
     }
     dif77.Add(string.Join("\t",site77,angle,opt77,peak,a2,a8,a32,sum));
    }
   }
   host.transform.rotation=look77;
   for(int q=0;q<6;q++){
    for(int k=0;k<modes77.Length;k++){
     string opt77=modes77[(q/2*3+(q%2==0?k:modes77.Length-1-k))%modes77.Length];
     Use77(opt77);Measure(site77,opt77,q,42);
    }
   }
  }finally{Use77("Normal");}
  foreach(int j in blocks77){
    if(distant[j].enabled!=flags77[j]||previewSky.skylineFilters[slots77[j]].sharedMesh!=original77[j])throw new Exception("Lost district");
    for(int i=starts[j];i<starts[j+1];i++)if(details[i].forceRenderingOff!=flags77[j])throw new Exception("Lost part");
  }
  System.IO.File.WriteAllLines(outdir+"Frames.tsv",dif77);
  System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
  System.IO.File.WriteAllLines(outdir+"Visible.tsv",visible77);
 }
'''
(o/'LoftSeams.cs.txt').write_text((head+seams+tail).replace('Tools/Visit/Output/bench/Output/FarSideD','Tools/ThirdVisit/Output/LoftSeams'),encoding='utf8')
if 'seams' in sys.argv:audit('Seams',3,6,42)

# Blind performance check on other sites. Keep the diagnostic omissions separate.
hold=seams.replace('"Pier","Bank","ReverseHomes"','"Right","West","Ivory","Sound","Arc","Rail2_2","Orchard","Start","Backwash"')
hold=hold.replace('new[]{0,-11,11}','new[]{0,-17,14}').replace('q<6','q<4')
hold=hold.replace('int[] blocks77=',r'''var partial77=new List<string>{"site\tangle\tid\tmode\tactive\toriginal_pixels\tgrouped_pixels\tsparse_pixels\tover8_grouped\tover8_sparse"};
 int[] blocks77=''')
hold=hold.replace('   host.transform.rotation=Quaternion.AngleAxis(angle', '   host.transform.rotation=Quaternion.AngleAxis(angle')
hold=hold.replace('   }\n   host.transform.rotation=look77;',r'''
    Use77("Normal");
    if(angle==0||site77=="Right"||site77=="Ivory"){
     foreach(int j77 in blocks77){
      int z77=slots77[j77];
      Color32[] display77(int n77){
       distant[j77].enabled=n77>0;
       for(int i77=starts[j77];i77<starts[j77+1];i77++)details[i77].forceRenderingOff=true;
       previewSky.skylineFilters[z77].sharedMesh=n77==2?previewSky.skylineReduced[z77]:previewSky.skylineDetailed[z77];
       cam.Render();cam.Render();sync();
       pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);
       return pic.GetPixels32();
      }
      int delta77(Color32[] aa,Color32[] bb){
       int count=0;
       for(int idx77=0;idx77<aa.Length;idx77++){
        var x=aa[idx77];var y=bb[idx77];
        if(Math.Abs(x.r-y.r)>8||Math.Abs(x.g-y.g)>8||Math.Abs(x.b-y.b)>8)count++;
       }
       return count;
      }
      var gone77=display77(0);var full77=display77(1);var sparse77=display77(2);
      partial77.Add(string.Join("\t",site77,angle,j77,"isolate",flags77[j77],delta77(baseline,gone77),delta77(full77,gone77),delta77(sparse77,gone77),delta77(baseline,full77),delta77(baseline,sparse77)));
      Use77("Normal");
     }
    }
   }
   host.transform.rotation=look77;''')
assert 'display77' in hold
hold=hold.replace('  System.IO.File.WriteAllLines(outdir+"Frames.tsv"','  System.IO.File.WriteAllLines(outdir+"Singles.tsv",partial77);\n  System.IO.File.WriteAllLines(outdir+"Frames.tsv"')
(o/'LoftHeld.cs.txt').write_text((head+hold+tail).replace('Tools/Visit/Output/bench/Output/FarSideD','Tools/ThirdVisit/Output/LoftHeld'),encoding='utf8')
if 'held' in sys.argv:
 audit('Held',9,4,42)
 src=o/'LoftHeld'
 dst=t/'Evidence/Loft/Held'
 shutil.copyfile(src/'Singles.tsv',dst/'Singles.tsv')
 for k in ('Right','Ivory','Arc','Start'):
  for label in ('Grouped','Early'):shutil.copyfile(src/(k+label+'.jpg'),dst/(k+label+'.jpg'))

