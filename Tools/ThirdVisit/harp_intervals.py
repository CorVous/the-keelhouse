"""Check turn timing in source order and turn angle, including near matches to the Harp_1 hitch."""
from pathlib import Path
import statistics as stats,csv,sys
t=Path(__file__).resolve().parent
u=t.parent/'Visit'/'Output'/'bench'/'Output'
runs='Basin Prism Cove PileDive BelowDeck Vela VelaRepeat Steam Stern Swell FarSide OakSides OakRepeat EdgeWalk LaceWalk CanalWalk PetalWalk PlatformWalk TrussWalk'.split()
if sys.argv[1:]==['current']:runs.extend(['AbutWalk','AbutRepeat'])
d=t/'Evidence'/'HarpRepeat'
d.mkdir(exist_ok=True)
h=['revision\tview\tsample\tyaw\tstart_ms\tsubmission_ms\tqueue_ms\tinterval_ms\tend_ms']
def row(tag,r):
 k,i,time,post,issued,finish,wait=r
 j=int(i)
 yaw=(j-37)*.3*(1 if int(k.split('_')[-1])%2==0 else -1)
 return '\t'.join([tag,k,i,f'{yaw:.1f}',time,f'{float(post)-float(time):.4f}',f'{float(finish)-float(post):.4f}',wait,finish])
out=h.copy()
peaks=h.copy()
turns=['revision\tview\tmean_ms\tmedian_ms\tintervals_under_5\tworst_ms\tsample\tmatching_ms']
for tag in runs:
 p=u/(tag+'D')/'NormalTurns.tsv'
 with p.open(encoding='utf-8-sig') as stream:rows=list(csv.reader(stream,delimiter='\t'))
 assert len(rows)==3600
 for j in range(0,len(rows),75):
  group=rows[j:j+75]
  k=group[0][0]
  assert len({a[0] for a in group})==1 and [int(a[1]) for a in group]==list(range(75))
  waits=[float(r[-1]) for r in group]
  peaks.extend(row(tag,r) for r in group[3:] if float(r[-1])>=16.67)
  if not k.startswith('Harp_'):continue
  match=32 if int(k.split('_')[-1])%2 else 42
  worst=max(waits[3:])
  turns.append('\t'.join(map(str,[tag,k,round(float(group[-1][-2])/75,5),round(stats.median(waits[3:]),5),sum(v<5 for v in waits[3:]),round(worst,5),waits.index(worst),round(waits[match],5)])))
  out.extend(row(tag,r) for r in group[match-4:match+5])
assert len(turns)==6*len(runs)+1
for f,l in [('Turns',turns),('Window',out),('AllStalls',peaks)]:
 (d/(f+'.tsv')).write_text('\n'.join(l)+'\n',encoding='utf8')
print(len(turns)-1,'Harp turns',len(peaks)-1,'intervals >=16.67 at any of eight sites')
print('Harp events',*[l for l in peaks[1:] if '\tHarp_' in l],sep='\n')
print('Same angle (<6ms, total)',sum(float(r.split('\t')[-1])<6 for r in turns[1:]),len(turns)-1)
print('10 longest intervals',*sorted(peaks[1:],key=lambda r:-float(r.split('\t')[-2]))[:10],sep='\n')

