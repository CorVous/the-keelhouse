"""Check C01 through C11 using the archived audio, motion and support measurements."""
from check_views import tab,distinct,total,maxv,cover
from pathlib import Path
import collections,itertools,statistics
def bells():
    before=tab('Belfry/Install',False)
    after=tab('Belfry/Saved',False)
    assert len(before)==len(after)==len({v[1] for v in before})==7
    for x,y in zip(before,after):
        assert x[:3]==y[:3] and x[3]!=x[4]==y[3]==y[4] and x[5]==y[5]
        assert (Path(__file__).resolve().parents[2]/y[1]).is_file()
    records=tab('Belfry/Sources',False)
    assert len(records)==180 and all(r[6]=='Conductor bell' for r in records)
    cars=collections.Counter((x[0],x[1]) for x in records)
    assert collections.Counter(cars.values())=={2:26,4:32}
    assert all(x[2]==x[5] and x[4]==x[10] for x in records if x[2].startswith('Cord'))
    print('C01: 7 installed/saved meshes. The 180 mounting rows describe 26 lifts and 32 trolleys.')
def sound():
    # This file filters clip-bearing AudioSources. Do not use its total as the scene inventory.
    s=tab('Sound',False)
    assert len(s)==223 and {int(x[12]) for x in s if x[12]!='-1'}==set(range(151))
    assert {x[1] for x in s if x[14]=='0'}=={'Quay wash','Vault draft','Weather side'}
    r=tab('Wash');cover(r,'loop','secondFrom013000')
    for name,offset in [('Quay wash',158467),('Vault draft',158001)]:
        w={int(x['secondFrom013000']):int(x['offsetFromStart']) for x in r if x['loop']==name}
        assert set(w)==set(range(0,36,2)) and w[12]==offset
        assert any(t<10 and abs(u-offset)<=2 for t,u in w.items())
        assert any(t>14 and abs(u-offset)<=2 for t,u in w.items())
    l=tab('LoftSpectrum');cover(l,'window','secondsFrom032000','source')
    assert len(l)==864 and len(distinct(l,'source'))==9
    for window in sorted(distinct(l,'window')):
        scores={name:statistics.median(float(v['meanPeakDb']) for v in l if v['window']==window and v['source']==name) for name in distinct(l,'source')}
        print('C03',window,'highest median',max(scores,key=scores.get),'High lip',round(scores['High lip'],2))
    lip=tab('LipCheck',False)
    assert len(lip)==10 and [v[2:7] for v in lip if v[0]=='High lip']==[['0.064','0.74916','2.25','28','0']]
    m=tab('LoftMix');cover(m,'ear')
    assert len(m)==6 and all(float(r['windAfterDb'])<=float(r['windBeforeDb']) for r in m)
    acts=tab('Performers',False)
    assert {x[0] for x in acts}=={'Evening lesson','At the hem','Fruit bells'}
    assert sum(int(x[9]) for x in acts)==20136 and all(x[9]==x[10] and x[6]=='0' for x in acts)
    print('C02–04: two identifiable loops, nine wind hypotheses, six estimated ear levels and 20,136 performer samples.')
def mechanics():
    dip=tab('Dive',False)
    assert dip[1]==['Gallery dry 6825 failed 0 wet 1842 failed 0']
    assert {v[0] for v in dip if v[0].startswith('Window ')}=={'Window -3600 1','Window 0 0.055'}
    r=tab('Rig',False)
    assert len(r)==5 and {w[1] for w in r if w[0]=='Quill'}=={'0','1','2'}
    for v in r:
        if v[0]=='Quill':assert v[2]=='2112' and float(v[4])<.000001 and float(v[5])<.002001 and v[-1]=='0'
        elif v[0]=='Catch':assert .932<float(v[5])<.934
        else:assert v[0]=='Shuttle' and v[1]==v[3] and float(v[5])<.00003 and v[-1]=='0'
    print('C05–08: gallery, three traces, shuttle and fish travel records present.')
def flight():
    for f in ('Gust','Wire'):
        data=tab('Flight/'+f)
        cover(data,'Stage','Tier','Sail')
        end=[v for v in data if v['Stage']=='InstalledBuild']
        assert {(v['Tier'],v['Sail']) for v in end}==set(itertools.product(('Long','District'),'12345'))
        if f=='Gust':
            assert all(v['Phases']=='48' and float(v['MaxDeltaFromMedium'])<.00002 for v in end)
        else:
            base=[v for v in data if v['Stage']=='OriginalBuild']
            assert len(base)==10 and total(base,'OverHalfMetre')>0
            assert all(v['Samples']=='101' and v['OverHalfMetre']=='0' and float(v['MaxEdgeDistance'])<.092 for v in end)
    assert len(tab('Flight/KiteCross/Flight',False))==32
    poses=tab('Reader',False)
    assert len(poses)==6 and {r[0] for r in poses}==set('012345')
    assert all(float(v[1])>0 and float(v[2])>0 for v in poses)
    print('C09–11: 5 kites x 2 profiles x 48 phases and 6 individual reader poses. Shared selection remains a client test.')
if __name__=='__main__':
    if not __debug__:raise RuntimeError('Assertions required')
    bells()
    sound()
    mechanics()
    flight()
