from pathlib import Path
import sys
t=Path(__file__).resolve().parent
s=(t/'Rim.cs.txt').read_text()
name=sys.argv[1]
assert name in ['HeelStopScan','HeelStopPilot','HeelStopBefore','HeelStopTrial','HeelStopSet','HeelStopCheck','HeelStopRange','HeelStopSaved','HeelStopLook']
p=s[:s.index('var re=new Dictionary')].replace("RimSaved",name)
p+=(t/('HeelspanRange.cs.txt' if name in ['HeelStopRange','HeelStopSaved','HeelStopLook'] else 'HeelStop.cs.txt')).read_text()
p+='\n'+s[s.index(' cam.targetTexture=null;RenderTexture.active=prior;'):s.index('return new{sc.isDirty')]+'return new{sc.isDirty,photos=rows.Count,items=report.Count};'
(t/'Output'/(name+'.cs.txt')).write_text(p)
