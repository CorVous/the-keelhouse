"""Replay all walk profiles on the shore partition export path."""
from pathlib import Path
T=Path(__file__).resolve().parent
o=T/'Output'
base=(o/'SamphireWalkD.cs.txt').read_text(encoding='utf-8-sig')
walk=(T/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
key='  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'
head=base[:base.index(' {\n  results.Clear();')].replace('1920,1080','960,540')
tail=base[base.index(key):]
body=walk[walk.index(' var pool=scene.'):walk.index(key)]
body=body.replace('new[]{"RCloth7"','new[]{"WQuay8","RQuay58","WCrane12","RCloth7"')
code=(head+body+tail).replace('Tools/Visit/Output/bench/Output/SamphireWalkD','Tools/ThirdVisit/Output/SamphireRoute')
assert 'DivideShore' in code and code.count('Output/SamphireRoute')==2
(o/'SamphireRoute.cs.txt').write_text(code,encoding='utf8')
