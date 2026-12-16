from pathlib import Path
import sys
folder=Path(__file__).parent
def get(n):return (folder/(n+'.cs.txt')).read_text(encoding='utf-8-sig')+'\n'
def job(phase):
 assert phase in ('Before','Final','Save','Saved','Export')
 opening=get('Find')
 if phase=='Export':text=opening.replace('322,326','322,323,326').replace('336,337};','336,337,338};')+get('Export')
 else:
  test='{\n'+get('Motion')+'}\n'+(''if phase=='Save'else get('Camera'))
  if phase=='Before':text=opening.split('bool check=')[0]+test+'return scene.isDirty;'
  else:text=opening+get('Layout').replace('// TEST',test).replace('// SAVE',get('Save')if phase=='Save'else '')
 return text.replace('@phase@',phase).replace('@check@',str(phase=='Saved').lower()).replace('@save@',str(phase=='Save').lower())
if __name__=='__main__':print(job(sys.argv[1]))
