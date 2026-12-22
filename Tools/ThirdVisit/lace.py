"""Generate a same-eye shell contour, appearance and cutoff audit from the installed route test."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage=sys.argv[1]
assert stage in ('Pilot','Trial','Reserve','Check','All','Final')
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
code=r'''
 var ids77=new[]{$GROUPS};
 var sheet77=new List<string>{"index\tgroup\tlevel\tpart\tmesh\ttriangles\tbounds\tspan\tmaterial\tshader\tbatch\tmirror\tcenter\trange"};
 var scores77=new List<string>{"group\tview\ttier\tto\tdistance\trgb\tpriorVisible\tnextVisible\tpriorArea\tnextArea\tlost\tadded\trepeat"};
 var async77=ShaderUtil.allowAsyncCompilation;
 Shader shader77=null;
 try{
 ShaderUtil.allowAsyncCompilation=false;
 shader77=ShaderUtil.CreateShaderAsset(@"Shader ""Hidden/LaceFootprint""{
  SubShader { Pass { Cull Off ZWrite On ZTest LEqual
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include ""UnityCG.cginc""
  float4 vert(float4 p:POSITION):SV_POSITION{return UnityObjectToClipPos(p);}
  float4 frag():SV_Target{return float4(1,1,1,1);}
  ENDCG
  }}
 }",false);
 }finally{ShaderUtil.allowAsyncCompilation=async77;}
 if(!shader77||ShaderUtil.ShaderHasError(shader77))throw new Exception("Mask shader");
 var ink77=new Material(shader77);
 var cb77=new UnityEngine.Rendering.CommandBuffer();
 var driver77=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Widen/Return/Eyes.tsv");
 var old77=new Dictionary<LODGroup,float>();
 try{
 foreach(var g in pool.Concat(mirrors.Values).Distinct())old77.Add(g,g.size);
 foreach(int idx in ids77){
  var gr=pool[idx];var origin77=centersLocal[idx];var levels77=members[idx];
  if(!levels77[0].renderers.Any(r=>r&&r.name.StartsWith("Bloom Lace stair mantle ")))throw new Exception("Unknown "+idx);
  for(int k=0;k<levels77.Length;k++)foreach(var raw in levels77[k].renderers){
   var mesh=raw.GetComponent<MeshFilter>().sharedMesh;
   sheet77.Add(string.Join("\t",idx,gr.name,k,raw.name,mesh.name,mesh.GetIndexCount(0)/3,raw.bounds.center.ToString("F2"),raw.bounds.size.ToString("F2"),raw.sharedMaterial.name,raw.sharedMaterial.shader.name,raw.isPartOfStaticBatch,Shown(raw)!=raw,origin77.ToString("F2"),sizes[idx]/levels77[k].screenRelativeTransitionHeight));
   if(raw.isPartOfStaticBatch)throw new Exception("Combined "+raw.name);
  }
  Color32[] Mask77(int level){
   var bg=cam.backgroundColor;var cm=cam.cullingMask;var flags=cam.clearFlags;bool hdr=cam.allowHDR;
   cam.cullingMask=0;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.allowHDR=false;
   cam.AddCommandBuffer(UnityEngine.Rendering.CameraEvent.AfterEverything,cb77);
   try{
    cb77.Clear();cb77.ClearRenderTarget(true,true,Color.black);
    if(level>=0)foreach(var raw in levels77[level].renderers)
      cb77.DrawMesh(raw.GetComponent<MeshFilter>().sharedMesh,raw.localToWorldMatrix,ink77,0,0);
    return Snap();
   }finally{
    cam.RemoveCommandBuffer(UnityEngine.Rendering.CameraEvent.AfterEverything,cb77);
    cam.cullingMask=cm;cam.clearFlags=flags;cam.backgroundColor=bg;cam.allowHDR=hdr;
   }
  }
  Color32[] Force77(int k){
   try{OverrideLevel(idx,k);return Snap();}finally{ResetLevels();}
  }
  void Compare77(string name,int k,bool keep){
   int next=k+1==levels77.Length?-1:k+1;
   var eye=host.transform.position;ready=false;set(eye,name);
   cam.Render();var base77=Snap();
   var front=Force77(k);var back=Force77(next);var hide=next==-1?back:Force77(-1);
   var first=Mask77(k);var second=Mask77(next);
   int n=0,m=0,drop=0,gain=0;
   for(int p=0;p<first.Length;p++){
    bool u=first[p].r>127,v=second[p].r>127;
    if(u)n++;if(v)m++;if(u&&!v)drop++;if(!u&&v)gain++;
   }
   int d=Diff(front,back);
   scores77.Add(string.Join("\t",idx,name,k,next,Vector3.Distance(eye,origin77),d,Diff(front,hide),Diff(back,hide),n,m,drop,gain,Diff(base77,Snap())));
   if(keep||d>500){
    Save(front,name+"A");Save(back,name+"B");
    Save(first,name+"MaskA");Save(second,name+"MaskB");
   }
  }
  if(idx==1663){
   foreach(var kv in old77)kv.Key.size=kv.Value*1.5f/QualitySettings.lodBias;
   foreach(var point in new[]{"RCloth7","RCloth62"}){
    aim(driver77.Single(l=>l.StartsWith(point+"\t")).Split('\t'),shot);
    Compare77(point,point=="RCloth7"?0:1,true);
   }
  }
  foreach(var kv in old77)kv.Key.size=kv.Value/QualitySettings.lodBias;
  for(int k=0;k<levels77.Length;k++){
   var limit=levels77[k].screenRelativeTransitionHeight;
   if(limit<=0)continue;
   float distance=sizes[idx]/limit/(2*Mathf.Tan(56*Mathf.Deg2Rad));
   foreach(int side in new[]{0,1,2,3}){
    float h=side<2?.58f:9.8f;
    Vector3 at77=origin77+Quaternion.AngleAxis(29+180*(side%2)+(side<2?0:90),Vector3.up)*Vector3.forward*Mathf.Sqrt(Mathf.Max(.01f,distance*distance-(origin77.y-h)*(origin77.y-h)));
    at77.y=h;
    var label77="C"+idx+"L"+k+"V"+side;
    aim(new[]{label77,at77.x.ToString(),at77.y.ToString(),at77.z.ToString(),origin77.x.ToString(),origin77.y.ToString(),origin77.z.ToString(),"112","False"},shot);
    Compare77(label77,k,side==0);
   }
  }
  System.IO.File.WriteAllLines(outdir+"Models.tsv",sheet77);
  System.IO.File.WriteAllLines(outdir+"Views.tsv",scores77);
 }
 }finally{
  ResetLevels();foreach(var kv in old77)kv.Key.size=kv.Value;
  cb77.Release();UnityEngine.Object.DestroyImmediate(ink77);UnityEngine.Object.DestroyImmediate(shader77);
 }
'''

if stage not in ('Pilot','Final'):
 before=r'''
 var initial78=gs.Where(gr=>gr&&gr.enabled&&gr.lodCount>1&&gr.GetLODs()[0].renderers.Any(r=>r&&r.name.StartsWith("Bloom Lace stair mantle ")))
  .SelectMany(gr=>gr.GetLODs()[1].renderers).Where(r=>r).Select(r=>r.GetComponent<MeshFilter>()).Distinct().ToDictionary(x=>x,x=>x.sharedMesh);
'''
 s=s.replace(' var aspect=AppDomain',before+' var aspect=AppDomain')
 code=code.replace(' var ids77=',r'''
void ProtectLace(LOD[] levels, Vector3 center, float size)
{
    float reach = 0;
    int valves = 0;
    foreach (var part in levels[0].renderers)
    {
        if (!part) continue;
        if (part.name.StartsWith("Bloom Lace valve ", StringComparison.Ordinal)) valves++;
        var box = part.bounds;
        var d = box.center - center;
        var edge = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + box.extents;
        reach = Mathf.Max(reach, edge.magnitude);
    }
    if (valves == 0) return;
    for (int k = 0; k < levels.Length; k++)
    {
        float margin = k == 0 ? 104f : k == levels.Length - 1 ? 238f * Mathf.Sqrt(valves) : 200f;
        float distance = (reach + margin) * 2.98f;
        levels[k].screenRelativeTransitionHeight = Mathf.Min(levels[k].screenRelativeTransitionHeight, size / distance);
    }
}
 var changed78=new Dictionary<MeshFilter,Mesh>();
 var ids77=''').replace(' foreach(int idx in ids77){',r'''
 foreach(int idx in ids77)foreach(string mode78 in new[]{"Built","Authored","Moved","Fitted"}){
  bool keep78=mode78=="Fitted"||mode78=="Authored";
  bool delay78=mode78=="Fitted"||mode78=="Moved";
  foreach(var kv in old77)kv.Key.size=kv.Value;
  var layer78=members[idx].ToArray();
  var pivot78=centersLocal[idx];
  foreach(var item78 in layer78[1].renderers){
   var mf78=item78.GetComponent<MeshFilter>();
   if(Shown(item78)!=item78)throw new Exception("Unexpected mirror");
   if(!changed78.ContainsKey(mf78))changed78.Add(mf78,mf78.sharedMesh);
   mf78.sharedMesh=keep78?initial78[mf78]:changed78[mf78];
  }
  if(delay78)ProtectLace(layer78,pivot78,sizes[idx]);
''').replace('var levels77=members[idx];','var levels77=layer78;')
 code=code.replace('idx,gr.name,k,raw.name','idx,mode78,k,raw.name')
 code=code.replace('int next=k+1==levels77.Length?-1:k+1;',r'''
   int next=k+1==levels77.Length?-1:k+1;
   if(name.StartsWith("RCloth")&&delay78){
    float projected77=sizes[idx]*1.5f/(2*Mathf.Tan(49*Mathf.Deg2Rad));
    float dist77=Vector3.Distance(origin77,host.transform.position);
    k=Array.FindIndex(levels77,lv=>projected77>=dist77*lv.screenRelativeTransitionHeight);
    next=k;
   }
   name=mode78+name;''')
 code=code.replace('ResetLevels();foreach(var kv in old77)','ResetLevels();foreach(var kv in changed78)kv.Key.sharedMesh=kv.Value;foreach(var kv in old77)')
 code=code.replace('if(keep||d>500)','if(keep||d>500&&mode78=="Fitted")')
 a=s.index(' // Set the same bias')
 b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)

if stage=='Trial':code=code.replace('104f : k','65f : k')
if stage in ('Check','All'):code=code.replace('104f : k','142f : k')
groups={'Pilot':[1663],'Trial':[1663],'Reserve':[1662,1665,2735],'Check':[1664,2734]}
ids=groups.get(stage,[1662,1663,1664,1665,1666,2734,2735])
code=code.replace('$GROUPS',','.join(map(str,ids)))
if stage=='Final':
 # Run the independent walk after the threshold checks under one application of the build settings.
 # Also sample four extra approach angles outside the original cameras.
 code=code.replace('side in new[]{0,1,2,3}', 'side in new[]{0,1,2,3,4,5,6,7}')
 code=code.replace('float h=side<2?.58f:9.8f;', 'float h=side<4?(side<2?.58f:9.8f):(side<6?2.1f:13.4f);')
 code=code.replace('29+180*(side%2)+(side<2?0:90)','(side<4?29:74)+180*(side%2)+(side%4<2?0:90)')
 code=code.replace('if(keep||d>500)', 'if(keep||d>120)')
 # Retain the fixed-eye tier comparisons at both original visitor views in addition to the actual walk.
 code+=s[a:b].replace('"RCloth7","RCloth15"','"RCloth7","RCloth62","RCloth15"')
s=(s[:a]+code+s[b:]).replace('WalkProfiles','Lace'+stage)
(o/('Lace'+stage+'.cs.txt')).write_text(s,encoding='utf8')
