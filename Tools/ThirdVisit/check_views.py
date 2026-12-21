"""Recount B01–04 from saved records. A record is evidence of the named pass, not a live client result."""
from pathlib import Path
from itertools import product
import csv,collections,re
T=Path(__file__).resolve().parent
E=T/'Evidence'
def tab(f,h=True):
    return list((csv.DictReader if h else csv.reader)((E/(f+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def distinct(rows,col):return set(r[col] for r in rows)
def total(rows,col):return sum(float(r[col]) for r in rows)
def maxv(rows,col):return max(float(r[col]) for r in rows)
def cover(rows,*cols):
    assert len({tuple(r[i] for i in cols) for r in rows})==len(rows)
def check_sky():
    s=(E/'Sky.txt').read_text()
    residuals={(body,pose):int(v) for body,pose,v in re.findall(r'(\w+) (near|centre|cape) max (\d+)',s)}
    assert set(residuals)==set(product(['Chalk','Rust','Ice'],['near','centre','cape']))
    assert max(residuals.values())==6 and max(v for (k,p),v in residuals.items() if p=='cape')==1
    for name in ('SavedAll','SavedEdgeAll'):
        data=tab('TransitSky/'+name)
        cover(data,'Moon','Fov','Roll','Offset')
        assert len(data)==48 and distinct(data,'Moon')=={'Rust','Ice'}
        assert all(int(v['Positive'])>0 and int(v['ControlPeak'])>0 for v in data)
        assert all(maxv(data,k)==0 for k in ['PixelsChanged','Peak','Repeat'])
    print('B01: 9 body/view comparisons and 96 companion checks. Inspect stereo at the terminator.')
def check_surfaces():
    pairs=tab('DepthStudy/Pairs')
    cover(pairs,'dataset','view')
    for name,n,before,after in [('Pilot',4,1907,8),('Reserved',62,2052,33),('Saved',36,324464,4268),('SavedExtra',36,519921,519946)]:
        r=[v for v in pairs if v['dataset']==name]
        assert (len(r),total(r,'before'),total(r,'after'))==(n,before,after)
    a=tab('PlankSides/RangeRecheck/Sides')
    cover(a,'Triangle','Side')
    assert len(a)==44 and len(distinct(a,'Triangle'))==22
    assert all(maxv(a,k)==0 for k in ['Repeat','Delta047','Delta083'])
    a=tab('TideMarks/Finish/Angles')
    cover(a,'Mesh','Tri','Side','Azimuth')
    assert len(a)==84 and distinct(a,'Mesh')=={'Quarter 314','Quarter 295','Range 08'}
    assert maxv(a,'Repeat')==0
    print('B02: table, grain challenges, 22 panels both sides and 84 grazing views. Alternate-view sum increased by 25.')
def check_silhouettes():
    roots=tab('Grove/Roots')
    assert len(roots)==10 and total(roots[:-1],'trunks')==84 and roots[-1]['id']=='D236'
    assert float(roots[-1]['worst_root_m'])<.482
    contact=tab('Reef/Contacts')
    assert len(distinct(contact,'tree'))==605 and total(contact,'pieces')==15476 and total(contact,'miss')==0
    reef=tab('Reef/Summary')
    assert total(reef,'views')==5346 and maxv(reef,'worse_views')==0
    name='BranchEnds/FootSaved/'
    rims=tab(name+'Rims')
    assert len(rims)==948 and min(float(r['after']) for r in rims)>.126
    arches=tab(name+'ArchesFull',False)
    assert len(arches)==79 and all(r[-1]=='1'*12 for r in arches)
    openings=tab(name+'Openings')
    cover(openings,'group','index','level','height')
    assert len(openings)==1106 and min(float(r['after']) for r in openings)>5.013
    assert min(float(r['delta']) for r in openings)>=-1e-5
    print('B03: 84 roots, 605 trees, 79 arches, 1106 opening sections. Run check_widen.py and lace_audit.py for camera checks.')
def check_travel():
    bind=tab('Pinion/Bind',False)
    cover(bind,0,1)
    assert len(bind)==356 and len(distinct(bind,0))==89 and len(distinct(bind,1))==4 and maxv(bind,3)<.000138
    turns=tab('Pinion/Crossings',False)
    cover(turns,0,1)
    assert len(turns)==1212 and len(distinct(turns,1))==3 and len(distinct(turns,0))==404
    crown=tab('Crown/Summary')
    assert distinct(crown,'pass')=={'Before','After','Final','Reserve','Last'}
    p='Passages/EndsAfter/'
    ends=tab(p+'Ends',False)
    cover(ends,0)
    assert len(ends)==112 and all(r[2]==r[3]==r[5]=='0' and r[7:9]==['True','False'] for r in ends)
    clearance=tab(p+'Clearance',False)
    assert len(clearance)==56 and min(float(r[4]) for r in clearance)>24.56
    coverage=[r for r in tab('Mantle/Coverage') if 'Saved' in r['test']]
    assert coverage and total(coverage,'disabled')==total(coverage,'wrong tier')==0
    comparison=tab('Mantle/Comparison')
    peak=max(comparison,key=lambda r:int(r['after peak']))
    assert peak['group']=='Slings Mending shell' and int(peak['after peak'])==3986
    drain=tab('WallDrains/RivetAudit/Metrics',False)
    assert len(drain)==59 and maxv(drain,-1)==0
    print('B04: 89 gear poses, 404 approaches at 3 angles, 56 passages,',len(coverage),'tier records, 59 wall views. Earlier unguarded Mending switch flagged.')
def check_mending():
    poses=tab('Operculum/Installed/Appearance')
    assert len(poses)==len(distinct(poses,'pose'))==151
    approaches,orbit=poses[:55],poses[55:]
    assert all(q['guard']=='True' and int(q['fullVisible'])>120 for q in approaches)
    assert {q['pose'] for q in orbit}=={f'B{b}H{h}{way}{side}' for b,h,way,side in product((1,2),range(12),'AM',('In','Out'))}
    assert all((q['guard']=='True')==q['pose'].endswith('In') for q in orbit)
    assert all(int(q['autoFull' if q['guard']=='True' else 'autoFar'])==0 and int(q['control'])==0 for q in poses)
    assert sum(int(q['fullVisible'])>120 for q in orbit)==28
    assert max(int(q['fullFar']) for q in orbit)==58
    assert int(approaches[0]['fullFar'])==3919
    pack=tab('Bundlefef7dfc0/Candidate/Serialized')
    assert len(pack)==35 and pack[:-1]==tab('Bundlefef7dfc0/Control/Serialized')
    r=pack[-1]
    assert [r[k] for k in ('district','near','far','initial','detailName','reducedName')]==['1','1300','1324','reduced','Slings Mending shell','Reachline 3537']
    visits=tab('Bundlefef7dfc0/Candidate/Route')
    assert len(visits)==362 and not any(int(q['changedMask']) for q in visits)
    print('B04: installed Mending guard matched full detail in 55 approaches. 28 of 96 reserved views had strong signal. Windows slot and ranges verified.')
if __name__=='__main__':
    check_sky()
    check_surfaces()
    check_silhouettes()
    check_travel()
    check_mending()
