"""Print a standalone Unity Roslyn editor snippet for preview, write or check."""
import argparse
from pathlib import Path
here=Path(__file__).resolve().parent
def read(name):
    return (here/(name+'.cs.txt')).read_text(encoding='utf-8').strip()+'\n'
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('mode',choices=['preview','write','check'])
mode=parser.parse_args().mode
src=read('Layout').replace('bool write=false;',f'bool write={str(mode=="write").lower()};').replace('bool check=false;',f'bool check={str(mode=="check").lower()};')
photo=read('Photo').replace('@phase@',dict(write='Before',check='Saved',preview='Preview')[mode])
phase=read('Status')
if mode=='write':
    phase+='store.SetActive(false);{'+photo+'}store.SetActive(true);'+read('Save')
else:
    if mode=='check':phase+=read('Check')
    phase+=photo
print(src.replace('// PHASE',phase))
