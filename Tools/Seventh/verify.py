"""Run after Tools/Tenth/normal.py prepare. Reuse its exact routes, queue, setup and validator."""
import sys
from pathlib import Path
base=Path("Tools/Seventh")
other=Path("Tools/Tenth")
out=base/"Output"
out.mkdir(exist_ok=True)
if sys.argv[1:]==["prepare"]:
    for tag in ("Sweep","Back","Turns","Stress","Revisit"):
        file="Normal"+tag+".cs.txt"
        code=(other/"Output"/file).read_text(encoding="utf-8-sig").replace('var outdir="Tools/Tenth/Output/";','var outdir="Tools/Seventh/Output/";')
        index=code.index(' views=views.Concat(new[]{new[]{"Right"')
        end=code.rindex("}finally{")
        before="""
 var aspect=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Nightjar.KeelAspect")).Single(x=>x!=null);
 var mirrors=entries.ToDictionary(t=>t.next.Last().renderers[0],t=>t.g);
 var batches=gs.Concat(new[]{group}).ToArray();
 var originalLight=RenderSettings.sun.shadows;
 var shadowRoot=new GameObject("Sun shapes"){hideFlags=HideFlags.HideAndDontSave};
 shadowRoot.transform.SetParent(root.transform,false);
 IDisposable scope=null;
 try {
  scope=(IDisposable)aspect.GetMethod("Apply",methods).Invoke(null,new object[]{batches,driver,distant,renderers,splits.ToArray(),pairs,mirrors,shadowRoot});
  int silhouettes=shadowRoot.GetComponentsInChildren<MeshRenderer>(true).Count(r=>r.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly);
  bool realtime=(bool)aspect.GetProperty("Realtime",methods).GetValue(null);
  if(!RenderSettings.sun || (realtime && (silhouettes==0||RenderSettings.sun.shadows!=LightShadows.Soft)) ||
      (!realtime && (silhouettes!=0||RenderSettings.sun.shadows!=LightShadows.None)) || cam.depthTextureMode!=DepthTextureMode.Depth)
      return "Unexpected sun or depth profile";
  System.IO.File.WriteAllText(outdir+"Aspects.txt",string.Join(" ",silhouettes,RenderSettings.sun.shadows,cam.depthTextureMode));
"""
        code=code[:index]+before+code[index:end]+" }finally{scope?.Dispose();if(RenderSettings.sun.shadows!=originalLight)throw new Exception(\"Sun settings not restored\");}\n"+code[end:]
        (out/file).write_text(code,encoding="utf8",newline="\n")
        for run in ("Repeat", "Confirm"):
            (out/(run+file[6:])).write_text(code.replace('"Normal','"'+run),encoding="utf8",newline="\n")
    sample=(out/"NormalSweep.cs.txt").read_text(encoding="utf-8")
    left=sample.index(' var names=new[]{"ReverseHomes"')
    right=sample.rindex(' }finally{scope?.Dispose();')
    for key in ["Views", "Switch", "FogDepth"]:
        payload=(base/(("Views" if key=="Switch" else key)+".cs.txt")).read_text(encoding='utf-8-sig')
        variant=sample[:left]+payload+"\n"+sample[right:]
        if key=="Switch":
            variant=variant.replace(" IDisposable scope=null;", ''' var toggle=aspect.GetMethod("ToggleSun",methods);
 var option=aspect.GetProperty("Realtime",methods);
 if((bool)option.GetValue(null))return "Shadow setting already on";
 IDisposable scope=null;''').replace("  scope=(IDisposable)","  toggle.Invoke(null,null);\n  scope=(IDisposable)")
            variant=variant.replace("}finally{scope?.Dispose();","}finally{if((bool)option.GetValue(null))toggle.Invoke(null,null);scope?.Dispose();")
            variant=variant.replace('Default.png','Real.png')
        (out/(key+".cs.txt")).write_text(variant,encoding="utf-8",newline="\n")
    (out/"CheckProgram.cs.txt").write_bytes((base/"CheckProgram.cs.txt").read_bytes())
else:
    continuous = ("Continuous","Second","Third")
    profile=sys.argv.pop(1) if sys.argv[1:] and sys.argv[1] in ("Repeat","Confirm",*continuous) else "Normal"
    check=(other/"normal.py").read_text(encoding="utf-8").replace('scratch = base / "Output"','scratch = Path("Tools/Seventh/Output")')
    check=check.replace('t>10','t>=7').replace('Over10','AtLeast7').replace('(base/"NormalTimes.tsv")','(Path("Tools/Seventh/NormalTimes.tsv"))')
    prefix = profile+"/Normal" if profile in continuous else profile
    if profile in continuous and len(sys.argv)==1:
        summary=(out/(profile+".txt")).read_text(encoding="utf-8-sig")
        assert all(t in summary for t in ("same = True","isDirty = False","restored = True","reverted = 0","Clustering = True")),summary
        assert (out/profile/"Aspects.txt").read_text(encoding="utf-8-sig")=="0 None Depth"
    check=check.replace('"Normal"+tag+".tsv"',f'"{prefix}"+tag+".tsv"').replace('/NormalTimes.tsv',f'/{profile}Times.tsv')
    exec(compile(check,str(other/"normal.py"),'exec'))
