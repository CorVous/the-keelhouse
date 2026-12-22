"""Replay diagnostics. Never treat a zero crop with no visible signal as proof."""
from pathlib import Path
import csv, statistics, shutil
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/SpanReach'
def rows(folder,stem):
    with (folder/(stem+'.tsv')).open(encoding='utf-8-sig') as f:
        return list(csv.DictReader(f,delimiter='\t'))
def keep(p,name):
    (E/name).write_text(p.read_text(encoding='utf-8-sig').rstrip()+'\n',encoding='utf8')
def keep_run(tag,keys):
    p=O/('Soundings'+tag)
    log=p.with_suffix('.txt')
    assert all(x in log.read_text(encoding='utf-8-sig') for x in ['same = True','isDirty = False','restored = True','reverted = 0'])
    keep(log,tag+'.txt')
    for key in keys:keep(p/(key+'.tsv'),tag+key+'.tsv')
    return p
def archive():
    base=keep_run('Reserve',['Changes','Results','Feet','RosterView','Trace'])
    extra=keep_run('Extra',['Trial','Results','Feet'])
    keep_run('Pilot',['Results','RosterView'])
    cases=rows(base,'RosterView')
    a=rows(base,'Results')
    extraViews=rows(extra,'Results')
    original=rows(T/'Evidence/Cape','CapeFamilySampleResults')
    earlier=[v for v in a if int(v['pose'])<5]
    assert len(cases)==116 and len(earlier)==len(original)==580
    for x,y in zip(original,earlier):
        assert all(x[k]==y[k] for k in ('index','pose','field','bias','bearing','pitch'))
        assert abs(float(x['distance'])-float(y['distance']))<.01
    assert len(a)==1270 and len(extraViews)==32
    assert all(int(x['redraw'])==0 for x in a+extraViews)
    assert all(int(x['newMissing'])==0 for x in a+extraViews if x['pose'] not in ['6','8'])
    assert len({(x['index'],x['pose']) for x in rows(base,'Feet')+rows(extra,'Feet') if x['status']=='sampled'})==232
    groups={x['group'] for x in rows(base,'Trace') if x['mirror']=='True'}
    assert all(x['range']==x['copyRange'] for x in rows(base,'Trace') if x['mirror']=='True')
    print('Matched group ranges',len(groups))
    report=['index\tname\trole\tbestView\tdeck\tframes\tstrongEyeDirections\tmaxBeyond\tpastFarPlane']
    for n,c in enumerate(cases):
        assert str(n)==c['index']
        q=[(key,v) for key,arr in [('Reserve',a),('Extra',extraViews)] for v in arr if v['index']==str(n)]
        count=len({v['pose'] for key,v in q if v['pose'] in ('9','10') and int(v['deckVisible'])>60})
        def signal(rec):
            row=rec[1]
            return min(int(row['deckVisible']),int(row['frameVisible']) if c['frame']!='-' else 1e6)
        best=max((r for r in q if r[1]['pose'] not in ['6','8']),key=signal)
        assert signal(best)>60 and count>0
        key,view=best
        maximum=max(int(v['newMissing']) for k,v in q)
        clipped=sum(float(v['distance'])>18000 for k,v in q)
        report.append('\t'.join(map(str,(n,c['deck'],'pilot' if n in (6,9,35,48,52,82,83,91) else 'reserve',
             key+' B'+str(n)+'V'+view['pose'],view['deckVisible'],view['frameVisible'],count,maximum,clipped))))
    (E/'Coverage.tsv').write_text('\n'.join(report)+'\n',encoding='utf8')
    for source,keys in [(base,['B82V1Old','B82V1New','B9V0New','B9V6New','B9V6Reference','B6V10New','B50V9New','B13V9New','B0V9New']),
                        (extra,['B91V9New','B50V17New','B52V17New','B0V10New','B50V10New','B13V10New'])]:
        for k in keys:shutil.copyfile(source/(k+'.png'),E/(source.name[9:]+k+'.png'))
    for stem in ['Broad','Watch']:
        for state in ['Old','New']:
            k=stem+state+'.jpg'
            shutil.copyfile(extra/k,E/k)
def costs():
    q=keep_run('SpanCost',['Paired'])
    sites={}
    for line in (q/'Paired.tsv').read_text(encoding='utf-8-sig').splitlines():
        key,i,start,after,index,end,interval=line.split('\t')
        name,rnd,mode=key.split('|')
        measures=sites.setdefault(name,{}).setdefault(int(rnd),(mode,[]))
        assert measures[0]==mode and len(measures[1])==int(i)
        measures[1].append(float(interval))
    assert len(sites)==14
    report=['site\tmeanBase\tmeanTrial\tmedianBase\tmedianTrial\tmedianPairedDelta\tworsePairs']
    deltas=[]
    for name,m in sites.items():
        assert len(m)==8 and all(len(v)==39 for k,v in m.values())
        means={k:[statistics.mean(v) for t,v in m.values() if t==k] for k in ['base','trial']}
        pairs=[]
        for r in range(0,8,2):
            pair={k:statistics.mean(v) for k,v in [m[r],m[r+1]]}
            pairs.append(pair['trial']-pair['base'])
        deltas.extend(pairs)
        report.append('\t'.join([name]+[f'{fn(means[k]):.5f}' for fn in [statistics.mean,statistics.median] for k in means]+
            [f'{statistics.median(pairs):+.5f}',str(sum(x>0 for x in pairs))]))
    (E/'PairedSummary.tsv').write_text('\n'.join(report)+'\n',encoding='utf8')
    print('Median paired delta',statistics.median(deltas),'worse',sum(x>0 for x in deltas),'of',len(deltas))
if __name__=='__main__':
    archive()
    costs()
