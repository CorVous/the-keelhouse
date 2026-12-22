"""Test welded positions on the far copies. The first two districts and other sites run separately."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
mode=sys.argv[1]
assert mode in ['Study','Check']
s=(o/'BreakSpan.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace('BreakSpan','Break'+mode)
src=(t.parent.parent/'Assets/Editor/Nightjar/KeelDistant.cs').read_text(encoding='utf-8-sig')
compact=src[src.index('        Mesh Compact('):].rsplit('    }',1)[0]
for short,full in [('InvalidDataException','System.IO.InvalidDataException'),('Buffer.BlockCopy','System.Buffer.BlockCopy'),('IndexFormat.','UnityEngine.Rendering.IndexFormat.'),('MeshUpdateFlags.','UnityEngine.Rendering.MeshUpdateFlags.')]:compact=compact.replace(short,full)
body=(t/'BreakGrid.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace(' var all33=', ' var temporary=new List<Mesh>();\n'+compact+'\n'+body+'\n var all33=')
s=s.replace('  var box=q.r.localBounds;', '''  if(i!=316&&i!=319)continue;
  foreach(float step in new[]{.35f,.6f,1f}){
  simple=Taper(q.r,fine,step);
  var box=q.r.localBounds;''')
s=s.replace('var name="Q"+i','var name="G"+Mathf.RoundToInt(step*100)+"Q"+i')
s=s.replace('candidate\\toriginal\\tadded\\tlost','candidate\\toriginal\\tadded\\tlost\\tstep\\tfaces\\tvertices')
s=s.replace('plus33,minus33));','plus33,minus33,step,simple.GetIndexCount(0)/3,simple.vertexCount));')
s=s.replace('q.r.forceRenderingOff=false;}\n }','q.r.forceRenderingOff=false;foreach(var m in temporary)UnityEngine.Object.DestroyImmediate(m);temporary.Clear();}\n  }\n }')
if mode=='Check':
 s=s.replace('if(i!=316&&i!=319)continue;','').replace('.35f,.6f,1f','.6f')
s=s.replace('    if(Diff(a,b)>20||j==6)','    if(Diff(a,b)>20||j==6||j==9)')
(o/('Break'+mode+'.cs.txt')).write_text(s,encoding='utf8')

