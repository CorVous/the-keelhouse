"""Combine the camera from Moor and the reversible night rig from Wake."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
m=(t/'Moor.cs.txt').read_text()
w=(t/'Wake.cs.txt').read_text()
for short in ('Ink','Width','Rail','Touch','Dark','Shape','Cut','Cast'):
 k='Inland'+short
 part=(t/(('InlandShape' if short in ('Cut','Cast') else k)+'.cs.txt')).read_text()
 if short in ('Dark','Shape','Cut','Cast'):
  rig=w[w.index('var nightRoots='):w.index('foreach(var job in visits)Shot("Dark"')]+'Grade("Dark");'+w[w.index('\n }\n}finally{',w.index('Shot("NightMouth"')):w.index('if(tag=="WakeSave")')]
  part=part.replace('// NIGHT HERE',rig if short=='Dark' else rig.replace('Grade(', 'Draw7('))
 s=m[:m.index('var jumps=')].replace('MoorTrial',k)+'try{\n'+part+'\n}finally{\n'+m[m.index(' cam.targetTexture=null;RenderTexture.active=prior;'):m.index('return new{sc.isDirty')]+'return new{sc.isDirty,photos=rows.Count};'
 (t/'Output'/(k+'.cs.txt')).write_text(s)

