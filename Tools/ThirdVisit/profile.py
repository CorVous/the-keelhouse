"""Profile the build-time render variants in a disposable copy of the official desktop test."""
from pathlib import Path
import sys
O=Path('Tools/ThirdVisit/Output')
label=sys.argv[1]
assert label.isalpha()
s=(O/'FiddlerD.cs.txt').read_text(encoding='utf-8-sig')
i=s.index('results.Clear();');j=s.index('}finally{scope?.Dispose()',i)
folder=O.parent/'Profile'
body=folder/(label+'.cs.txt')
if body.exists():
    insert='\n'.join(p.read_text(encoding='utf-8-sig') for p in (folder/'Camera.cs.txt',body))
else:
    insert=(O/(label+'.inc')).read_text(encoding='utf-8-sig')
s=s[:i]+insert+'\n }\n '+s[j:]
s=s.replace('FiddlerD',label)
(O/(label+'.cs.txt')).write_text(s,encoding='utf-8')

