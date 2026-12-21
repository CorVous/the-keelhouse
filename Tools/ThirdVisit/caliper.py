"""Estimate the size of actual connected pieces on the current build path."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'SamphireWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
scan=read(t/'soundings.py').split("scan=r'''")[1].split("'''")[0]
scan=scan[scan.index(' var eye62='):scan.index(' var estimate62=')]
pilot=read(t/'shelter_view.py').split("test=r'''")[1].split("'''")[0]
common=pilot[:pilot.index('  int count105=')].replace('$SCAN',scan)
def emit(name,s):
 code=(head+s+tail).replace('Tools/Visit/Output/bench/Output/SamphireWalkD','Tools/ThirdVisit/Output/'+name)
 assert 'SamphireWalkD' not in code
 (o/(name+'.cs.txt')).write_text(code,encoding='utf8')
if __name__=='__main__':
 test=common.replace('new[]{"Pier"}','new[]{"Pier","Bank"}')+read(t/'Costs/Caliper.cs.txt')
 emit("CaliperSurvey",test)
