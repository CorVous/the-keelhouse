from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
key=sys.argv[1]
raw=(o/'PerchD.cs.txt').read_text(encoding='utf-8-sig')
a=raw.index(' views=views.Concat(')
b=raw.index(' }finally{scope?.Dispose();',a)
part=(t/'Wick.cs.txt').read_text(encoding='utf-8-sig')
(o/(key+'.cs.txt')).write_text(raw[:a].replace("Tools/Visit/Output/bench/Output/PerchD/","Tools/ThirdVisit/Output/"+key+"/")+part+'\n'+raw[b:],encoding='utf8')
