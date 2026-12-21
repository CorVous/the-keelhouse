"""Recount and preserve platform, trolley and shoreline LOD measurements and matched controls separately."""
from pathlib import Path
import csv,sys,shutil,collections
from interval_cost import audit
t=Path(__file__).resolve().parent
o=t/'Output'
d=t/'Evidence/Platform'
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
pilots={244,719,3559,222,2509,2651,0,3774,2417,2897,2760}
all_ids={*pilots,*range(241,253),*range(298,306),*range(363,375),*range(718,728),*range(2516,2524),*range(3543,3563),*range(218,227),*range(283,289),*range(335,344),2508,*range(0,5),*range(3769,3791),2415,2416,2898,2899}
def mask(tag):
    src,dst=checked('Platform'+tag)
    data=read(src/'Views.tsv')
    model=read(src/'Models.tsv')
    ids=pilots if tag in ('Pilot','Check') else all_ids
    sides={'Pilot':[3,4],'Check':[3,4],'Reserve':[0,1],'Recheck':[0,1,6,7],'Final':range(6)}[tag]
    shifts=['','D25','D60','D110','D175'] if tag=='Pilot' else ['']
    bents={*range(218,227),*range(283,289),*range(335,344)}
    labels={f"S{m['index']}L{m['level']}V{s}{q}" for m in model if m['range']!='Infinity' and (tag!='Recheck' or int(m['index']) in bents) for s in sides for q in shifts}
    labels.update(['WStair24','WStair26','WUpper3','WRoad65','WYera13','WCrane14','WUpper18','WQuay36'])
    assert len(data)==len(labels) and {v['view'] for v in data}==labels
    assert all(float(v['repeat'])==0 and int(v['priorArea'])>=0 and int(v['priorArea'])-int(v['lost'])==int(v['nextArea'])-int(v['added']) for v in data)
    assert {int(v['index']) for v in model}==ids and all(v['batch']=='False' and (v['mirror']=='False' or v['level'] in ('1','2')) for v in model)
    for file in ['Views.tsv','Models.tsv']+([] if tag in ('Pilot','Final') else ['Transitions.tsv']):keep(src,file,dst)
    if (dst/"Transitions.tsv").exists():
        for r in read(dst/"Transitions.tsv",False):assert int(r[4])==sum(m["index"]==r[0] and m["mirror"]=="True" for m in model)
    controls=[v for v in data if v['view'].startswith('W')]
    assert len(controls)==8 and all(int(v['rgb'])>120 for v in controls if v['view']!='WCrane14')
    data=[v for v in data if v['view'].startswith('S')]
    print('Empty masks',sum(int(v['priorArea'])==0 for v in data))
    flags=[v for v in data if int(v['rgb'])>120]
    for v in data+controls:
        if (tag!='Pilot' and v in flags) or v['view'].startswith('W') and tag=='Pilot' or v['view'] in ['S2417L0V3D60','S2897L1V3D60','S244L0V3','S719L0V3','S2416L0V0','S3774L0V0','S2417L0V3','S2760L0V3'] and (src/(v['view']+'A.jpg')).exists():
            for suffix in ['A','B','MaskA','MaskB']:
                keep(src,v['view']+suffix+'.jpg',dst)
    if tag=='Final':
        reserve=read(d/'PlatformRecheck/Transitions.tsv',False)
        assert {int(row[0]) for row in reserve}==all_ids and len(reserve)==len(all_ids)
        for r in reserve:
            ranges=[float(z) for z in r[3].split()]
            for v in model:
                if v['index']==r[0]:assert float(v['range'])==ranges[int(v['level'])] or abs(float(v['range'])-ranges[int(v['level'])])<.01
    print(tag,len(data),'flagged',len(flags),'peak',max(int(v['rgb']) for v in data),'not visible',sum(int(v['priorVisible'])+int(v['nextVisible'])==0 for v in data))
    if tag!='Pilot':
        for v in flags:print(v['view'],v['rgb'])
def cost(tag):
    src,dst=checked('PlatformCost'+tag)
    audit(src)
    sites={'Pier','Bank','Sound'} if tag=='Pilot' else {'Arc','ReverseHomes','Orchard','Right','ReverseNursery'}
    for f in ['Grid.tsv','Probe.tsv','Frames.tsv','Costs.tsv','Changes.tsv']:keep(src,f,dst)
    assert {int(r[0])for r in read(src/'Changes.tsv',False)}==all_ids
    costs=read(src/'Costs.tsv')
    assert len(costs)==len(sites)*5 and {v['site'] for v in costs}==sites
    for v in costs:
        if v['mode']=='All':print(v['site'],v['ms'],v['gain'],v['drift'])
def walk():
    src,dst=checked('PlatformFinal')
    summary=[['profile','pose','before','after','beforeGroups','afterGroups']]
    for name,count in [('Saved',425),('Return',425),('High',850)]:
        base=t/'Evidence/Petal/PetalFinal'/name
        for f in ['Profile','Eyes','Cuts','Moves','Pool']:keep(src/name,f+'.tsv',dst/name)
        assert read(base/'Eyes.tsv',False)==read(src/name/'Eyes.tsv',False)
        for key in ('Eyes','Moves','Cuts'):
            assert (base/(key+'.tsv')).read_bytes()==(o/'PetalFinal'/name/(key+'.tsv')).read_bytes()
        m=read(base/'Pool.tsv',False)
        n=read(src/name/'Pool.tsv',False)
        assert len(m)==len(n) and all(x[:4]==y[:4] for x,y in zip(m,n))
        changed={int(y[0])for x,y in zip(m,n) if x[4]!=y[4]}
        assert changed==all_ids,changed
        a=read(base/'Moves.tsv',False)
        b=read(src/name/'Moves.tsv',False)
        assert len(a)==len(b)==count and all(int(v[2])==0 for v in b)
        for f,g in zip(a,b):
            assert f[0]==g[0]
            if max(int(f[1]),int(g[1]))>120:
                summary.append([name,f[0],f[1],g[1],f[3],g[3]])
                if f[0] in ['WStair24','WStair26','WUpper3','WRoad65','WYera13','WCrane14','WUpper18','WQuay36','RCloth18','RShore45','RShore63','WRoad16','WCloth10'] or int(g[1])>120>=int(f[1]):
                    for side in ['Prior','Auto']:
                        p=src/name/(f[0]+side+'.jpg')
                        if p.exists():keep(src/name,p.name,dst/name)
                        if (o/'PetalFinal'/name/p.name).exists():keep(o/'PetalFinal'/name,p.name,d/'Old'/name)
        print(name,sum(int(v[1])>120 for v in a),sum(int(v[1])>120 for v in b),max(int(v[1]) for v in b))
    old=d/'Old'
    for p in old.rglob('*.jpg'):
        assert p.read_bytes()==(o/'PetalFinal'/p.relative_to(old)).read_bytes()
    with (d/'Walk.tsv').open('w',newline='',encoding='utf8') as f:
        csv.writer(f,delimiter='\t',lineterminator='\n').writerows(summary)
def clearance():
    import math
    d0=d/'PlatformFinal'
    installed=read(d0/'Models.tsv')
    plans=read(d/'PlatformRecheck/Transitions.tsv',False)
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
        close,medium,end=([float(a)*factor for a in trial[3].split()]+[math.inf,math.inf])[:3]
        assert end>=medium>close>reach+40
        rows.append([g,len(models),len(p),worst['part'],*[round(x,3) for x in (reach,old-reach,close-reach,close,medium-reach,end-reach)]])
    with (d/'Clearance.tsv').open('w',newline='',encoding='utf8') as f:
        csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
    print('Renderers',sum(x[1] for x in rows[1:]),'near pieces',sum(x[2] for x in rows[1:]),'min clearance',min(x[6] for x in rows[1:]))
def paired():
    src,dst=checked('PetalPairs')
    audit(src)
    for file in ['Probe.tsv','Grid.tsv','Costs.tsv','Frames.tsv']:keep(src,file,dst)
    c=read(src/'Costs.tsv')
    assert len(c)==18 and {v['mode'] for v in c}=={'Normal','Full','Canal'}
    assert {v['site']for v in c}=={'ReverseOrchard','Rail0_9','Sound','LineSound','ReverseNursery','Bank'}
    assert max(int(r['over8'])for r in read(src/'Frames.tsv')if r['mode']=='Full')==0
def bridge(tag):
    src,dst=checked('Platform'+tag)
    for file in ['Bridge.tsv','BridgeParts.tsv']:keep(src,file,dst)
    rows=read(src/'Bridge.tsv')
    assert len({r['camera']for r in rows})==len(rows)==1180
    assert len(read(src/'BridgeParts.tsv'))==8
    for deck,count in [('upper',420),('lower',170)]:
        for direction in ['1','-1']:
            take=[r for r in rows if r['deck']==deck and r['direction']==direction]
            assert len(take)==count
            assert all(0<(float(b['metres'])-float(a['metres']))*int(direction)<2.001 for a,b in zip(take,take[1:]))
            for a,b in zip(take,take[1:]):
                cross=a['now']!=b['now'] or a['old']!=b['old']
                assert (b['groups']=='True')==cross==(int(b['oldRGB'])>=0)==(int(b['nowRGB'])>=0)
            snaps=[r for r in take if int(r['changed'])>=0]
            assert all(int(r['repeat'])==int(r['forcedDelta'])==0 for r in snaps)
            print(tag,deck,direction,len(snaps),*[sum(int(r[col])>120 for r in take) for col in ('oldRGB','nowRGB')],max(int(r['nowRGB'])for r in take))
            for r in sorted(snaps,key=lambda v:int(v['changed']),reverse=True)[:2]:
                for suffix in ['Was','Now']:keep(src,r['camera']+suffix+'.jpg',dst)
    for key in ['NeedleHighIn105','NeedleLowOut56']:
        for ending in ['Was','Now']:keep(src,key+ending+'.jpg',dst)
def coverage():
    views=[r for r in read(d/'PlatformFinal/Views.tsv') if r['view'].startswith('S')]
    rows=[['group','tier','angles','visible','emptyMasks','peakArea','peakChange','needsView']]
    for i,k in sorted({(int(r['group']),int(r['tier']))for r in views}):
        items=[v for v in views if int(v['group'])==i and int(v['tier'])==k]
        live=sum(int(v['priorVisible'])+int(v['nextVisible'])>0 for v in items)
        assert len(items)==6
        rows.append([i,k,len(items),live,sum(int(v['priorArea'])==0 for v in items),max(int(v['priorArea'])for v in items),max(int(v['rgb'])for v in items),int(not live)])
    with (d/'Coverage.tsv').open('w',newline='',encoding='utf8') as f:
        csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
    print(len(rows)-1,'finite switches,',sum(r[-1] for r in rows[1:]),'without lit views')
def gallery():
    from html.parser import HTMLParser
    class Check(HTMLParser):
        files=set()
        def handle_starttag(self, name, attrs):
            for k,v in attrs:
                if k in ('src','href'):
                    p=d/v
                    assert p.is_file() and p.stat().st_size>100
                    self.files.add(p)
    x=Check()
    x.feed((d/'Bridge.html').read_text(encoding='utf-8-sig'))
    assert len(x.files)==6
    rows=read(d/'PlatformFinal'/'Bridge.tsv')
    for name,pos in [('NeedleHighIn105',627),('NeedleLowOut56',503)]:
        r=next(r for r in rows if r['camera']==name)
        assert round(float(r['metres']))==pos and int(r['changed'])>50000 and int(r['nowRGB'])<=120
    print('Checked six gallery files and both positions.')
if __name__=='__main__':
    paired();bridge('Reserve')
    for tag in ['Pilot','Check','Reserve']:mask(tag)
    cost('Pilot')
    if 'cost' in sys.argv:mask('Recheck');cost('Reserve')
    if 'final' in sys.argv:mask('Final');bridge('Final');walk();clearance();coverage();gallery()
