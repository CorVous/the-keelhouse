"""Print a standalone Unity Roslyn editor snippet for preview, write or check."""
import argparse
from pathlib import Path
here=Path(__file__).resolve().parent
def read(name):
    return (here/(name+'.cs.txt')).read_text(encoding='utf-8').strip()+'\n'
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('mode',choices=['preview','write','check'])
parser.add_argument('--point',action='store_true',help='The Last Sounding only')
args=parser.parse_args()
mode=args.mode
src=read('Layout').replace('bool write=false;',f'bool write={str(mode=="write").lower()};').replace('bool check=false;',f'bool check={str(mode=="check").lower()};')
photo=read('Photo').replace('@phase@',dict(write='Before',check='Saved',preview='Preview')[mode])
phase=read('Status')
if mode=='write':
    phase+='store.SetActive(false);{'+photo+'}store.SetActive(true);'+read('Save')
else:
    if mode=='check':phase+=read('Check')
    phase+=photo
script=src.replace('// PHASE',phase)
if args.point:
    import re
    for old,new in [
        ('Verge/Output/','Verge/Output/Point/'),('Tide rail and joints','The Last Sounding'),
        ('Keelhouse/Verge"','Keelhouse/Sounding"'),('","Verge"','","Sounding"'),
        ('specs.Length<18','specs.Length!=2'),('Verge deck and rails','Sounding deck and rails'),
        ('Salt kerbs and aprons','Last sounding kerb'),('levels.Length!=29','levels.Length!=1'),
        ('i<29','i<1'),('i+29*j','i+j'),
        ('All 58 meshes, deck and rail collider and 29 near/far pairs','Both meshes, balcony surface, guard rail and near/far pair'),
        ('Fit the Salt climb','Fit the end of Salt')]:
        script=script.replace(old,new)
    script=re.sub(r'if\(wall!=36678.+return result;','if(wall!=192||failure!=0||checks.Count!=0||lines.Length!=4082||after.Count!=0)return result;',script)
print(script)
