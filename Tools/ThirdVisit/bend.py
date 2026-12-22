from pathlib import Path
import sys
T=Path(__file__).resolve().parent
tag=sys.argv[1]
assert tag in ('BendPilot','BendTrial','BendSave','BendSaved')
src=(T/'Heel.cs.txt').read_text(encoding='utf-8-sig')
src=src[:src.index('var re=new Dictionary')].replace('string tag="HeelSaved"','string tag="'+tag+'"')
body=(T/'Bend.cs.txt').read_text(encoding='utf-8-sig')
(T/'Output'/(tag+'.cs.txt')).write_text(src+body,encoding='utf8')
