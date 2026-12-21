"""Check presence, distinct cases and outcomes in the route evidence, independent of board text.
Run with python -B Tools/ThirdVisit/check_routes.py. Records are snapshots from their named passes.
"""
from pathlib import Path
from itertools import product
import csv,re
T=Path(__file__).resolve().parent
E=T/'Evidence'
def read(path):
    return (E/path).read_text(encoding='utf-8-sig')
def table(path,count,header=True):
    lines=read(path+'.tsv').splitlines()
    rows=list((csv.DictReader if header else csv.reader)(lines,delimiter='\t'))
    assert len(rows)==count,(path,count,len(rows))
    return rows
def covers(rows,cols,expected):
    real=[tuple(r[k] for k in cols.split()) for r in rows]
    assert len(set(real))==len(rows) and set(real)==set(expected),cols
def zero(rows,*cols):
    assert all(float(row[k])==0 for row in rows for k in cols),cols
def total(rows,key):
    return sum(int(x[key]) for x in rows)
def cases(a):
    return {(x['Tower'],x['Car']) for x in a}
def verify():
    roster=table('../Cases',1015)
    for family,n,w in [('field',989,197),('moon',18,1),('landing',8,1)]:
        a=[x for x in roster if x['family']==family]
        assert len({x['key'] for x in a})==n
        assert sum(x['role']=='work' for x in a)==w and sum(x['role']=='reserved' for x in a)==n-w
    zero(table('Spat',264,False),4)
    first=table('LeeWalk',480,False)
    second=table('Recover',480,False)
    other=table('Shoulder',320,False)
    assert sum(x[-1].startswith('check') for x in first)==27
    assert {tuple(x[:4]) for x in first}=={tuple(x[:4]) for x in second}
    assert len({tuple(x[:4]) for x in second+other})==800
    assert set(x[0] for x in other)==set(x[0] for x in second)=={f'Return {i:02}' for i in range(1,21)}
    assert all(x[-1]=='ok' for x in second+other)
    print('A01 20 exits, 27 initial flags, 480 matched and 320 additional walks')
    for path,n in [('Terrace',26),('TerraceInside',13)]:
        p=table(path,48,False)
        assert len(set(x[0] for x in p))==4 and sum(x[-1].startswith('check') for x in p)==n
    p=table('Escape',6,False)
    assert total(p,4)==108 and len(set(x[0] for x in p))==2
    zero(p,5)
    print('A02 39 straight-line contacts or deviations, 108 reversible entries')
    sides=table('Cage/CageSaved/Sides',2080)
    zero(sides,'OffDeck')
    trips=table('Cage/LiftRide/Trips',156)
    zero(trips,'Fail','Miss','HorizontalWrite','MaxYaw','MidJoinError')
    allcars=cases(trips)
    assert len(allcars)==26 and cases(sides)==allcars
    for name,n in [('CageSaved',936),('CageLateSaved',29016)]:
        rows=table('Cage/'+name+'/Entries',n)
        assert cases(rows)==allcars and all(x['Pass']=='1' for x in rows)
    pilot=table('Uneven/Pilot',3)
    reserve=table('Uneven/Reserve',621)
    assert all((x['Tower'],x['Car'],x['Leg'],x['Rate'])==('Lift 06','0','0','37') for x in pilot)
    allruns=pilot+reserve
    covers(allruns,'Tower Car Leg Rate Hitch',((*pair,leg,hz,h) for pair,leg,hz,h in product(allcars,'0123',['37','81'],'012')))
    zero(allruns,'Miss','WrongGate','HorizontalWrite','MaxYaw','JoinSnap','Fail')
    assert all(float(x['LongestClear'])>=10 and float(x['HeightError'])<.003 and float(x['BoundExcess'])<.003 for x in allruns)
    print('A03 riders',total(allruns,'Frames'),'frames. Door disagreements',sum(int(x['PeerShutDiff'])>0 for x in allruns),'shortest shared exit',min(float(x['LongestClear']) for x in allruns),'peak vertical step',max(float(x['PeakStep']) for x in allruns))
    horns=table('Horns',3,False)
    assert total(horns,2)==9338 and total(horns,4)==10824
    for name,counts in [('BeforeSides',(11,139,90)),('Sides',(80,195,90))]:
        results=re.findall(r'^(.+?) (-?1) guard (\d+) of 80, capsules (\d+) of 195, lane (\d+) of 90',read(name+'.txt'),re.M)
        assert {(x[0],x[1]) for x in results}==set(product([x[0] for x in horns],['1','-1']))
        assert all(tuple(map(int,x[2:]))==counts for x in results)
    print('A04 3 horns, 6 edges, 1170 barrier and 540 lane tests')
    table('Shells',0)
    assert read('Shells.tsv').startswith('route\tlane\tpart')
    first=table('Footfall/Pilot',36)+table('Footfall/Other',162)
    paths='Lower Upper Tow Flying Seed Orchard HighRoad Loom EastBed WestBed NorthTurn'.split()
    poses=(['0','-0.72','0.72'],['1','-1'],['1.12','1.83','2.21'])
    covers(first,'Path Lane Direction Top',product(paths,*poses))
    assert total(first,'Samples')==152802 and total([x for x in first if x['Path'] in paths[:8] and x['Direction']=='1' and x['Top']=='1.83'],'Samples')==23628
    zero(first,'Miss')
    flagged=[x for x in first if x['First']]
    assert len(flagged)==6 and all(x['Path']=='Orchard' and x['Lane']=='-0.72' and x['Step']=='2' and x['Side']=='10' for x in flagged)
    geom=table('Footfall/BridgeGeom',1)+table('Footfall/RestGeom',4)
    assert total(geom,'Stations')==486 and float(geom[0]['MaxAxisDrift'])>1.39 and max(float(x['MaxAxisDrift']) for x in geom[1:])<.001
    zero(geom,'Unmatched')
    actual=table('Footfall/Bridge',18)+table('Footfall/Rest',72)
    covers(actual,'Path Lane Direction Top',product(paths[2:7],*poses))
    zero(actual,'Miss','Step','Side')
    assert total(actual,'Samples')==105840
    print('A05 6 rail contacts on obsolete left track, 972 matching edge points, 105840 clear production samples')
    runs=table('Cadence',24)
    assert total(runs,'n')==151064 and total(runs,'above_mm')==1
    zero(runs,'air','side')
    print('A06 24 runs, max grade residual',max(float(r['peak']) for r in runs))
    rows=table('Perches/Walk',540,False)
    assert total(rows,5)==59994 and len(set(x[0] for x in rows))==9
    zero(rows,6,8)
    assert total(table('Perches/Checks',9,False),1)==29534
    table('Perches/WashController',40,False)
    print('A07 9 bays, 540 crossings and 40 through routes')
    for label,n,moves in [('Family',112,347426),('Gap',160,496292),('Weave',630,145386)]:
        rows=table('Elbow/Elbow'+label+'/Mesh',n,False)
        assert total(rows,3)==moves
        zero(rows,4)
        assert sum(float(x[5])!=0 for x in rows)==(14 if label=='Weave' else 0)
    print('A08 no side hits on 272 fixed walks, 14 contacts on 630 weaving walks')
    r=table('RailJumps/Family',480)
    zero(r,'Fail','Dropped','YawWrite','RegroupError')
    assert len({(x['Line'],x['Car']) for x in r})==32
    legs={(x['Line'],x['Car'],x['Leg']) for x in r}
    assert len(legs)==40
    covers(r,'Line Car Leg Rate VR Stall',((*p,h,v,s) for p,h,v,s in product(legs,['30','72','90'],['True','False'],['True','False'])))
    assert total(r,'Frames')==1751040
    print('A09 32 cars, 40 legs x 12 combinations, 1751040 frames')
if __name__=='__main__':
    verify()
