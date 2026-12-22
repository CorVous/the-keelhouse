"""Run the unmodified Warp camera and district setup, substituting only the measurement loop."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
assert tag in ('SelvageStock','SelvageSaved','SelvageTrial')
s=(o/'WarpD.cs.txt').read_text(encoding='utf-8-sig')
a=s.index('  results.Clear();')
b=s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows')
body=(t/'Selvage.cs.txt').read_text(encoding='utf-8-sig').replace('@mode@',tag)
(o/(tag+'.cs.txt')).write_text((s[:a]+body+s[b:]).replace('Tools/Visit/Output/bench/Output/WarpD','Tools/ThirdVisit/Output/'+tag),encoding='utf8')

