"""Count changed source bytes against the v6 upload. Never builds, fetches or publishes."""
from pathlib import Path
import subprocess as sp, csv, re, sys
def git(*args, data=None):
    return sp.check_output(['git',*args],input=data)
def rev(ref):
    return git('rev-parse','--verify',ref+'^{commit}').decode().strip()
old=rev('61aa36d3')
new=rev(sys.argv[1])
dest=Path('Tools/ThirdVisit/Evidence')/('Sources'+new[:8])
dest.mkdir(exist_ok=True)
diff=git('diff','--raw','--no-abbrev','--no-renames','-z',old,new,'--','Assets').rstrip(b'\0').decode().split('\0')
assert len(diff)%2==0
changes=[]
for meta,path in zip(diff[::2],diff[1::2]):
    _,_,a,b,status=meta.split()
    assert status in ('A','M','D')
    changes.append((path,a,b,status))
ids=sorted({x for _,a,b,_ in changes for x in (a,b) if x.strip('0')})
def batch(mode,oids):
    return git('cat-file',mode,data=''.join(x+'\n' for x in oids).encode())
length={'0'*40:0}
for line in batch('--batch-check',ids).decode().splitlines():
    oid,kind,size=line.split()
    assert kind=='blob'
    length[oid]=int(size)
pointers=[x for x in ids if length[x]<=512]
raw=batch('--batch',pointers)
for x in pointers:
    header,raw=raw.split(b'\n',1)
    assert header.decode().split()[0]==x
    n=length[x]
    payload,raw=raw[:n],raw[n+1:]
    if payload.startswith(b'version https://git-lfs.github.com/spec/v1'):
        length[x]=int(re.search(rb'(?m)^size (\d+)$',payload)[1])
assert not raw
rows=[(path,status,length[a],length[b],length[b]-length[a]) for path,a,b,status in changes]
with (dest/'Delta.tsv').open('w',newline='',encoding='utf-8') as f:
    wr=csv.writer(f,delimiter='\t')
    wr.writerow('Path Status Old New Delta'.split())
    wr.writerows(rows)
lines=[f'From {old}',f'To {new}','Previously uploaded bytes 599956850','Source only. LFS sizes taken from pointers. No estimate of bundle compression or generated build content.',
       'Kind Count AddedCount RemovedCount OldBytes NewBytes SumDelta PositiveDelta']
for ext in sorted({Path(row[0]).suffix for row in rows})+['Total']:
    sub=[row for row in rows if ext=='Total' or row[0].endswith(ext)]
    lines.append(' '.join(map(str,[ext,len(sub),sum(x[1]=='A' for x in sub),sum(x[1]=='D' for x in sub),
                                   *[sum(x[i] for x in sub) for i in (2,3,4)],sum(max(0,x[4]) for x in sub)])))
report='\n'.join(lines)+'\n'
(dest/'Size.txt').write_text(report)
print(report)
