from pathlib import Path
import sys
root=Path(__file__).parent
def block(name):return (root/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
def job(phase):
 assert phase in ['Before','Final','Save','Saved']
 if phase=='Before':return block('Layout').split('string stage=')[0]+block('Camera').replace('@phase@',phase)+'return views.Length;'
 return (block('Layout').replace('// TEST',block('Test'))
  .replace('// CAMERA',''if phase=='Save'else block('Camera'))
  .replace('// SAVE',block('Save')if phase=='Save'else '').replace('@phase@',phase))
if __name__=='__main__':print(job(sys.argv[1]))
