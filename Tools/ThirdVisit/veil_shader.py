"""Temporary mist shader specializations. Run only after the saved shape check."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'VeilSaved.cs.txt').read_text(encoding='utf8')
part=r'''
 var air111=allr.Where(r=>r.sharedMaterial.shader.name=="Nightjar/Sheltered mist").ToDictionary(r=>r,r=>r.sharedMaterial);
 var async111=ShaderUtil.allowAsyncCompilation;
 var copies111=new Dictionary<string,Dictionary<Material,Material>>();
 var shaders111=new List<Shader>();
 var frames108=new List<string>{"site\tangle\tmode\tpeak\tover2\tover8\tover32"};
 try{
  if(air111.Count!=10)throw new Exception("Expected ten mist batches");
  ShaderUtil.allowAsyncCompilation=false;
  var modes108=new[]{"Control","Early","Compile","Clip","Ray","Repeat"};
  string original111=System.IO.File.ReadAllText("Assets/Nightjar/ShelteredMist.shader").Replace("\r","");
  foreach(string name111 in new[]{"Compile","Early","Clip","Ray"}){
   string src111=original111;
   if(name111=="Early"||name111=="Clip"){
    src111=src111.Replace("clip(peak);","[branch] if(peak<=0)return 0;")
     .Replace("clip(b-a);","[branch] if(b<=a)return 0;");
   }
   if(name111=="Clip"){
    src111=src111.Replace("float inv=rcp", "float lp=len/max(.00001,i.uv.w);float occluder=lp*LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.uv)));float inv=rcp")
      .Replace("float dz=dot(ray,-UNITY_MATRIX_V[2].xyz);","").Replace("float raw=SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.uv));","")
      .Replace("LinearEyeDepth(raw)/max(.00001,dz)","occluder");
   }
   if(name111=="Ray"){
    src111=src111.Replace("float len=length(i.relative);","float len=length(i.relative);float3 chord=i.local-i.eye;")
     .Replace("float inv=rcp(max(dot(dr,dr),1e-12));","float inv=rcp(max(dot(chord,chord),1e-12));")
     .Replace("dot(dr,i.local)*inv","dot(chord,i.local)*inv").Replace("i.local-dr*fromExit","i.local-chord*fromExit")
     .Replace("clip(peak);","[branch] if(peak<=0)return 0;")
     .Replace("sqrt(max(peak*inv,0))","len*sqrt(max(peak*inv,0))").Replace("center=len-fromExit","center=len*(1-fromExit)")
     .Replace("float dz=dot(ray,-UNITY_MATRIX_V[2].xyz);","float dz=i.uv.w/max(1e-4,len);")
     .Replace("clip(b-a);","[branch] if(b<=a)return 0;");
   }
   var sh=ShaderUtil.CreateShaderAsset(src111.Replace("\"Nightjar/Sheltered mist\"","\"Hidden/Nightjar/Mist "+name111+"\""),false);
   shaders111.Add(sh);
   if(!sh||ShaderUtil.ShaderHasError(sh)||!sh.name.StartsWith("Hidden/"))throw new Exception("Shader "+name111+" "+string.Join(" ",ShaderUtil.GetShaderMessages(sh).Select(m=>m.message).Take(4)));
   var clones111=new Dictionary<Material,Material>();copies111.Add(name111,clones111);
   foreach(var m in air111.Values.Distinct())clones111.Add(m,new Material(m){shader=sh});
  }
  void Apply108(string mode108){
    foreach(var pair in air111)pair.Key.sharedMaterial=copies111.TryGetValue(mode108,out var set111)?set111[pair.Value]:pair.Value;
  }
'''
end=r'''
 }finally{
  ShaderUtil.allowAsyncCompilation=async111;
  foreach(var pair in air111)pair.Key.sharedMaterial=pair.Value;
  foreach(var copy in copies111.Values.SelectMany(m=>m.Values))UnityEngine.Object.DestroyImmediate(copy);
  foreach(var sh in shaders111)if(sh)UnityEngine.Object.DestroyImmediate(sh);
 }
 if(air111.Any(kv=>kv.Key.sharedMaterial!=kv.Value))throw new Exception("Material restore");
'''
s=s[:s.index(' var fog108=')]+part+s[s.index('  views=views.Concat(new[]{new[]{"AirWall"'):s.index(' }finally{\n  foreach(var m in fog108)')]+end+s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
s=s.replace('"AirSill","West","AirWall","Right","Pier"','"AirSill","AirWall","Pier"').replace('i<10;i++','i<12;i++').replace('VeilSaved','VeilShader')
assert s.count('i<12;i++')==1
(o/'VeilShader.cs.txt').write_text(s,encoding='utf8')

