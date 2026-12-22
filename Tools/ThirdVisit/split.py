"""Split the face savings by shader. Compare a depth-only first pass on rigid surfaces."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'LaceWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]

body=r'''
 var opaque81=allr.Where(r=>r.sharedMaterial.renderQueue<=2500&&r.sharedMaterials.Length==1&&r.sharedMaterial.HasProperty("_KeelSolidCull")).ToArray();
 var materials81=opaque81.ToDictionary(r=>r,r=>r.sharedMaterial);
 var copies81=new Dictionary<(Material,string),Material>();
 var modes81=new[]{"Normal","Copy","BackClay","BackRivet","BackWorks","BackRest","BackAll","Compile","ZClay","ZWorks","ZRivet","ZAll","Full"};
 var zones81=new[]{"Pier","Start"};
 var saved81=ShaderUtil.allowAsyncCompilation;
 var temps82=new Dictionary<(Shader,bool),Shader>();
 try{
  ShaderUtil.allowAsyncCompilation=false;
  string Family82(Material m){
   switch(m.shader.name){
    case "Nightjar/Keelhouse Clay":return "Clay";
    case "Nightjar/Keelhouse Rivetwork":return "Rivet";
    case "Nightjar/Outer Works":return "Works";
    default:return "Rest";
   }
  }
  Shader Program82(Shader s,bool pre){
   if(temps82.TryGetValue((s,pre),out var known))return known;
   var src=System.IO.File.ReadAllText(AssetDatabase.GetAssetPath(s));
   int pos=src.IndexOf("Pass",src.IndexOf("SubShader"));
   if(pre)src=src.Insert(pos,@"Pass {
    Tags { ""LightMode""=""Always"" }
    Cull [_KeelSolidCull]
    ColorMask 0
    ZWrite On
    CGPROGRAM
    #pragma target 4.5
    #pragma multi_compile_instancing
    #pragma vertex vert
    #pragma fragment frag
    #include ""UnityCG.cginc""
    struct In { float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
    struct Out { float4 vertex:SV_POSITION; UNITY_VERTEX_OUTPUT_STEREO };
    Out vert(In v){
      UNITY_SETUP_INSTANCE_ID(v);
      Out o;
      UNITY_INITIALIZE_OUTPUT(Out,o);
      UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
      o.vertex=UnityObjectToClipPos(v.vertex);
      return o;
    }
    half4 frag(Out i):SV_Target { return 0; }
    ENDCG
   }
   ");
   var made=ShaderUtil.CreateShaderAsset(src.Replace(s.name,"Hidden/Split82"+temps82.Count),false);
   temps82.Add((s,pre),made);
   if(!made||ShaderUtil.ShaderHasError(made)||made.passCount!=s.passCount+(pre?1:0))throw new Exception(s.name+string.Join(",",ShaderUtil.GetShaderMessages(made).Select(m=>m.message)));
   return made;
  }
  Material Variant81(Material source,string mode){
   string f=Family82(source);
   if(mode.StartsWith("Back"))mode=(mode=="BackAll"||mode=="Back"+f)?"Back":"Copy";
   else if(mode=="Compile"||mode.StartsWith("Z"))mode=f=="Rest"?"Copy":mode=="ZAll"||mode=="Z"+f?"Z":"Compile";
   if(copies81.TryGetValue((source,mode),out var r))return r;
   var dst=new Material(source);
   copies81[(source,mode)]=dst;
   if(mode=="Back")dst.SetFloat("_KeelSolidCull",2);
   if(mode=="Z"||mode=="Compile"){
    dst.shader=Program82(source.shader,mode=="Z");
    dst.shaderKeywords=source.shaderKeywords;dst.renderQueue=source.renderQueue;
   }
   return dst;
  }
  var out81=new List<string>{"zone\tmode\tpeak\tover2\tover8\tover32\ttotal"};
  foreach(var zone in zones81){
   Ready(zone);
   var slot=opaque81;
   void Pick81(string mode){
    foreach(var r in slot){
     var original=materials81[r];
     r.sharedMaterial=mode=="Normal"||mode=="Full"?original:Variant81(original,mode);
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
    if(key=="Normal"||key.StartsWith("Back")||key=="ZAll")System.IO.File.WriteAllBytes(outdir+zone+key+".jpg",pic.EncodeToJPG(92));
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
  foreach(var s in temps82.Values)if(s)UnityEngine.Object.DestroyImmediate(s);
  ShaderUtil.allowAsyncCompilation=saved81;
 }
 if(materials81.Any(kv=>kv.Key.sharedMaterial!=kv.Value))throw new Exception("Restore");
'''
(o/'Split.cs.txt').write_text((head+body+tail).replace('Tools/Visit/Output/bench/Output/LaceWalkD','Tools/ThirdVisit/Output/Split'),encoding='utf8')
