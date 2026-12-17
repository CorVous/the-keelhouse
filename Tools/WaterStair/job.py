from pathlib import Path
import sys
here=Path(__file__).parent
def block(name):return (here/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
def script(phase):
 assert phase in ['Before','Start','Trial','Final','Save','Saved']
 if phase in ('Before','Start'):
  header=block('Layout').split('string stage=')[0]+'var stage="'+phase+'";\n'
  return header+(block('Walk')if phase=='Before'else block('Plates'))+'return scene.isDirty;'
 return (block('Layout').replace('@phase@',phase).replace('// TEST',block('Probe')).replace('// MOTION',block('Walk'))
  .replace('// CAMERA',''if phase=='Save'else '{\n'+block('Plates')+'\n}')
  .replace('// SAVE',block('Save')if phase=='Save'else '').replace('// LIGHTS',block('Lights')))
if __name__=='__main__':print(script(sys.argv[1]))
