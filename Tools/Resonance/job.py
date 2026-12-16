from pathlib import Path
import sys
here=Path(__file__).resolve().parent
def read(name):
 return (here/(name+'.cs.txt')).read_text(encoding='utf-8')
phase=sys.argv[1]
assert phase in ['Before','Final','Save','Saved']
if phase=='Before':print(read('Original'))
else:
 tests=read('Motion')+('\n'+read('Camera') if phase!='Save' else '')
 job=read('Selection')+read('Layout').replace('// TEST',tests).replace('// SAVE',read('Save')if phase=='Save'else '')
 print(job.replace('@phase@',phase).replace('@check@',str(phase=='Saved').lower()).replace('@save@',str(phase=='Save').lower()))
