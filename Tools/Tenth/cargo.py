"""Paired rendering costs. Run with the editor trials from 62d58be3."""
from collections import defaultdict
from pathlib import Path
from statistics import median
import sys

root = Path('Tools/Tenth')

def rows(f):
    return [line.split('\t') for line in (root/'Output'/(f+'.tsv')).read_text().splitlines()]

def compare(tag):
    pairs=defaultdict(dict)
    for view,arm,run,count,submit,elapsed in rows(tag):
        assert count=='12' and arm in ('Authored','Variant')
        assert arm not in pairs[view,int(run)]
        pairs[view,int(run)][arm]=float(elapsed)
    paths=['Right','Pier','Harp','Rail2_1','WatchSea']
    assert set(pairs)=={(k,i) for k in paths for i in range(12)}
    for key in paths+['All']:
        a,b=zip(*[(v['Authored'],v['Variant']) for (k,i),v in pairs.items() if key in (k,'All')])
        d=[x-y for x,y in zip(a,b)]
        yield [tag,key,len(d),sum(x<=10 for x in a),sum(y<=10 for y in b),sum(v>0 for v in d),
               median(a),median(b),median(d),max(a),max(b)]


trials=['Caster','Bias','Cargo','Hold','Stow','Port']

def assemble(tag, names=trials):
    """Reuse the same Ship scene preparation, controller and finally block."""
    assert tag in names
    ship=(root/'Ship.cs.txt').read_text()
    setup=ship[:ship.index("var original=new")]
    survey=ship[ship.index("try{\n foreach(var g in gs)"):ship.index(" var errors=new List<string>();")]
    cleanup=ship[ship.rindex(" foreach(var x in live){"):ship.rindex("return new{scene.isDirty,")]
    trial=(root/(tag+'.cs.txt')).read_text()
    assert trial.count('// SHIP_SURVEY')==trial.count('// SHIP_CLEANUP')==1
    script=setup+trial.replace('// SHIP_SURVEY',survey).replace('// SHIP_CLEANUP',cleanup)
    (root/'Output').mkdir(exist_ok=True)
    (root/'Output'/(tag+'.cs.txt')).write_text(script,newline='\n')

def movement(tag='Port'):
    routes=defaultdict(dict)
    for k,run,arm,b,sub,ms,logic,work,d in rows(tag):
        key=(int(run),int(b),arm)
        assert key not in routes[k]
        routes[k][key]=(float(ms),work,d)
    assert len(routes)==8
    table=[['Route','Pairs','BeforePass','AfterPass','Faster','BeforeMedian','AfterMedian','Saving','BeforeP95','AfterP95','BeforeMax','AfterMax']]
    def add(name,samples):
        a,b=zip(*samples)
        d=[x-y for x,y in samples]
        p95=lambda x: sorted(x)[len(x)-1-len(x)//20]
        table.append([name,len(d),sum(x<=10 for x in a),sum(y<=10 for y in b),sum(v>0 for v in d),
                      median(a),median(b),median(d),p95(a),p95(b),max(a),max(b)])
    full=[]
    for k,r in sorted(routes.items()):
        assert len(r)==96
        moves=[]
        for run in range(2):
            for i in range(24):
                a,b=r[run,i,'Authored'],r[run,i,'Variant']
                assert a[1:]==b[1:]
                moves.append((a[0],b[0]))
        add(k,moves)
        full.extend(moves)
    add('All',full)
    save(tag+'Times',table)

def save(name,table):
    s=''.join('\t'.join(str(round(x,4)) if isinstance(x,float) else str(x) for x in r)+'\n' for r in table)
    (root/(name+'.tsv')).write_text(s,newline='\n')
    print(s)

def main():
    if sys.argv[1:]==['--prepare']:
        for tag in trials:
            assemble(tag)
        return
    table=[['Trial','View','Pairs','BeforePass','AfterPass','Faster','Before','After','Saving','BeforeMax','AfterMax']]
    for tag in trials:
        if tag!='Port':
            table.extend(compare(tag))
        if tag!='Caster':
            img=rows(tag+'Pixels')
            assert len(img)==len({r[0] for r in img})==(5 if tag=='Cargo' else 113)
            assert all(int(r[6])==0 for r in img)
            print(tag,'images',len(img),'peak',max(int(r[2]) for r in img),
                  'above 12 and 48',*[sum(int(r[i]) for r in img) for i in [3,4]])
    save('CargoTimes',table)
    movement()

if __name__=='__main__':
    main()
