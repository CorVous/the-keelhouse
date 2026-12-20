from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
template=(o/'TarnD.cs.txt').read_text(encoding='utf-8-sig')
head=template[:template.index(' {\n  results.Clear();')]
tail=template[template.index(' }finally{scope?.Dispose()'):]
name=sys.argv[1]
turn=(t/'Costs'/'Turn.cs.txt').read_text()
body=(t/'Costs'/(name+'.cs.txt')).read_text()
code=(head+turn+body+tail).replace('Tools/Visit/Output/bench/Output/TarnD','Tools/ThirdVisit/Output/'+name)
(o/(name+'.cs.txt')).write_text(code,encoding='utf8')
