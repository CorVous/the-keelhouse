"""Repeat the two-way walk and cross the expanded districts in Unity."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'SparSky.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace('SparSky','FluteWalk').replace('if(key=="WStair32"', 'if(new[]{"WCloth58","RQuay10","RCloth22","RShore20","RRoad52","RShore72","RCrane5","WQuay56"}.Contains(key)||key=="WStair32"')
(o/'FluteWalk.cs.txt').write_text(s,encoding='utf-8')
s=(o/'LatticeD.cs.txt').read_text(encoding='utf-8-sig')
pre=s[:s.index('  results.Clear();')]
post=s[s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
b=(t/'Warp.cs.txt').read_text(encoding='utf-8-sig')
b='''
  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
  cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
  bool held9=true,pilot9=false;
  var rafts9=batches.Where(g=>g.GetLODs()[0].renderers.Any(r=>r&&
   (r.name=="Open tide"||r.name.StartsWith("Mature shell ")||r.name=="Hearth Lift inspection shutters"||
    r.name.StartsWith("Lace Molt fan ")))).OrderBy(g=>g.name).ToArray();
  if(rafts9.Length!=9)throw new Exception("Incomplete roster "+rafts9.Length);
'''+b[b.index('  var transitions9='):b.index('  if(test9=="WarpSight"){')]+b[b.index('   else foreach(var g9 in rafts9)'):].replace('else foreach(var g9','foreach(var g9')
b=b.replace('var code9=end9.name.Split(\' \').Last();','var code9=g9.name.Replace(" ","_");').replace('aim9.y=.35f;', '').replace('from_raft','from_subject')
b=b.replace('trial9<2','trial9==0').replace('161,206,298,46,117,235','167,215,304,57,122,247')
(o/'FluteEdge.cs.txt').write_text((pre+b+post).replace('Tools/Visit/Output/bench/Output/LatticeD','Tools/ThirdVisit/Output/FluteEdge'),encoding='utf-8')

