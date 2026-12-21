"""Recount and preserve shell and wash house LOD measurements and matched controls separately."""
from pathlib import Path
import csv,sys,shutil,collections
from interval_cost import audit
t=Path(__file__).resolve().parent
o=t/'Output'
d=t/'Evidence/Petal'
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
    src,dst=checked('Petal'+tag)
    data=read(src/'Views.tsv')
    model=read(src/'Models.tsv')
    ids={2733,778,2626,3101} if tag in ('Pilot','Check') else {777,778,779,2626,2732,2733,*range(3101,3110)}
    sides={'Pilot':[3,4,5],'Check':[3,4,5],'Reserve':[0,1,2],'Recheck':range(6),'Final':range(8)}[tag]
    shifts=['','D35','D80','D135','D210'] if tag=='Pilot' else ['']
    labels={f"S{m['index']}L{m['level']}V{s}{q}" for m in model if m['range']!='Infinity' for s in sides for q in shifts}
    labels.update(['WCloth71','WCloth48','WCloth66','WQuay55'])
    assert len(data)==len(labels) and {v['view'] for v in data}==labels
    assert all(float(v['repeat'])==0 and int(v['priorArea'])>=0 and int(v['priorArea'])-int(v['lost'])==int(v['nextArea'])-int(v['added']) for v in data)
    assert {int(v['index']) for v in model}==ids and all(v['batch']=='False' and (v['mirror']=='False' or v['level']=='2') for v in model)
    for file in ['Views.tsv','Models.tsv']+([] if tag in ('Pilot','Final') else ['Transitions.tsv']):keep(src,file,dst)
    if (dst/"Transitions.tsv").exists():
        for r in read(dst/"Transitions.tsv",False):assert int(r[4])==sum(m["index"]==r[0] and m["mirror"]=="True" for m in model)
    controls=[v for v in data if v['view'].startswith('W')]
    assert len(controls)==4 and all(int(v['rgb'])>120 for v in controls)
    data=[v for v in data if v['view'].startswith('S')]
    assert all(int(v['priorArea'])>0 for v in data)
    flags=[v for v in data if int(v['rgb'])>120]
    for v in data+controls:
        if (tag!='Pilot' and v in flags) or v['view'].startswith('W') and tag=='Pilot' or v['view'] in ['S2733L0V3','S2732L0V0','S3102L0V0','S778L0V3','S779L2V0'] and (src/(v['view']+'A.jpg')).exists():
            for suffix in ['A','B','MaskA','MaskB']:
                keep(src,v['view']+suffix+'.jpg',dst)
    if tag=='Final':
        reserve=read(d/'PetalReserve/Transitions.tsv',False)
        for r in reserve:
            ranges=[float(z) for z in r[3].split()]
            for v in model:
                if v['index']==r[0]:assert float(v['range'])==ranges[int(v['level'])] or abs(float(v['range'])-ranges[int(v['level'])])<.01
    print(tag,len(data),'flagged',len(flags),'peak',max(int(v['rgb']) for v in data),'not visible',sum(int(v['priorVisible'])+int(v['nextVisible'])==0 for v in data))
    if tag!='Pilot':
        for v in flags:print(v['view'],v['rgb'])
def cost(tag):
    src,dst=checked('PetalCost'+tag)
    audit(src)
    sites={'Pier','Bank'} if tag=='Pilot' else {'Arc','ReverseHomes','Orchard','Right'}
    for f in ['Grid.tsv','Probe.tsv','Frames.tsv','Costs.tsv']:keep(src,f,dst)
    costs=read(src/'Costs.tsv')
    assert len(costs)==len(sites)*5 and {v['site'] for v in costs}==sites
    for v in costs:
        if v['mode']=='All':print(v['site'],v['ms'],v['gain'],v['drift'])
def walk():
    src,dst=checked('PetalFinal')
    summary=[['profile','pose','before','after','beforeGroups','afterGroups']]
    for name,count in [('Saved',425),('Return',425),('High',850)]:
        base=t/'Evidence/Spans/CanalFinal'/name
        for f in ['Profile','Eyes','Cuts','Moves','Pool']:keep(src/name,f+'.tsv',dst/name)
        assert read(base/'Eyes.tsv',False)==read(src/name/'Eyes.tsv',False)
        m=read(base/'Pool.tsv',False)
        n=read(src/name/'Pool.tsv',False)
        assert len(m)==len(n) and all(x[:4]==y[:4] for x,y in zip(m,n))
        changed={int(y[0])for x,y in zip(m,n) if x[4]!=y[4]}
        assert changed=={777,778,779,2626,2732,2733,*range(3101,3110)},changed
        a=read(base/'Moves.tsv',False)
        b=read(src/name/'Moves.tsv',False)
        assert len(a)==len(b)==count and all(int(v[2])==0 for v in b)
        for f,g in zip(a,b):
            assert f[0]==g[0]
            if max(int(f[1]),int(g[1]))>120:
                summary.append([name,f[0],f[1],g[1],f[3],g[3]])
                if f[0] in ['WCloth71','RCloth46','WCloth48','WQuay56','WShore34','WShore27','WQuay12','RShore47','WQuay55','WCloth66','WQuay65','WCrane1'] or int(g[1])>120>=int(f[1]):
                    for side in ['Prior','Auto']:
                        p=src/name/(f[0]+side+'.jpg')
                        if p.exists():keep(src/name,p.name,dst/name)
                        if (o/'CanalFinal'/name/p.name).exists():keep(o/'CanalFinal'/name,p.name,d/'Old'/name)
        print(name,sum(int(v[1])>120 for v in a),sum(int(v[1])>120 for v in b),max(int(v[1]) for v in b))
    with (d/'Walk.tsv').open('w',newline='',encoding='utf8') as f:
        csv.writer(f,delimiter='\t',lineterminator='\n').writerows(summary)
def clearance():
    import math
    d0=d/'PetalFinal'
    installed=read(d0/'Models.tsv')
    plans=read(d/'PetalReserve/Transitions.tsv',False)
    def xyz(s):
        return [float(c) for c in s.strip('()').split(',')]
    rows=[['group','renderers','parts','critical','reach_m','original_gap_m','saved_gap_m','distance_m','second_gap_m','last_gap_m']]
    for trial in plans:
        g=trial[0]
        models=[m for m in installed if m['index']==g]
        p=[m for m in models if m['level']=='0']
        def radius(m):
            # Centres and spans were exported at 1 cm. Allow 2 cm per axis for rounding.
            return math.sqrt(sum((abs(x-y)+z*.5+.02)**2 for x,y,z in zip(xyz(m['bounds']),xyz(m['center']),xyz(m['span']))))
        worst=max(p,key=radius)
        reach=radius(worst)
        factor=1/(2*math.tan(math.radians(57.5)))
        old=float(trial[2].split()[0])*factor
        close,medium,end=([float(a)*factor for a in trial[3].split()]+[math.inf])[:3]
        assert end>=medium>close>reach+30
        rows.append([g,len(models),len(p),worst['part'],*[round(x,3) for x in (reach,old-reach,close-reach,close,medium-reach,end-reach)]])
    with (d/'Clearance.tsv').open('w',newline='',encoding='utf8') as f:
        csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
    print('Renderers',sum(x[1] for x in rows[1:]),'near pieces',sum(x[2] for x in rows[1:]),'min clearance',min(x[6] for x in rows[1:]))
if __name__=='__main__':
    for tag in ['Pilot','Check','Reserve']:mask(tag)
    cost('Pilot')
    if 'cost' in sys.argv:cost('Reserve')
    if 'final' in sys.argv:mask('Final');walk();clearance()
