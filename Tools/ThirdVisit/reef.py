from pathlib import Path
import sys
p=Path(__file__).parent
tag=sys.argv[1]
assert tag.isalpha()
text=(p/'Output/GroveD.cs.txt').read_text(encoding='utf-8-sig')
section=(p/'Reef.cs.txt').read_text(encoding='utf-8-sig')
a=text.index(' var trial=repeatTurns?')
b=text.index(' }finally{scope?.Dispose()',a)
out=text[:a]+section+'\n }\n'+text[b:]
if len(sys.argv)>2 and sys.argv[2]=='trial':
    ring=(p/'FitReef.cs.txt').read_text(encoding='utf-8-sig').replace('string tag="ReefInspect"','string tag="ReefPreview"')
    out=out[:out.index('var report="')]+ring.replace('// course','return RunCourse();')
(p/'Output'/(tag+'.cs.txt')).write_text(out.replace('GroveD',tag).replace('Tools/Visit/Output/bench/Output/','Tools/ThirdVisit/Output/'),encoding='utf8')

