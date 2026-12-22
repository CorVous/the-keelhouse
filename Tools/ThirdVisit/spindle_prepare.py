"""Freeze two pilot directions. Keep new cross and elevated cameras out of tuning."""
from pathlib import Path
import sys,subprocess
t=Path(__file__).resolve().parent
o=t/'Output'
label=sys.argv[1]
tag=label.replace('Arch','Spindle',1)
assert tag in ('SpindleOld','SpindleNew','SpindleWalk','SpindleEdges','SpindleReplay')
base='LoomWalk' if tag.endswith('Walk') else 'LoomEdgesNew' if tag.endswith('Edges') else 'LoomNew'
subprocess.run([sys.executable,'-B',str(t/('loom_edges.py' if base=='LoomEdgesNew' else 'loom_prepare.py')),base],check=True)
s=(o/(base+'.cs.txt')).read_text(encoding='utf-8-sig').replace('Output/'+base,'Output/'+label)
if base=='LoomNew':
 s=s.replace('1066,1067,1068,1096,1671,2747,2760,3210','2744,2745')
 s=s.replace('foreach(var r9 in lev9[0].renderers)','foreach(var r9 in lev9.Take(2).SelectMany(l=>l.renderers))')
 s=s.replace('layer9[Math.Min(j9,layer9.Length-1)]','layer9[Math.Max(0,Math.Min(j9,layer9.Length-1))]')
 s=s.replace(r'0.25\t0.5\t0.8\t1.2\t2.0',r'1.2\t2\t3\t4\t6\t8\t12')
 s=s.replace('.25f,.5f,.8f,1.2f,2f','1.2f,2f,3f,4f,6f,8f,12f')
 s=s.replace('dir9==0||dir9==7','dir9==0||dir9==2||dir9==7')
 if tag!='SpindleReplay':
  assert '9,-64,141,178,-120' in s
  s=s.replace('9,-64,141,178,-120,33,82,113,208,259,289','9,-51,141,160,-134,56,97,129,189,233,289')
  s=s.replace('-1f,-8f,-3f,-9f,-2f,4f,-26f,-36f,-20f,-31f,-1f','-1f,-6f,-3f,-4f,-5f,1f,-23f,-40f,-15f,-22f,-1f')
  s=s.replace('dir9==0||dir9==2||dir9==7||dir9==9','dir9==0||dir9==2||dir9==3||dir9==5||dir9==7||dir9==9')
  s=s.replace('||score21>350','||((idx9==2751||idx9==2749||idx9==3205)&&(dir9==3||dir9==9))||score21>350')
if base=='LoomWalk':
 s=s.replace('new[]{"RYera14","WCloth77"','new[]{"WStair38","WYera13","RCloth56","RYera14","WCloth77"')
(o/(label+'.cs.txt')).write_text(s,encoding='utf-8')
