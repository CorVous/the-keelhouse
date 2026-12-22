"""Build the five original tests in one preview. Preserve every original render and readback."""
from pathlib import Path
import sys
base = Path("Tools/Seventh")
out = base/"Output"
run=sys.argv[1]
assert run in ("Continuous","Second","Third")
file=(out/"NormalSweep.cs.txt").read_text(encoding="utf-8")
stop=' }finally{scope?.Dispose();'
head=file[:file.index(' var names=new[]{"ReverseHomes"')]
tail=file[file.rindex(stop):]
blocks=[]
for tag in ("Sweep","Back","Turns","Stress","Revisit"):
    text=(out/("Normal"+tag+".cs.txt")).read_text(encoding="utf-8")
    start=' var seq=' if tag in ("Stress","Revisit") else ' var names=new[]{"ReverseHomes"'
    block=text[text.index(start):text.rindex(stop)]
    blocks.append("""
 {
  results.Clear();
  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
  cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
  repeatTurns=REPEAT;backwards=BACK;
""".replace("REPEAT",str(tag=="Turns").lower()).replace("BACK",str(tag=="Back").lower())+block+"""
  if(results.Count!=EXPECTED)return "Wrong count for TAG";
 }
""".replace("EXPECTED",str(dict(Sweep=4836,Back=4836,Turns=3600,Stress=5472,Revisit=2052)[tag])).replace("TAG",tag))
source=head+"".join(blocks)+tail
source=source.replace('var outdir="Tools/Seventh/Output/";','var outdir="Tools/Seventh/Output/'+run+'/";')
source=source.replace('if(scene.path!=','if(scene.isDirty || scene.path!=')
# The MCP connection can time out before the full course. Write proof of
# restoration from the editor itself, even when the transport has gone away.
source="object RunCourse(){\n"+source+"""
}
var report="Tools/Seventh/Output/RunLabel.txt";
System.IO.File.WriteAllText(report,"Running");
try{
 var value=RunCourse();
 System.IO.File.WriteAllText(report,value.ToString());
 return value;
}catch(Exception e){System.IO.File.WriteAllText(report,e.ToString());throw;}
""".replace("RunLabel",run)
(out/(run+".cs.txt")).write_text(source,encoding="utf-8",newline="\n")
