"""Generate Unity comparison scripts from the usual desktop test."""
from pathlib import Path
import sys
base=Path('Tools/Seventh')
tag=sys.argv[1]
code=Path('Tools/Tenth/Output/NormalSweep.cs.txt').read_text(encoding='utf-8-sig').replace('var outdir="Tools/Tenth/Output/";','var outdir="Tools/Seventh/Output/";')
a=code.index(' var names=new[]{"ReverseHomes","Right"')
b=code.rindex('}finally{')
test=(base/(tag+'.cs.txt')).read_text(encoding='utf-8-sig')
code=code[:a]+test+'\n'+code[b:]
(base/'Output'/(tag+'.cs.txt')).write_text(code,encoding='utf-8')
