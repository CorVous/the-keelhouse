from pathlib import Path
import sys
t=Path(__file__).resolve().parent
s=(t/'Rim.cs.txt').read_text()
name=sys.argv[1]
assert name in ['HeelspanScan','HeelspanPilot','HeelspanBefore','HeelspanTrial','HeelspanSet','HeelspanCheck','HeelspanRange','HeelspanSaved','HeelspanLook']
p=s[:s.index('var re=new Dictionary')].replace("RimSaved",name)
p+=(t/('HeelspanRange.cs.txt' if name in ['HeelspanRange','HeelspanSaved','HeelspanLook'] else 'Heelspan.cs.txt')).read_text()
p+='\n'+s[s.index(' cam.targetTexture=null;RenderTexture.active=prior;'):s.index('return new{sc.isDirty')]+'return new{sc.isDirty,photos=rows.Count,items=report.Count};'
(t/'Output'/(name+'.cs.txt')).write_text(p)
