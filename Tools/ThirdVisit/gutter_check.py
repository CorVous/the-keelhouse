"""Audit the saved Gale crossings against the frozen trial and archive compact evidence."""
import csv, shutil
from pathlib import Path
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence'/'Gutter'
def read(tag,name):
    return list(csv.reader((O/('Gutter'+tag)/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
sites=[row[0] for row in csv.reader((T/'GutterCases.tsv').read_text().splitlines(),delimiter='\t')][1:]
assert len(set(sites))==9
for name in ['Basis','Edges','Views']:
    assert read('Check',name)==read('All',name),name
assert len(read('Check','Basis'))==18
assert len(read('Check','Details'))==17
assert len(read('Check','Views'))==36
assert len(read('Check','Edges'))==27
assert all(max(abs(float(x)) for x in r[3:])==0 for r in read('Check','Edges'))
assert all(r[4:6]==['8','8'] and float(r[8])<.00027 for r in read('Check','Details'))
assert len(read('Check','Walk'))==90
for tag in ['All','Check']:
    assert not read(tag,'Snags') and not read(tag,'Joints')
    assert all(r[3:6]==['156','0','0'] and max(map(float,r[6:8]))<.0001 for r in read(tag,'Walk'))
    assert all(r[2:4]==['1391','0'] and float(r[6])<.0001 for r in read(tag,'Rays'))

def orders(tag,key):
    rows=[r for r in read(tag,'Orders') if r[0]==key]
    assert len(rows)==21 and min(min(int(r[5]),int(r[6])) for r in rows)>2000
    return sum(int(r[7]) for r in rows),max(int(r[7]) for r in rows)
sums=[0,0,0]
for s in sites:
    group=[orders('All',s+'Old'),orders('All',s),orders('Check',s)]
    assert group[2][1]<=1 and group[2][0]<=group[0][0]
    print(s,*group)
    sums=[v+a[0] for v,a in zip(sums,group)]
print('Old, trial, saved',*sums)
for tag in ('Full','All','Check','Mid','Set'):
    d=E/tag
    d.mkdir(exist_ok=True,parents=True)
    for f in (O/('Gutter'+tag)).iterdir():
        if f.suffix=='.tsv' or (tag in ('Full','Check') and f.suffix=='.jpg'):
            shutil.copyfile(f,d/f.name)
print('Saved checks include 90 walks, 12519 rays, 3537 edge samples and 189 paired views.')

