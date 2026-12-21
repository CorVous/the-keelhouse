"""Upper bounds from complete levels, development eyes only."""
from pathlib import Path
T=Path(__file__).resolve().parent
O=T/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
def generate(tag,body):
 s=read(O/'SpanReachWalkD.cs.txt')
 head=s[:s.index(' {\n  results.Clear();')]+read(T/'Costs/Turn.cs.txt')
 tail=s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
 helpers=read(T/'shelter_view.py').split("test=r'''")[1].split("'''")[0]
 helpers=helpers[helpers.index(' byte[] take105'):helpers.index(' foreach(var site62')]
 raw=(head+helpers+body+tail).replace('Tools/Visit/Output/bench/Output/SpanReachWalkD','Tools/ThirdVisit/Output/'+tag)
 assert len(raw)<50000 and 'SpanReachWalkD' not in raw
 (O/(tag+'.cs.txt')).write_text(raw,encoding='utf8')
if __name__=='__main__':generate('BridgeTiers',read(T/'BridgeTiers.cs.txt'))
