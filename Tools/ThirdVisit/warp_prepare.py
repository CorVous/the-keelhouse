"""Use the saved build path and cleanup from timing.py prepare StillwaterRepeat."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
source=(o/'StillwaterRepeatD.cs.txt').read_text(encoding='utf-8-sig')
pre=source[:source.index('  results.Clear();')]
post=source[source.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
body=(t/('WarpInspect.cs.txt' if tag=='WarpInspect' else 'Warp.cs.txt')).read_text(encoding='utf-8-sig')
if tag=='WarpSaved':
 at=body.index('  string test9=')
 fragment=body[body.index('  if(test9.StartsWith',at):body.rindex('\n }')]
 body=body[:at]+'''  foreach(string test9 in new[]{"WarpAfter","WarpAfterHold","WarpSight"}){
   var path9="Tools/ThirdVisit/Output/"+test9+"/";
   System.IO.Directory.CreateDirectory(path9);
   foreach(var prefix9 in new[]{"Owners","Members","Corners"})
    System.IO.File.Copy(outdir+prefix9+".tsv",path9+prefix9+".tsv",true);
   foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
   cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
 '''+fragment.replace('outdir+', 'path9+')+'\n  }\n }\n'
else: body=body.replace('@mode@',tag)
(o/(tag+'.cs.txt')).write_text((pre+body+post).replace('Tools/Visit/Output/bench/Output/StillwaterRepeatD','Tools/ThirdVisit/Output/'+tag),encoding='utf8')

