"""Compare opaque drawing costs without making diagnostic substitutions in a build."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'LaceWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
analysis=read(t/'soundings.py')
inspect=analysis[analysis.index(' var site62='):analysis.index(' var selections62=')]
body=r'''
 var opaque81=active62.Where(r=>r.sharedMaterial.renderQueue<=2500&&r.sharedMaterials.Length==1&&!hidden62.Contains(r)).ToArray();
 var materials81=opaque81.ToDictionary(r=>r,r=>r.sharedMaterial);
 var copies81=new Dictionary<(Material,string),Material>();
 var modes81=new[]{"Normal","Copy","Omit","Flat","NoPass","Bare","Back","Full"};
 var zones81=new[]{"Front","Next","Far"};
 var saved81=ShaderUtil.allowAsyncCompilation;
 Shader flat81=null;
 try{
  ShaderUtil.allowAsyncCompilation=false;
  flat81=ShaderUtil.CreateShaderAsset(@"Shader ""Hidden/KeelImpulse""{
   Properties{ _KeelSolidCull(""Face mode"",Float)=0 }
   SubShader{
    Tags{""RenderType""=""Opaque"" ""Queue""=""Geometry""}
    Pass{
     Tags{""LightMode""=""ForwardBase""}
     Cull [_KeelSolidCull]
     CGPROGRAM
     #pragma vertex vert
     #pragma fragment frag
     #include ""UnityCG.cginc""
     float4 vert(float4 p:POSITION):SV_POSITION{return UnityObjectToClipPos(p);}
     float4 frag():SV_Target{return float4(.23,.29,.31,1);}
     ENDCG
    }
    UsePass ""Hidden/Nightjar/Solid Depth/SHADOWCASTER""
   }
   Fallback Off
  }",false);
  if(!flat81||ShaderUtil.ShaderHasError(flat81)||flat81.passCount!=2)throw new Exception("Flat setup");
  Material Variant81(Material source,string mode){
   if(copies81.TryGetValue((source,mode),out var r))return r;
   var dst=new Material(source);
   copies81[(source,mode)]=dst;
   if(mode=="Flat"||mode=="Bare"){
    float c=source.HasProperty("_KeelSolidCull")?source.GetFloat("_KeelSolidCull"):0;
    dst.shader=flat81;dst.SetFloat("_KeelSolidCull",c);dst.renderQueue=source.renderQueue;
   }
   if(mode=="NoPass"||mode=="Bare")dst.SetShaderPassEnabled("ShadowCaster",false);
   if(mode=="Back"&&dst.HasProperty("_KeelSolidCull"))dst.SetFloat("_KeelSolidCull",2);
   return dst;
  }
  var out81=new List<string>{"zone\tmode\tpeak\tover2\tover8\tover32\ttotal"};
  foreach(var zone in zones81){
   var slot=opaque81.Where(r=>{
    float d=r.bounds.SqrDistance(eye62);
    return zone==(d<6400?"Front":d<52900?"Next":"Far");
   }).ToArray();
   void Pick81(string mode){
    foreach(var r in slot){
     var original=materials81[r];
     r.forceRenderingOff=mode=="Omit";
     r.sharedMaterial=mode=="Normal"||mode=="Full"||mode=="Omit"?original:Variant81(original,mode);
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
    if(key=="Normal"||key=="NoPass"||key=="Back"||key=="Omit")System.IO.File.WriteAllBytes(outdir+zone+key+".jpg",pic.EncodeToJPG(92));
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
  foreach(var kv in materials81){kv.Key.sharedMaterial=kv.Value;kv.Key.forceRenderingOff=false;}
  foreach(var p in copies81.Values)if(p)UnityEngine.Object.DestroyImmediate(p);
  if(flat81)UnityEngine.Object.DestroyImmediate(flat81);
  ShaderUtil.allowAsyncCompilation=saved81;
 }
 if(materials81.Any(kv=>kv.Key.sharedMaterial!=kv.Value||kv.Key.forceRenderingOff))throw new Exception("Restore");
'''
(o/'Impulse.cs.txt').write_text((head+inspect+body+tail).replace('Tools/Visit/Output/bench/Output/LaceWalkD','Tools/ThirdVisit/Output/Impulse'),encoding='utf8')
