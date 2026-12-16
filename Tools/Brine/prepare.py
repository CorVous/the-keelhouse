"""Print the selected Roslyn snippet for the local editor connection."""
from pathlib import Path
import sys
base=Path(__file__).resolve().parent
def script(name):
    return (base/(name+'.cs.txt')).read_text(encoding='utf8')
key=sys.argv[1]
if key in ('Install','Trial','Wide'):
    code=script('Partition')+'\n'+script('Install' if key=='Install' else 'Trial')+"""
return new{summary,scene.isDirty};
}finally{foreach(var m in held)if(m&&!EditorUtility.IsPersistent(m))UnityEngine.Object.DestroyImmediate(m);}
"""
    if key=='Wide':
        code=code.replace('camera.fieldOfView=float.Parse(a[7]);','camera.fieldOfView=110;').replace('t<25','t<9')
    if key!='Install':code=code.replace('Tools/Brine/Output/', 'Tools/Brine/Output/'+('Wide' if key=='Wide' else 'Selected')+'/')
elif key in ('Check','Diagnostic'):code=script(key)
else:raise ValueError(key)
print(code)
