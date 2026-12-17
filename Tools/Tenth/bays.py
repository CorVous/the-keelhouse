"""Prepare the hull trials, or verify and summarize completed comparisons."""
import sys
from statistics import median
from cargo import root, assemble, rows, compare, movement, save

out = root/'Output'

def prepare():
    names = ['Rib','BayCheck']
    for name in names:
        assemble(name,names)
    fixed=(out/'Rib.cs.txt').read_text()
    moving=(out/'BayCheck.cs.txt').read_text()
    start=fixed.index(" var errors=new List<string>();")
    middle=moving[moving.index(" var lines=scene."):moving.rindex("}finally{\n foreach(var r in sources")]
    middle=middle.replace('BayCheck','RibMove').replace('run==0?paths','run==1?paths')
    middle=middle.replace('(run+part+Array.IndexOf(paths,key))','(1+run+part+Array.IndexOf(paths,key))')
    end=fixed.rindex("}finally{\n foreach(var r in sources")
    (out/'RibMove.cs.txt').write_text(fixed[:start]+middle+fixed[end:],newline='\n')

    turn=(root/'BayTurns.cs.txt').read_text()
    full=moving[:moving.index(" var errors=new List<string>();")].replace('BayCheckList','BayTurnsList')
    (out/'BayTurns.cs.txt').write_text(full+turn+moving[end_marker(moving):],newline='\n')

def end_marker(text):
    return text.rindex("}finally{\n foreach(var r in sources")

def turns():
    assert sorted(rows('BayTurnsList')) == sorted(rows('BayCheckList'))
    values={}
    for view,arm,run,n,submit,ms in rows('BayTurns'):
        key=(view,arm,int(run))
        assert key not in values and int(n)==10
        values[key]=float(ms)
    views=sorted({k[0] for k in values})
    assert len(views)==115 and len(values)==460
    pairs=[]
    table=[['View','Before0','Sections0','Before1','Sections1','MedianSaving']]
    for v in views:
        trials=[(values[v,'Authored',i],values[v,'Variant',i])for i in range(2)]
        table.append([v,*trials[0],*trials[1],median(x-y for x,y in trials)])
        pairs.extend(trials)
    print('Paired turns',len(pairs),'saving',median(x-y for x,y in pairs),'wins',sum(x>y for x,y in pairs))
    for times in zip(*pairs):
        print('passes',sum(v<=10 for v in times),'p95',sorted(times)[-1-len(times)//20],'max',max(times))
    save('BayTurns',table)


def views(tag):
    d=rows(tag+'Views')
    p=rows(tag+'Pixels')
    assert len(d)==226 and len(p)==113 and len({r[0] for r in p})==113
    deltas=[]
    table=[['View','OriginalDrawBounds','NewDrawBounds','OriginalTriangles','NewTriangles',
            'SavedTriangles','Peak','Above12','Above48']]
    for a,b,img in zip(d[::2],d[1::2],p):
        assert a[0]==b[0]==img[0] and a[1]=='Authored' and b[1]==img[1]=='Variant'
        assert img[6]=='0'
        delta=int(a[3])-int(b[3])
        deltas.append(delta)
        table.append([a[0],a[2],b[2],a[3],b[3],delta,*img[2:5]])
    print(tag,'median triangle change',median(deltas),'max channel',max(int(r[2]) for r in p),
          'above 12/48',*[sum(int(r[i]) for r in p)for i in (3,4)])
    return table

def main():
    if sys.argv[1:]==['--prepare']:
        prepare()
        return
    save('RibTimes',[['Trial','View','Pairs','BeforePass','AfterPass','Faster',
                      'Before','After','Saving','BeforeMax','AfterMax'],*compare('Rib')])
    movement('RibMove')
    movement('BayCheck')
    a,b=rows('RibList'),rows('BayCheckList')
    assert sorted(a)==sorted(r[:6] for r in b)
    assert len(b)==41 and sum(int(r[2]) for r in b)==198
    assert sum(int(r[5]) for r in b)==957390
    print('Bytes',sum(int(r[6]) for r in b),'with colliders',sum(r[7]=='True' for r in b))
    before=views('Rib')
    after=views('BayCheck')
    assert [r[1:6] for r in before]==[r[1:6] for r in after]
    save('BayViews',after)
    turns()

if __name__=='__main__':
    main()
