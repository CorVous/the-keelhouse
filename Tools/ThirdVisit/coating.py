from caliper import *
base=common.replace('new[]{"Pier"}','new[]{"Pier","Bank"}')
base=base[:base.index('  if(objects105.Length<100')]
front=r'''
 var originals126=allr.Where(r=>r.sharedMaterial.shader.name=="Nightjar/Outer Works"&&r.sharedMaterials.Length==1).ToDictionary(r=>r,r=>r.sharedMaterial);
 var async126=ShaderUtil.allowAsyncCompilation;
 var copies126=new Dictionary<string,Dictionary<Material,Material>>();
 var shaders126=new List<Shader>();
 var inventory126=new List<string>{"site\tname\tmaterial\tquay\tzone\tfinish\tvehicle\tink\tmap\tclearance\tfaces"};
 try{
  ShaderUtil.allowAsyncCompilation=false;
  string[] modes123={"Control","Compile","Pigment","Finish","Light","Base","Bare","Repeat"};
  string original126=System.IO.File.ReadAllText("Assets/Nightjar/Works.shader").Replace("\r","");
  foreach(string mode126 in modes123.Skip(1).Take(modes123.Length-2)){
    string src126=original126;
    if(mode126=="Pigment"||mode126=="Bare")src126=src126.Replace("float m=noise(uv*.53)+noise(uv*3.1)*.42;","float m=.71;");
    if(mode126=="Finish"||mode126=="Bare")src126=src126.Replace("if(_FinishKind>.5)albedo*=","if(false)albedo*=");
    if(mode126=="Base"||mode126=="Bare")src126=src126.Replace("if(_Map.z>0){","if(false){");
    if(mode126=="Light"||mode126=="Bare")src126=src126.Replace("[branch] if(dist<45)col+=","if(false)col+=");
    if(mode126!="Compile"&&src126==original126)throw new Exception("Missing probe "+mode126);
    var sh=ShaderUtil.CreateShaderAsset(src126.Replace("\"Nightjar/Outer Works\"","\"Hidden/Nightjar/Coating "+mode126+"\""),false);
    shaders126.Add(sh);
    if(!sh||ShaderUtil.ShaderHasError(sh)||!sh.name.StartsWith("Hidden/"))throw new Exception("Shader "+mode126+" "+string.Join(" ",ShaderUtil.GetShaderMessages(sh).Select(m=>m.message).Take(4)));
    var clones126=new Dictionary<Material,Material>();copies126.Add(mode126,clones126);
    foreach(var m in originals126.Values.Distinct()){
      var clone126=new Material(m){shader=sh};clones126.Add(m,clone126);
      clone126.shaderKeywords=m.shaderKeywords;
      if(clone126.IsKeywordEnabled("_QUAY_LIGHT")!=m.IsKeywordEnabled("_QUAY_LIGHT")||clone126.renderQueue!=m.renderQueue)throw new Exception("Keyword or queue "+m.name);
    }
  }
  void Change123(int j){
    bool temp126=copies126.TryGetValue(modes123[j],out var group126);
    foreach(var pair in originals126)pair.Key.sharedMaterial=temp126?group126[pair.Value]:pair.Value;
  }
'''
start=base.index(' foreach(var site62')
s=base[:start]+front+base[start:]+r'''
  foreach(var r in frustum105.Where(x=>originals126.ContainsKey(x))){
   var m=originals126[r];
   inventory126.Add(string.Join("\t",site62,r.name,m.name,m.IsKeywordEnabled("_QUAY_LIGHT"),m.GetFloat("_Zone"),m.GetFloat("_FinishKind"),m.GetFloat("_Vehicle"),m.GetFloat("_Ink"),m.GetVector("_Map").ToString("F4"),Mathf.Sqrt(r.bounds.SqrDistance(eye62)),Faces105(r)));
  }
  System.IO.File.WriteAllLines(outdir+"Detail.tsv",inventory126);
'''
end=read(t/'Costs/CaliperLimits.cs.txt')
s+=end[end.index('   foreach(float angle105'):end.index('  }finally{')].replace('j==0||j==4||j==5','true')
s+=r'''
   Change123(0);
  }
  foreach(var sh in shaders126)if(ShaderUtil.ShaderHasError(sh))throw new Exception("Compiled "+sh.name+" "+string.Join(" ",ShaderUtil.GetShaderMessages(sh).Select(m=>m.message).Take(4)));
 }finally{
  ShaderUtil.allowAsyncCompilation=async126;
  foreach(var pair in originals126)pair.Key.sharedMaterial=pair.Value;
  foreach(var copy in copies126.Values.SelectMany(m=>m.Values))UnityEngine.Object.DestroyImmediate(copy);
  foreach(var sh in shaders126)if(sh)UnityEngine.Object.DestroyImmediate(sh);
 }
 if(originals126.Any(kv=>kv.Key.sharedMaterial!=kv.Value))throw new Exception("Material restore");
'''
emit('Coating',s)
