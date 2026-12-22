from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'LatticeD.cs.txt').read_text(encoding='utf-8-sig')
tag=sys.argv[1]
assert tag in ['FluteStock','FluteSaved','FluteTrial']
body=(t/'Flute.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index('  results.Clear();')]+body+s[s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
(o/(tag+'.cs.txt')).write_text(s.replace('Tools/Visit/Output/bench/Output/LatticeD','Tools/ThirdVisit/Output/'+tag),encoding='utf-8')

