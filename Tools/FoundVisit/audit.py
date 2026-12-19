from survey import *
from room import load
folder=Path('Tools/FoundVisit')
def rd(path):return list(csv.reader(open(path,encoding='utf-8-sig'),delimiter='\t'))
t=[]
for d in ('Visit','HarbourVisit','InlayVisit','FleeceVisit','UpperVisit','PierVisit'):
 path=Path('Tools')/d/'Views.tsv'
 idx=4
 if not path.exists(): path=path.parent/'Sites.tsv';idx=5
 for r in rd(path):
  try:t.append(list(map(float,r[idx:idx+3])))
  except ValueError:continue
targets=np.array(t)
def dist(p):return np.linalg.norm(targets-p,axis=1).min()
def pt(r):return np.array([float(r[k]) for k in ('x','y','z')])
def audit():
 h=load()
 miss=collections.Counter()
 with open(folder/'Candidates.tsv','w') as out:
  for i,r in h.items():
   if re.search(r'First Soil|eleven voices|The Gills',r['path'],re.I):continue
   p=pt(r);d=dist(p)
   if d<2.4:continue
   miss[r['path']]+=1
   print(i,r['path'],*p,r['height'],r['width'],r['depth'],round(d,2),sep='\t',file=out)
 print(len(targets),len(miss))
 for path,n in miss.most_common():print(n,path)
if __name__=='__main__':audit()
