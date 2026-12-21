"""Compare fixed material settings against matched shader copies in a transient export."""
from caliper import *
def current(name,s):
 ref=read(o/'OperculumWalkD.cs.txt')
 h=ref[:ref.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
 tail=ref[ref.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
 code=(h+s+tail).replace('Tools/Visit/Output/bench/Output/OperculumWalkD','Tools/ThirdVisit/Output/'+name)
 assert 'OperculumWalkD' not in code and 'PrepareMending' in code
 (o/(name+'.cs.txt')).write_text(code,encoding='utf8')
if __name__=='__main__':
 v=common.replace('new[]{"Pier"}','new[]{"Pier","Bank"}')
 front=read(t/'Costs/Smelter.cs.txt')
 start=v.index(' foreach(var site62')
 s=v[:start]+front+v[start:v.index('  if(objects105.Length<100')]
 s+=r'''
  foreach(var r in frustum105.Where(x=>originals140.ContainsKey(x))){
   var m=originals140[r];
   inventory140.Add(string.Join("\t",site62,r.name,m.name,m.shader.name,Eligible140(r),r.HasPropertyBlock(),m.GetFloat("_FinishKind"),m.GetFloat("_NewSkins"),Mathf.Sqrt(r.bounds.SqrDistance(eye62)),Faces105(r)));
  }
  System.IO.File.WriteAllLines(outdir+"Detail.tsv",inventory140);
'''
 end=read(t/'Costs/CaliperLimits.cs.txt')
 s+=end[end.index('   foreach(float angle105'):end.index('  }finally{')].replace('j==0||j==4||j==5','true')
 s+=r'''
   Change123(0);
  }
  foreach(var sh in shaders140)if(ShaderUtil.ShaderHasError(sh))throw new Exception("Compiled "+sh.name+" "+string.Join(" ",ShaderUtil.GetShaderMessages(sh).Select(m=>m.message).Take(4)));
 }finally{
  ShaderUtil.allowAsyncCompilation=async140;
  foreach(var pair in originals140)pair.Key.sharedMaterial=pair.Value;
  foreach(var copy in copies140.Values.Distinct())UnityEngine.Object.DestroyImmediate(copy);
  foreach(var sh in shaders140)if(sh)UnityEngine.Object.DestroyImmediate(sh);
 }
 if(originals140.Any(kv=>kv.Key.sharedMaterial!=kv.Value))throw new Exception("Material restore");
'''
 current("Smelter",s)
