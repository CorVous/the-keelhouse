"""Validate restored production representations and report each district and direction independently."""
from pathlib import Path
import csv,shutil,sys,math
T=Path(__file__).resolve().parent
O=T/'Output'
initial=sys.argv[1:]==['initial']
name='CrossingAudit' if initial else 'CrossingFinal'
out=O/name
E=T/'Evidence'/'Laneway'/name
def read(k):return list(csv.DictReader((out/(k+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
log=(O/(name+'.txt')).read_text(encoding='utf-8-sig')
assert all(k in log for k in ('isDirty = False','restored = True','reverted = 0','Count = 1370'))
assert log.split('activeUndo = ')[1].split(',')[0]==log.split('afterUndo = ')[1].split(',')[0]
surveys={int(row['index']):row for row in read('Survey')}
assert len(surveys)==3
for district,triangles,inbound in [(11,53278,300),(324,34172,477.3201)]:
 r=surveys[district]
 if not initial:assert math.isinf(float(r['cut']))
 assert int(r['triangles'])==triangles and r['name'].endswith(' crossing') and r['groups']==r['terminal']=='4'
 assert abs(float(r['inbound'])-inbound)<.01 and abs(float(r['outbound'])-inbound-64)<.01
assert int(surveys[325]['triangles'])==10930
data=read('Trials')
assert len(data)==len(set(x['key'] for x in data))
assert all(int(x['repeat'])==0 for x in data)
summary=['profile\tswitch\tdistrict\tedge\tframes\tlit\tmissing\tflags\tpeak\tview']
files=[]
for layer in (['District'] if initial else ['District','Horizon']):
 for profile,n in [('Wide',24),('High',24),('Reserve',32),('Deck',16)]:
  for district in ([11,324,325] if profile in ('Reserve','Deck') else [11,324]):
   for edge in range(2):
    key=f'{profile}{layer}{district}e{edge}v'
    rows=[x for x in data if x['key'].startswith(key)]
    if not rows and len(data) in (192,384) and profile in ('Reserve','Deck'): continue
    assert {x['key'] for x in rows}=={key+str(i) for i in range(n)}
    assert all(int(x['district'])==district and int(x['boundary'])==edge for x in rows)
    active=sum(int(x['nearArea'])+int(x['farArea'])>0 for x in rows)
    peak=max(rows,key=lambda x:int(x['change']))
    flags=[x for x in rows if int(x['change'])>120]
    assert active>0
    for x in [peak,*flags]:
     for suffix in ('Near','Far'):files.append(x['key']+suffix+'.jpg')
    summary.append('\t'.join(map(str,[profile,layer,district,edge,n,active,n-active,len(flags),peak['change'],peak['key']])))
assert len(data) in ((192,480) if initial else (384,960))
assert len(data)==(480 if initial else 960) or any(int(x['change'])>120 for x in data)
E.mkdir(exist_ok=True)
for file in set(files+['Skyline.tsv','Survey.tsv','Trials.tsv','Parts.tsv','Cutoffs.tsv']):shutil.copyfile(out/file,E/file)
(E/'Summary.tsv').write_text('\n'.join(summary)+'\n',encoding='utf-8')
(E/'Session.txt').write_text(log,encoding='utf-8')
print('\n'.join(summary))

