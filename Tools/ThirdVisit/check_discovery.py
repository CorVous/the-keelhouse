"""Recount D01–08. A geometry or reachability check never scores a visitor's reading."""
from check_views import tab,distinct,total,maxv,cover
from collections import Counter
def instruments():
    for family,n in [('Reeds',4),('Silk',3)]:
        r=tab(family+'/Check');cover(r,'id')
        assert len(r)==n and all(float(v['min_twice_area'])>0 and int(v['new_faces'])>0 for v in r)
        for field in ['self_pairs','other_pairs','bench_pairs']:assert maxv(r,field)==0
        dumps=tab(family+'/Compare',False)
        assert len(dumps)==2*n
        for i in range(n):
            pair=[v for v in dumps if v[0].endswith('Final%d.bin'%i)]
            assert len(pair)==2 and 'Trial' in pair[0][0] and 'Saved' in pair[1][0] and len(pair[0][1])==64 and pair[0][1]==pair[1][1]
    t=tab('Trade/Saved/Check')
    cover(t,'site')
    assert len(t)==7 and all(maxv(t,k)==0 for k in ('self','kept_faces','furniture','old_intersections'))
    print('D01–03: four organs and three racks with matching trial and saved records. Seven serving and bench checks.')
def fittings():
    v=tab('StayPins/Installed');cover(v,'mesh')
    assert len(v)==4 and maxv(v,'colorMismatches')==0 and maxv(v,'positionsMax')<.00025
    a=tab('StayPins/SeatReload/Clear',False)
    assert sum(int(x[2]) for x in a if x[0]=='route')==910
    assert all(x[3:]==['0','0'] for x in a if x[0]=='route')
    shafts=[float(x[4]) for x in a if x[0]=='shaft']
    assert len(shafts)==16 and min(shafts)>.87
    p=tab('StayPins/SeatReload/Pairs',False)
    assert len(p)==4 and all(float(v[3])>.99999 and float(v[4])<.00068 and v[-1]=='0' for v in p)
    portals=tab('Chord/Saved/Portals');cover(portals,'Profile')
    assert len(portals)==9 and all(int(v['TotalBefore'])-int(v['Removed'])==int(v['TotalAfter']) for v in portals)
    models=tab('Chord/Saved/Mesh',False)
    assert len(models)==len({v[0] for v in models})==25
    print('D04–05: four pin assemblies, 910 landing samples. 25 reef meshes and nine cuts.')
def routes():
    for label,n,drift,step in [('Chord/Saved',12,0,.007),('Inland/Final',156,.0095,.034),('Reach/ReachAfter',36,.0041,.021),('Weir/Saved',12,0,.041)]:
        r=tab(label+'/Walk',False)
        assert len(r)==n and len({tuple(v[:3]) for v in r})==n,label
        assert all(v[4]==v[5]=='0' and abs(float(v[6]))<=drift and abs(float(v[7]))<step for v in r)
        print(label,n,'moves',sum(int(x[3]) for x in r),'peak drift',max(abs(float(v[6])) for v in r))
    stops=tab('Inland/Stops')
    cover(stops,'Stop')
    assert len(stops)==11 and total(stops,'walks')==156
    assert max(stops,key=lambda x:float(x['max_drift_m']))['Stop']=='SoundLOCKWATER'
    traffic=tab('Weir/Saved/Traffic')
    cover(traffic,'lane')
    assert len(traffic)==4 and total(traffic,'steps')==649 and total(traffic,'blocked')==0
    eyes=tab('Weir/Saved/Sight')
    cover(eyes,'pose','eye')
    assert len(eyes)==30 and all(0<=int(v['visible samples'])<=int(v['count'])==72 for v in eyes)
    print('D06–07: 11 inner stops and 649 boat checks. No visible samples at',sum(v['visible samples']=='0' for v in eyes),'of 30 eyes.')
def collars():
    rings=tab('Coast/PlateCheck');cover(rings,'name')
    assert len(rings)==8 and Counter(v['key'] for v in rings)=={str(k):2 for k in range(1,5)}
    assert all(v['seats']==v['recesses'] and v['result']=='OK' and float(v['maxErrorM'])<.0001 for v in rings)
    print('D08: four paired survey plates. Worst measured socket error in mm',maxv(rings,'maxErrorM')*1000)
if __name__=='__main__':
    if not __debug__:raise RuntimeError('Assertions required')
    instruments()
    fittings()
    routes()
    collars()
