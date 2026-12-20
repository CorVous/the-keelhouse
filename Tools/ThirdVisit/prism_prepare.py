"""Probe individual renderers in the 39 highlighted steps with the corrected editor driver."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'MirrorWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' int[] oldLevels=null;')]+(t/'Prism.cs.txt').read_text(encoding='utf-8-sig')+'\n'+s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'Prism.cs.txt').write_text(s.replace('Output/MirrorWalk','Output/Prism'),encoding='utf-8')

