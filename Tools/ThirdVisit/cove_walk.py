"""Retain the previous route and test all 17 groups at each switch."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'PrismWalk.cs.txt').read_text(encoding='utf-8-sig')
groups="793,794,795,796,797,798,800,801,802,803,2923,2924,2929,2930,2931,2932,2933"
assert '2484,2921}).ToArray()' in s
s=s.replace('2484,2921}).ToArray()','2484,2921,'+groups+'}).Distinct().ToArray()')
s=s.replace('dir9<((idx9==2508','dir9<((idx9<804||(idx9>=2923&&idx9<=2933)||idx9==2508')
s=s.replace('||score>120||','||score>120||key=="RQuay8"||')
(o/'CoveWalk.cs.txt').write_text(s.replace('Output/PrismWalk','Output/CoveWalk'),encoding='utf8')
