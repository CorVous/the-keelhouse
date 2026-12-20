"""Check the production passage levels against the original walks and independent profiles."""
from pathlib import Path
import shutil,re,sys,math
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence'/'Passages'
E.mkdir(exist_ok=True)
def table(folder,name):
    return [line.split('\t') for line in (folder/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def collect(key,names):
    x=O/key
    y=E/key
    y.mkdir(exist_ok=True)
    r=(O/(key+'.txt')).read_text(encoding='utf-8-sig')
    assert all(test in r for test in ('same = True','restored = True','isDirty = False'))
    assert re.search(r'activeUndo = (\d+), afterUndo = \1,',r)
    (y/'Result.txt').write_text(r,encoding='utf8')
    for n in names:shutil.copyfile(x/(n+'.tsv'),y/(n+'.tsv'))
    return y
def shots(key,views):
    for view in views:
        for tag in ('Auto','Prior','Full'):
            path=O/key/(view+tag+'.jpg')
            if path.exists():shutil.copyfile(path,E/key/path.name)
def ends():
    for key in ['EndsBefore','EndsAfter']:
        y=collect(key,['Coverage','Ends'])
        test=table(y,'Ends')
        coverage=table(y,'Coverage')
        assert len(coverage)==56 and len(test)==112
        assert set(t[1] for t in coverage)==set(t[1] for t in table(O/'PortalFacts','Info'))
        assert all(int(t[5])==0 for t in test)
        pool=table(O/('PierPortal' if key=='EndsBefore' else 'PierPortalFit'),'Pool')
        # Calculate independently from the unscaled roster. The first diagnostic
        # divided twice in the printed range only. The camera and level query
        # both multiplied the scaled sizes by the editor's actual bias.
        for row in coverage:
            distance=float(pool[int(row[0])][-1].split()[0])/(2*math.tan(math.radians(56)))
            raw=float(row[2])
            assert abs(distance-raw)<.005 or (key=='EndsBefore' and abs(distance-raw*2)<.005)
            row[2]=str(distance)
            row[4]=str(distance-float(row[3]))
        (y/'Clearance.tsv').write_text(''.join('\t'.join(a)+'\n' for a in coverage),encoding='utf8')
        if key=='EndsBefore':
            prior=test
            views={t[0] for t in sorted(test,key=lambda t:-int(t[3]))[:6]}
            views.update(t[0] for t in test if t[0] in ('G3113S1','G569S1','G2507S1','G3364S1','G199S1'))
        else:
            assert all(a[:2]==b[:2] and a[6:]==b[6:] for a,b in zip(prior,test))
        shots(key,views)
        print(key,'whole bounds covered',sum(float(t[4])>=0 for t in coverage),'minimum clearance',min(float(t[4]) for t in coverage),'end views at near',sum(t[2]=='0' for t in test),'over 120',sum(int(t[3])>120 for t in test),'max difference',max(int(t[3]) for t in test),'visible over 120',sum(int(t[4])>120 for t in test),'off',sum(t[-2:]!=['True','False'] for t in test))
        if key=='EndsAfter':
            assert all(float(t[4])>0 for t in coverage)
            assert all(t[2]=='0' and t[3]=='0' for t in test)
def compare(before,after,n,keep):
    base,now=before,after
    views=set(keep.split())
    for key in (before,after):
        y=collect(key,['Pool','Moves','Cuts','Eyes'])
        roster=table(y,'Pool')
        rows=table(y,'Moves')
        cuts=table(y,'Cuts')
        moves={r[0]:int(r[1]) for r in rows}
        assert len(moves)==n and all(int(r[2])==0 for r in rows)
        if key==before:
            start=moves
            p=roster
        else:
            assert start.keys()==moves.keys()
            assert table(O/before,'Eyes')==table(O/after,'Eyes')
            assert len(p)==len(roster)==4124
            changed=[]
            for a,b in zip(p,roster):
                assert a[:-1]==b[:-1]
                if a[-1]==b[-1]:continue
                assert all(float(i)<=float(j)+.0005 for i,j in zip(a[-1].split(),b[-1].split()))
                changed.append([a[0],a[2].split(' | ')[0].split('+')[0],a[-1],b[-1]])
            assert len(changed)==56
            assert set(t[1] for t in changed)==set(t[1] for t in table(O/'PortalFacts','Info'))
            (y/'Changed.tsv').write_text(''.join('\t'.join(a)+'\n' for a in changed),encoding='utf8')
            (y/'Paired.tsv').write_text(''.join(f'{k}\t{start[k]}\t{v}\t{v-start[k]}\n' for k,v in moves.items()),encoding='utf8')
            print('new spikes',sorted(((v-start[k],k) for k,v in moves.items() if v-start[k]>120),reverse=True)[:4])
        views.update(sorted(moves,key=lambda k:-moves[k])[:6])
        targets={a[1] for a in table(O/'PortalFacts','Info')}
        seen=[(int(v),a,roster[int(b)][1]) for a,b,old,new,v in cuts if int(v)>120 and roster[int(b)][2].split(' | ')[0].split('+')[0] in targets]
        print(key,len(rows),sum(v>120 for v in moves.values()),sum(moves.values()),max(moves.values()),max(moves,key=moves.get),'targets',len(seen),sorted(seen,reverse=True)[:3])
    for key in (before,after):shots(key,views)
shutil.copyfile(O/'PortalFacts/Info.tsv',E/'Info.tsv')
if 'pilot' in sys.argv or len(sys.argv)==1:compare('PierPortal','PierPortalFit',227,'REEFRight43 REEFRight46 REEFRight55 REEFRight59 REEFBack1 REEFHall57')
if 'ends' in sys.argv or len(sys.argv)==1:ends()
if 'reserve' in sys.argv or len(sys.argv)==1:compare('PierPortalReserve','PierPortalReserveFit',380,'')
if 'deck' in sys.argv or len(sys.argv)==1:compare('PierReserveRetry','PierReserveFit',188,'Crane2')

def extra():
    y=collect('Boughs',['Arches','ArchesFull','ArchesFoot','ArchesViews','Tree','Trees'])
    a,b,c=table(y,'Arches'),table(y,'ArchesFull'),table(y,'ArchesFoot')
    assert len(a)==len(b)==79 and len(c)==27
    assert all(x[:6]==z[:6] and z[6]=='12' for x,z in zip(a,b))
    assert sum(12-int(x[6]) for x in a)==len(c)
    assert all(float(t[3])>0 and float(t[4])>0 for t in b)
    views=table(y,'ArchesViews')
    assert len(views)==16
    for t in views:
        if int(t[3])>500:
            for suffix in ['L0','L1']:
                name=t[0]+suffix+'.jpg'
                shutil.copyfile(O/'Boughs'/name,y/name)
    y=collect('BellGrade',['Feet','Eyes','Pool','Cuts','Moves'])
    feet=table(y,'Feet')
    assert len(feet)==314
    assert max(abs(float(t[4])) for t in feet)<.15
    moves=table(y,'Moves')
    assert len(moves)==312 and all(int(t[2])==0 for t in moves)
    roster=table(y,'Pool')
    assert roster==table(O/'PierPortalFit','Pool')
    hits=[(int(v),a,roster[int(i)][1]) for a,i,_,_,v in table(y,'Cuts') if int(v)>120]
    print('Bell: highest contributions',sorted(hits,reverse=True)[:5])
    target={t[0] for t in table(E/'PierPortalFit','Changed')}
    print('Bell: targets',[(i,k,v) for k,i,_,_,v in table(y,'Cuts') if int(v)>120 and i in target])
    print('Bell: over threshold',sum(int(t[1])>120 for t in moves))
    shots('BellGrade',[m[0] for m in sorted(moves,key=lambda t:-int(t[1]))[:5]]+['Rise1','Rise41','Rise81','Rise137','Return5','Return53'])
if 'extra' in sys.argv or len(sys.argv)==1:extra()

