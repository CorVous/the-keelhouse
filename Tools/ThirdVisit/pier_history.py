"""Performance history at current slow spots. Observational comparisons only."""
import csv,statistics
from pathlib import Path
E=Path(__file__).resolve().parent/'Evidence'
names='Quiet Lark Pale Wash Draft Coast Stay Grove Tine Reef Yarn Shunt Calcite Facet Reach ReachFinal Inland Crestline Gutter Selvedge Tackle TackleRepeat Bolt Heelspan HeelStop JointBay Shoal Sounder Rib Weir Net Stillwater StillwaterRepeat Warp Selvage Lattice Fluted Mirror Yard Sill Loom Clothwork Lintel Offing Basin Prism Cove PileDive BelowDeck Vela VelaRepeat Steam Stern Swell FarSide OakSides OakRepeat'.split()
series={}
for n in names:
 with (E/n/'Change.tsv').open() as f:rows=list(csv.DictReader(f,delimiter='\t'))
 d={r['View']:float(r['current']) for r in rows}
 assert len(rows)==len(d)==124 and (not series or series['v6'].keys()==d.keys())
 if not series:series['v6']={r['View']:float(r['v6']) for r in rows}
 series[n]=d
sites=[k for k,v in series['OakRepeat'].items() if v>=5]
def values(d):return [statistics.median(d.values()),sum(t<5 for t in d.values()),*(d[k] for k in sites)]
def line(label,vs):return '\t'.join([label,*[str(round(v,5)) for v in vs]])
header='\t'.join(['run','median','areas_under_5',*sites])
out=[header]+[line(n,values(d)) for n,d in series.items()]
(E/'Tiers'/'History.tsv').write_text('\n'.join(out)+'\n')
g=[header]
for ix in range(0,len(names),4):
 group=names[ix:ix+4]
 a=list(zip(*(values(series[k]) for k in group)))
 g.append(line(group[0]+'-'+group[-1],[statistics.median(v) for v in a]))
(E/'Tiers'/'Blocks.tsv').write_text('\n'.join(g)+'\n')
for x in g:print('\t'.join(x.split('\t')[:6]))

