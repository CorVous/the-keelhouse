import sys
sys.path.insert(0,'Tools/Spatway')
import shop
from shop import *
root=Path('Tools/Camber')
D=shop.D=root/'Output'
def tops(i,minArea=.15):
 v,t=raw(i)
 for j,tri in enumerate(t):
  a,b,c=[V(*v[k][:3])for k in tri]
  n=(b-a).cross(c-a)
  if n[1]>2*minArea:yield j,n[1]*.5,v[tri[0]][6].hex(),[a,b,c]
def pp(a):return ','.join(str(round(x,3))for x in a)

import csv
targets=list(csv.reader((root/'Targets.tsv').read_text().splitlines(),delimiter='\t'))[1:]
names=list(dict.fromkeys(a[9] for a in targets))
def patches(i):
 v,t=raw(i)
 for j,r in enumerate(targets):
  if r[9]!=names[i//10]:continue
  a,b=[int(x)for x in r[7:9]]
  if i%10:v,t=raw(i//10*10)
  def vs(k):return [V(*v[q][:3])for q in t[k]]
  l,r=vs(a),vs(b)
  A,B=sorted(set(l)&set(r))
  C,=set(l)-set(r);E,=set(r)-set(l)
  mid=(A+B)*.5
  d=(B-A).cross(Y).unit()
  if d.dot(C-mid)>0:d=d*-1
  def rise(p):
   dp=p-mid
   offset=dp-(B-A)*(dp.dot(B-A)/((B-A).dot(B-A)))
   return offset[1]/dp.dot(d)
  yield j,a,b,A,B,C,E,d,rise(C),rise(E)
