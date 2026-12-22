"""Re-run the held walks unchanged. Include additional silhouette checks on the two new families."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'OffingWalk.cs.txt').read_text(encoding='utf-8-sig')
assert '3109}).ToArray()' in s
s=s.replace('3109}).ToArray()','3109,2477,2478,2479,2480,2482,2484,2921}).ToArray()')
s=s.replace('dir9<((idx9==2508||idx9==2509)?','dir9<((idx9==2508||idx9==2509||idx9==2921||(idx9>=2477&&idx9<=2484))?')
s=s.replace('||score>120||','||score>120||key=="RQuay35"||key=="RYera23"||')
(o/'PrismWalk.cs.txt').write_text(s.replace('Output/OffingWalk','Output/PrismWalk'),encoding='utf8')
