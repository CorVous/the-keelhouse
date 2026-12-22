"""Recount and preserve canal LOD measurements and matched controls separately."""
from pathlib import Path
import csv,sys,shutil,collections
from interval_cost import audit
t=Path(__file__).resolve().parent
o=t/'Output'
d=t/'Evidence/Spans'
def read(p,head=True):
    with p.open(encoding='utf-8-sig') as f:
        return list((csv.DictReader if head else csv.reader)(f,delimiter='\t'))
def keep(folder,name,dest):
    dest.mkdir(exist_ok=True,parents=True)
    shutil.copyfile(folder/name,dest/name)
def checked(tag):
    src=o/tag
    dst=d/tag
    dst.mkdir(exist_ok=True,parents=True)
    message=src.with_suffix('.txt')
    s=message.read_text(encoding='utf-8-sig')
    assert all(f in s for f in ('same = True','isDirty = False','restored = True','Count = 1370','reverted = 0')),s
    assert s.split('activeUndo = ')[1].split(',')[0]==s.split('afterUndo = ')[1].split(',')[0]
    shutil.copyfile(message,dst/'Result.txt')
    return src,dst
def mask(tag):
    src,dst=checked('Canal'+tag)
    data=read(src/'Views.tsv')
    model=read(src/'Models.tsv')
    ids={2921} if tag in ('Pilot','Check') else set(range(2918,2923))
    sides={'Pilot':[3,4,5],'Check':[3,4,5],'Reserve':[0,1,2],'Final':range(8)}[tag]
    labels={f'S{i}L{k}V{s}' for i in ids for k in range(3) for s in sides}
    assert len(data)==len(labels) and {v['view'] for v in data}==labels
    assert all(float(v['repeat'])==0 and int(v['priorArea'])>0 and int(v['priorArea'])-int(v['lost'])==int(v['nextArea'])-int(v['added']) for v in data)
    assert {int(v['index']) for v in model}==ids and all(v['mirror']==v['batch']=='False' for v in model)
    for file in ['Views.tsv','Models.tsv']+([] if tag=='Final' else ['Transitions.tsv']):keep(src,file,dst)
    flags=[v for v in data if int(v['rgb'])>120]
    for v in data:
        if v in flags or v['view'] in ['S2921L0V3','S2921L0V0','S2922L0V0','S2920L1V0','S2918L0V0','S2919L0V0']:
            for suffix in ['A','B','MaskA','MaskB']:
                keep(src,v['view']+suffix+'.jpg',dst)
    if tag=='Final':
        reserve=read(d/'CanalReserve/Transitions.tsv')
        for r in reserve:
            ranges=[float(z) for z in r['revised'].split()]
            for v in model:
                if v['index']==r['group']:assert abs(float(v['range'])-ranges[int(v['level'])])<.01
    print(tag,len(data),'flagged',len(flags),'peak',max(int(v['rgb']) for v in data),'not visible',sum(int(v['priorVisible'])+int(v['nextVisible'])==0 for v in data))
    for v in flags:print(v['view'],v['rgb'])
def cost(tag):
    src,dst=checked('CanalCost'+tag)
    audit(src)
    sites={'Pier','Right'} if tag=='Pilot' else {'Arc','ReverseHomes','Orchard','Bank'}
    for f in ['Grid.tsv','Probe.tsv','Frames.tsv','Costs.tsv']:keep(src,f,dst)
    costs=read(src/'Costs.tsv')
    assert len(costs)==len(sites)*4 and {v['site'] for v in costs}==sites
    for v in costs:
        if v['mode']=='All':print(v['site'],v['ms'],v['gain'],v['drift'])
def walk():
    src,dst=checked('CanalFinal')
    summary=[['profile','pose','before','after','beforeGroups','afterGroups']]
    for name,count in [('Saved',425),('Return',425),('High',850)]:
        base=t/'Evidence/Lace/Final'/name
        for f in ['Profile','Eyes','Cuts','Moves','Pool']:keep(src/name,f+'.tsv',dst/name)
        assert read(base/'Eyes.tsv',False)==read(src/name/'Eyes.tsv',False)
        a=read(base/'Moves.tsv',False)
        b=read(src/name/'Moves.tsv',False)
        assert len(a)==len(b)==count and all(int(v[2])==0 for v in b)
        for f,g in zip(a,b):
            assert f[0]==g[0]
            if max(int(f[1]),int(g[1]))>120:
                summary.append([name,f[0],f[1],g[1],f[3],g[3]])
                if f[0] in ['WShore39','RCloth15','RShore76','WCloth32','WCrane20','WRoad16','RQuay13'] or int(g[1])>120>=int(f[1]):
                    for side in ['Prior','Auto']:
                        p=src/name/(f[0]+side+'.jpg')
                        if p.exists():keep(src/name,p.name,dst/name)
                        if (o/'LaceFinal'/name/p.name).exists():keep(o/'LaceFinal'/name,p.name,d/'Old'/name)
        print(name,sum(int(v[1])>120 for v in a),sum(int(v[1])>120 for v in b),max(int(v[1]) for v in b))
    with (d/'Walk.tsv').open('w',newline='',encoding='utf8') as f:
        csv.writer(f,delimiter='\t',lineterminator='\n').writerows(summary)
def clearance():
    import math
    d0=d/'CanalFinal'
    installed=read(d0/'Models.tsv')
    plans=read(d/'CanalReserve/Transitions.tsv')
    def xyz(s):
        return [float(c) for c in s.strip('()').split(',')]
    rows=[['group','renderers','parts','critical','reach_m','original_gap_m','saved_gap_m','distance_m','second_gap_m','last_gap_m']]
    for trial in plans:
        g=trial['group']
        models=[m for m in installed if m['index']==g]
        p=[m for m in models if m['level']=='0']
        def radius(m):
            # Centres and spans were exported at 1 cm. Allow 2 cm per axis for rounding.
            return math.sqrt(sum((abs(x-y)+z*.5+.02)**2 for x,y,z in zip(xyz(m['bounds']),xyz(m['center']),xyz(m['span']))))
        worst=max(p,key=radius)
        reach=radius(worst)
        factor=1/(2*math.tan(math.radians(57.5)))
        old=float(trial['old'].split()[0])*factor
        close,medium,end=[float(a)*factor for a in trial['revised'].split()]
        assert end>medium>close>reach+99
        rows.append([g,len(models),len(p),worst['part'],*[round(x,3) for x in (reach,old-reach,close-reach,close,medium-reach,end-reach)]])
    with (d/'Clearance.tsv').open('w',newline='',encoding='utf8') as f:
        csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
    print('Renderers',sum(x[1] for x in rows[1:]),'near pieces',sum(x[2] for x in rows[1:]),'min clearance',min(x[6] for x in rows[1:]))
if __name__=='__main__':
    src,dst=checked('Spans')
    for name in ['Views.tsv','Members.tsv','Cut0.jpg','Cut1.jpg','View0.jpg','View1.jpg','View2.jpg']:keep(src,name,dst)
    for tag in ['Pilot','Check','Reserve']:mask(tag)
    cost('Pilot')
    if 'cost' in sys.argv:cost('Reserve')
    if 'final' in sys.argv:mask('Final');walk();clearance()
