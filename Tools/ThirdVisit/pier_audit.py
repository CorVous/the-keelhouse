"""Compare original and compiled harbour walks, plus radial probes at their own switch distances."""
from pathlib import Path
from collections import Counter
import re,shutil
T=Path(__file__).resolve().parent
E=T/'Evidence'/'Harbour'
O=T/'Output'
E.mkdir(exist_ok=True)
def read(d,f):return [x.split('\t') for x in (d/(f+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def review(key):
    folder=O/key
    dest=E/key
    dest.mkdir(exist_ok=True)
    restore=(O/(key+'.txt')).read_text(encoding='utf-8-sig')
    assert all(x in restore for x in ('same = True','restored = True','isDirty = False'))
    assert re.search(r'activeUndo = (\d+), afterUndo = \1,',restore)
    for f in ('Moves','Cuts','Pool','Eyes'):shutil.copyfile(folder/(f+'.tsv'),dest/(f+'.tsv'))
    (dest/'Result.txt').write_text(restore,encoding='utf-8')
    roster=read(folder,'Pool')
    moves=read(folder,'Moves')
    cuts=read(folder,'Cuts')
    assert all(int(m[2])==0 for m in moves)
    keys={m[0] for m in sorted(moves,key=lambda m:-int(m[1]))[:7]}
    if key=='PierRetry':keys.update(['Look29','Pier6','Pier31','Toward57','Toward67','Look18','Toward4'])
    for eye in keys:
        for img in folder.glob(eye+'*.jpg'):
            if img.stem[len(eye):] in ('Auto','Prior'):shutil.copyfile(img,dest/img.name)
    result={x[0]:int(x[1]) for x in moves}
    if 'Outer' in key:
        assert len(moves)==75
        target={(a,b):int(v) for a,b,old,new,v in cuts}
        for name in result:
            k,angle,l=re.fullmatch(r'R(\d+)A(\d)L(\d)B',name).groups()
            assert (name,k) in target,(name,k)
        print('   single group over 120',sum(v>120 and a.startswith('R'+b+'A') for (a,b),v in target.items()))
    print(key,len(result),sum(x>120 for x in result.values()),sum(result.values()),'peak',max(result,key=result.get),max(result.values()))
    for a,b,_,_,v in sorted(cuts,key=lambda t:-int(t[-1]))[:4]:print('  ',a,roster[int(b)][1],v)
    return result,roster
changes={}
for before,after in [('PierSweep','PierRetry'),('PierReserve','PierReserveRetry'),('PierOuter','PierOuterRetry')]:
    m,p=review(before)
    n,q=review(after)
    assert m.keys()==n.keys()
    if 'Outer' not in before:assert read(O/before,'Eyes')==read(O/after,'Eyes')
    edits=[]
    for a,b in zip(p,q,strict=True):
        assert a[:-1]==b[:-1]
        if a[-1]!=b[-1]:edits.append([a[0],a[1],a[-1],b[-1]])
    assert len(edits)==10,edits
    assert changes.setdefault('ranges',edits)==edits
    print('largest increases',sorted(((n[k]-m[k],k) for k in m if n[k]>m[k]),reverse=True)[:4])
    changes[before]=[[k,str(m[k]),str(n[k]),str(n[k]-m[k])] for k in m]
for k,rows in changes.items():(E/(k+'.tsv')).write_text(''.join('\t'.join(row)+'\n' for row in rows),encoding='utf-8')

