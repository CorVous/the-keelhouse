from pathlib import Path
from statistics import median
from materials import verify,folder,output,shader,pools
from derive import build
verify()
assert build()==shader.read_text(encoding='utf-8')
def rows(file):
 return [r.split('\t') for r in file.read_text(encoding='utf-8-sig').splitlines()]
def save(file,head,table):
 (folder/file).write_text('\n'.join('\t'.join(map(str,row))for row in [head.split()]+list(table))+'\n',newline='\n')
views=rows(folder/'Views.tsv')
pix=rows(output/'Saved/Pixels.tsv')
assert len(views)==44 and [r[0]for r in views]==[r[0]for r in pix]
assert all(int(row[2])==0 and int(row[1])<50 for row in pix)
save('Pixels.tsv','View Above12 Above48 Peak Sum',pix)
samples={}
for name,j,k,t in rows(output/'Saved/Timing.tsv'):
 if int(j)<0:continue
 samples.setdefault(name,{}).setdefault(int(j),{})[int(k)]=float(t)
times=[];allpairs=[]
for name,run in samples.items():
 assert len(run)==24
 x,y=([run[i][k]for i in range(24)]for k in (0,1))
 delta=[100*(1-b/a)for a,b in zip(x,y)]
 allpairs+=delta
 times.append((name,round(median(x),3),round(median(y),3),round(median(delta),2),sum(d>0 for d in delta)))
assert len(allpairs)==240
save('Times.tsv','View BeforeMs AfterMs PairedPercent FasterOf24',times)
save('Pairs.tsv','View Pair OriginalMs PoolMs',((name,i,run[i][0],run[i][1])for name,run in samples.items()for i in range(24)))
print(len(allpairs),median(allpairs),sum(d>0 for d in allpairs))
