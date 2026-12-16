from pathlib import Path
import csv,collections
folder=Path('Tools/Dive/Output')
data=[list(map(float,a))for a in csv.reader((folder/'Ocean.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t')]
def near(row,x1,x2,z1,z2):
 x=row[1::3];z=row[3::3]
 return max(x)>x1 and min(x)<x2 and min(z)<z2 and max(z)>z1
import math,struct
def side(poly,ax,c,sign):
 if not poly:return []
 verts=[]
 for a,b in zip(poly,poly[1:]+poly[:1]):
  d,e=a[ax]-c,b[ax]-c
  if sign*d>=0:verts.append(a)
  if d*e<0:
   pos=[s+(t-s)*d/(d-e)for s,t in zip(a,b)]
   pos[ax]=float(c)
   verts.append(tuple(pos))
 return verts
def area(poly):
 if not poly:return 0.
 return sum(a[1]*b[0]-a[0]*b[1]for a,b in zip(poly,poly[1:]+poly[:1]))*.5
def cut(poly,rect):
 x,y,l,h=rect
 parts=[]
 for axis,c,s in [(0,x,1),(0,y,-1),(1,l,1),(1,h,-1)]:
  bit=side(poly,axis,c,-s)
  if area(bit)>1e-7:parts.append(bit)
  poly=side(poly,axis,c,s)
 return parts,poly
def triangle(row):return [(row[j],row[j+2])for j in (1,4,7)]
def overlaps(rows,rect):return sum(area(cut(triangle(r),rect)[1])for r in rows if near(r,*rect))
flood=(-218,288,-184,215)
pools=[(44,102,-153,-26),(37,109,-269,-153)]
def box(r):return (r[1]-r[0])*(r[3]-r[2])
for rect in [flood,*pools]:
 print('current',rect,overlaps(data,rect),box(rect))
 assert abs(overlaps(data,rect)-box(rect))<.005
def prepare():
 changed=[];delta=[];old=[]
 for k,row in enumerate(data):
  p=triangle(row)
  if not any(near(row,*rect)and area(cut(p,rect)[1])>1e-6 for rect in pools):
   old.append(row);continue
  assert row[0]==0
  parts=[p]
  for rect in pools:parts=[u for bit in parts for u in cut(bit,rect)[0]]
  changed.append(k)
  for part in parts:
   for i in range(1,len(part)-1):
    t=[part[0],part[i],part[i+1]]
    if area(t)<1e-6:continue
    delta.append((k,t))
 new=old+[[0]+[v for x,z in t for v in (x,-.608,z)]for k,t in delta]
 for rect in pools:
  assert abs(overlaps(new,rect))<.001
 for rect in [flood,(-260,320,-360,380)]:
  expected=overlaps(data,rect)-sum(area(cut([(x,a),(x,b),(y,b),(y,a)],rect)[1])for x,y,a,b in pools)
  assert abs(overlaps(new,rect)-expected)<.001
 print('replaced',changed,'with',len(delta))
 print('removed',sum(area(triangle(data[k]))for k in changed)-sum(area(t)for k,t in delta),'square metres')
 (folder/'Removed.txt').write_text('\n'.join(map(str,changed)))
 with (folder/'Patch.tsv').open('w',newline='')as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows([k,*[v for p in t for v in p]] for k,t in delta)
if __name__=='__main__':prepare()
