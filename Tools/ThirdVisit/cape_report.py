"""Keep the span comparison diagnostic separate from any installed result."""
from pathlib import Path
import csv, shutil
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/Cape'
D=O/'CapeFamilySample'
def read(name):
    with (D/(name+'.tsv')).open(encoding='utf-8-sig') as stream:
        return list(csv.DictReader(stream,delimiter='\t'))
def save(source, dest):
    (E/dest).write_text(source.read_text(encoding='utf-8-sig').rstrip()+'\n',encoding='utf8')
roster=read('RosterView')
views=read('Results')
changes=read('Changes')
assert len(roster)==116 and sum(row['group']=='tested' for row in roster)==100
assert len(views)==580 and {(int(v['index']),int(v['pose'])) for v in views}=={(n,p) for n in range(116) for p in range(5)}
assert all(int(v['redraw'])==0 for v in views)
assert sum(float(c['trial'])>float(c['old']) for c in changes)==284
for tag,files in [('CapePilot',['Views']),('CapeScale',['Views','Events']),('CapeTrial',['Changes','Trial']),('CapeFamilySample',['Changes','RosterView','Results'])]:
    report=(O/(tag+'.txt')).read_text(encoding='utf-8-sig')
    assert 'restored = True' in report and 'isDirty = False' in report
    save(O/(tag+'.txt'),tag+'.txt')
    for name in files:
        save(O/tag/(name+'.tsv'),tag+name+'.tsv')
summary=['deck\trole\tinsideQueries\tmatches\tdeckSignals\tframeSignals\tbothAbove60\tneither\tinsideLossMax\toutsideLossMax']
for row in roster:
    q=[v for v in views if v['index']==row['index']]
    inside=[v for v in q if v['pose'] in '024']
    outside=[v for v in q if v['pose'] in '13']
    role='pilot' if row['deck'] in ('North return deck','Immersed tube and dry ramps') else 'reserve' if row['group']=='tested' else 'unpaired'
    signals=[(int(v['deckVisible']),int(v['frameVisible'])) for v in inside]
    summary.append('\t'.join(map(str,(row['deck'],role,len(inside),sum(int(v['newMissing'])==0 for v in inside),
        sum(a>0 for a,b in signals),sum(b>0 for a,b in signals),sum(min(a,b)>60 for a,b in signals),
        sum(max(a,b)<=0 for a,b in signals),max(int(v['newMissing']) for v in inside),max(int(v['newMissing']) for v in outside)))))
(E/'Coverage.tsv').write_text('\n'.join(summary)+'\n',encoding='utf8')
for tag,name in [('CapeTrial','WatchOld'),('CapeTrial','WatchNew'),('CapeScale','BroadNew'),('CapeTrial','BroadNew')]:
    shutil.copyfile(O/tag/(name+'.jpg'),E/(tag+name+'.jpg'))
for key in ['B82V1','B9V0','B91V0','B52V1']:
    for state in ['New','Reference']:
        name=key+state+'.png'
        shutil.copyfile(D/name,E/name)
print(len(summary)-1,'assemblies,',len(views),'positions')
