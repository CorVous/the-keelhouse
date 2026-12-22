"""Read-only unless explicitly building GutterSet. Use the camera and walk setup from Moor."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
m=(t/'Moor.cs.txt').read_text()
tag=sys.argv[1]
assert tag in ['GutterPilot','GutterMid','GutterAll','GutterSet','GutterCheck','GutterLook','GutterSome','GutterFull']
s=m[:m.index('bool pilot=')].replace('MoorTrial',tag)
if tag in ['GutterLook','GutterSome','GutterFull']:
 s+='try{\n'+(t/'GutterRead.cs.txt').read_text()+'\n}finally{\n'
else:
 s+=(t/'Gutter.cs.txt').read_text()
 s=s.replace('// CONTROLLER',m[m.index(' var ctl=foot.AddComponent<CharacterController>'):m.index('var model=AppDomain')])
 s+='\n}finally{\n foreach(var pair in sources)if(pair.Key)pair.Key.sharedMesh=pair.Value;\n foreach(var o in tmp)if(o)UnityEngine.Object.DestroyImmediate(o);\n'
s+=m[m.index(' cam.targetTexture=null;RenderTexture.active=prior;'):m.index('return new{sc.isDirty')]+'return new{sc.isDirty,photos=rows.Count};'
(t/'Output'/(tag+'.cs.txt')).write_text(s)
