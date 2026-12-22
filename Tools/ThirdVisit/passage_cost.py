from pathlib import Path
import csv,math
T=Path(__file__).resolve().parent
V=T.parent/'Tenth'
E=T/'Evidence'/'Passages'
def read(f):return [line.split('\t') for line in f.read_text(encoding='utf-8-sig').splitlines() if line]
views=read(V/'Traverse.tsv')+[['Right',0,1.7,-5.65,4.66308,1.7,4.35,80],['Pier',0,1.7,-1.15,4.66308,1.7,8.85,80]]
for l in (V/'Shore.tsv').read_text(encoding='utf-8-sig').splitlines():
    if l:views.append(['Water_'+l.split()[0]]+l.split()[1:])
assert len(views)==124
def times(tag):
    with (T/'Evidence'/tag/(tag+'DAreas.tsv')).open(encoding='utf-8-sig') as f:return {r['View']:float(r['MeanMs']) for r in csv.DictReader(f,delimiter='\t')}
p=read(E/'PierPortalFit'/'Pool.tsv')
sizes={t[1]:list(map(int,t[4].split())) for t in read(E/'Info.tsv')}
changed=read(E/'PierPortalFit'/'Changed.tsv')
prior=times('Keystone')
for tag in ['Abutment','AbutmentRepeat']:
    if not (T/'Evidence'/tag/(tag+'DAreas.tsv')).exists():continue
    now=times(tag)
    table=['View\tBefore\tAfter\tChange\tDifferent_groups\tNominal_input_vertices_delta\tLevels']
    for v in views:
        name=v[0];eye=tuple(map(float,v[1:4]));factor=1/math.tan(math.radians(float(v[7])/2))
        delta=0;which=[]
        for idx,g,before,after in changed:
            ctr=tuple(map(float,p[int(idx)][3][1:-1].split(',')))
            def level(raw):
                r=list(map(float,raw.split()))
                assert len(r)==len(sizes[g])
                return next((i for i,t in enumerate(r) if t*factor>=math.dist(ctr,eye)),len(r))
            a,b=level(before),level(after)
            if a!=b:
                cnt=sizes[g]+[0]
                delta+=cnt[b]-cnt[a]
                which.append(f'{g} {a}>{b}')
        table.append('\t'.join(map(str,[name,prior[name],now[name],round(now[name]-prior[name],6),len(which),delta,' | '.join(which)])))
        if now[name]>=5 or name in ['Arc','Backwash','Rain','Water_Backwash','ReverseCrest','Start','Pier']:
            print(tag,table[-1][:139])
    (E/(tag+'Views.tsv')).write_text('\n'.join(table)+'\n',encoding='utf8')
