from prepare import *
def check(tag='Probes'):
 grid=defaultdict(list)
 def key(p):return tuple(math.floor(x/36) for x in p)
 ps=list(points(tag))
 for p,t in ps:grid[key(p)].append(p)
 def dist(p):
  i,j,k=key(p);best=1e9
  for a,b,c in neighbors:
   for q in grid.get((i+a,j+b,k+c),()):
    d=math.dist(p,q)
    if d<best:best=d
  if best>36:return min(math.dist(p,q)for q,t in ps)
  return best
 stats=defaultdict(list)
 for p,t in points('Audit'):stats[t].append((dist(p),p))
 for name in ['Track','Fork']:
  for line in Path('Tools/Tarn/Output/'+name+'.tsv').read_text(encoding='utf-8-sig').splitlines():
   x,y,z=map(float,line.split('\t')[:3]);p=(x,y+1.4,z)
   stats[name].append((dist(p),p))
 report=[]
 for name,a in stats.items():
  a.sort()
  row=[name,len(a),*[round(a[int(f*(len(a)-1))][0],2)for f in [.5,.95,.99,1]]]
  report.append(row);print(*row,a[-1][1])
 (out/'Report.tsv').write_text(''.join('\t'.join(map(str,row))+'\n' for row in report))
 return stats
if __name__=='__main__':check()
