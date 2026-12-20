"""Check saved Ropewalk surfaces, independent transfer, doors and rack LODs."""
from pathlib import Path
import csv,shutil
T=Path(__file__).resolve().parent
O=T/"Output"
E=T/"Evidence"/"Selvedge"
def read(tag,table):
    p=O/('Selvedge'+tag)/(table+'.tsv')
    return list(csv.reader(p.open(encoding='utf-8'),delimiter='\t'))
for table in ['Shots','Swaps','Items','Geometry','Drive','Views']:
    assert read('All',table)==read('Check',table),table
for table in ['Shape','Items','Geometry','Drive','Views','Census']:
    assert read('Set',table)==read('All',table),table
saved=read('Check','Shape')
assert len(saved)==53 and len(set(r[0] for r in saved))==16
assert [r[:4] for r in saved]==[r[:4] for r in read('All','Shape')]
assert all(r[2]==r[4] for r in saved)
sizes={r[0]:r for r in read('Both','Census')}
assert len(sizes)==len(read('Both','Census'))
assert all(sizes[r[1]][13]=='0' and sizes[r[1]][12]=='1' and sizes[r[1]][3]=='Nightjar/Ropewalk' and int(sizes[r[1]][4])<=3 for r in saved)
removed=sum(int(sizes[r[1]][5])-int(r[3]) for r in saved)
print('Surveyed, changed, net triangles removed',len(sizes),len(saved),removed)
assert removed==7667
for tag in ['Both','Check','Ride']:
    rows=read(tag,'Shots')
    assert len(rows)==(360 if tag=='Ride' else 156)
    assert all(int(r[6])>0 and int(r[8])==0 for r in rows)
    for side in ['East','West']:
        values=[int(r[7]) for r in rows if r[0].startswith(side)]
        print(tag,side,len(values),sum(values),max(values))
        if tag=='Ride':assert max(values)<=2
        if tag=='Check':assert max(values)<=60
assert len(read('Ride','Views'))==32 and len(read('Ride','Drive'))==26
gear=read("All","Tools")
assert len(gear)==60
assert all(int(r[4])>int(r[5]) for r in gear)
assert [r[:4]+r[5:6] for r in gear]==[r[:4]+r[5:6] for r in read('Check','Tools')]
for radius in ('5','41','155'):
    print('Radius',radius,*(sum(int(r[i]) for r in gear if r[2]==radius) for i in (4,5,6,7)))
gearNames={r[0] for r in gear}
for tag in ['All','Check']:
    other=[r for r in read(tag,'Paint') if r[0] not in gearNames]
    assert len(other)==261 and all(int(r[3])==0 for r in other)
    assert {r[1] for r in saved}=={r[0] for r in other if int(r[2])>0}|gearNames
    print(tag,'sampled, occupied, mask, before order, after order',len(other),*(sum(int(r[i]) for r in other) for i in (2,3,4,5)))
for tag in ('East','Both','All','Check','Ride'):
    target=E/tag
    target.mkdir(parents=True,exist_ok=True)
    for p in (O/('Selvedge'+tag)).iterdir():
        if p.suffix=='.tsv' and (p.name!='Geometry.tsv' or tag in ('Both','Check')) or p.suffix=='.jpg' and tag in ('Ride','Check','Both','All'):
            shutil.copyfile(p,target/p.name)
shutil.copyfile(O/'SelvedgeGear.tsv',E/'Gear.tsv')

