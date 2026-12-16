from pathlib import Path
import csv,collections,math
base=Path("Tools/Cambers")
out=base/"Output"
def read(f):return list(csv.reader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
src=read(out/'Sources.tsv')+read(out/'Rails.tsv')
near=read(out/'Nearby.tsv')
spots={s[0]:tuple(map(float,s[1:])) for s in read(base/'Spots.tsv')}
def data(tag='Rays'):
 d=collections.defaultdict(dict)
 for name,l,k,r in read(out/(tag+'.tsv')):
  d[name][int(l),int(k)]=[t.rsplit(':',2)for t in r.split('|')]if r else []
 return d

import struct,functools
@functools.cache
def get(i):
 if i in (20,46):
  original=12 if i==20 else 43
  assert src[original][4:]==src[i][4:]
  return get(original)
 a=(out/(str(i)+'.bin')).read_bytes()
 n,k=struct.unpack_from('ii',a)
 return list(struct.iter_unpack('fff',a[8:8+12*n])),list(struct.iter_unpack('iii',a[8+12*n:]))
def loc(p,n):
 x,y,z,u,v,w=spots[n];a,b,c=p
 return (a-x)*(-v)+(c-z)*u,b-y,(a-x)*u+(c-z)*v
def pts(i,n):
 return [loc(q,n)for q in get(i)[0]]
def rng(v):
 return [(round(min(k),4),round(max(k),4))for k in zip(*v)]
def s(v):
 return tuple(round(t,3)for t in v)
def group(i,n,bounds):
 vs=pts(i,n);ts=get(i)[1];t=[(j//3,vs[a],vs[b],vs[c])for j,(a,b,c)in enumerate(ts)if any(bounds(vs[k]) for k in (a,b,c))]
 return t

sets={'West':[94,95,96,97,98],'Gauge':[101,102],'Door Fifth tide':[105,106,107,108,109],'Door Seedfall':[112,113,114],'Door Swing bridge':[117,118,119,120,124,125],'Door North wash':[128,129,130,131,132],'Door Pools gate':[133,134,135,136,137],'Door Clay gate':[140,141,142,143],'Door Kite ascent':[144,145,146,147,148]}
# Fit by station along branch and signed distance from its centerline.
def xyz(n,x,y,t):
 a,b,c,u,v,w=spots[n];return a-v*x+u*t,b+y,c+u*x+v*t
def clamp(t):return max(0,min(t,1))
def weight(t,lim):return clamp(1-t/lim)
def move(i,n,p):
 if n=='Turn 3':
  x,y,t=loc(p,n)
  if abs(t)<.3:return p
  # Seat the outer edges on the regraded road, leaving the center flashing proud.
  near=x<0
  dy=(-.018 if near else -.066)if t>0 else (-.039 if near else -.022)
  return xyz(n,x,y+dy,t)
 if n=='Gauge':
  # On the blank sector, between the two radial lines.
  return (p[0]-.15,p[1],p[2]+1.07)
 if n=='Turn 6':
  x,y,t=loc(p,n)
  if t<-.90:y-=.009
  if t>2.9:y-=max(0,.012-.0035*(x-.54))
  return xyz(n,x,y,t)
 if n=='Rails':
  x,y,z=p
  if x<194.68:return p
  return (x+1.4108,y+.025,z-.286)if z>-265 else (x+1.3319,y+.118,z+.175)
 if n=='West':
  x,y,z=p
  if x<194.50 or x>196.04:return p
  f=clamp((x-194.742)/1.258)
  # The former return extended six metres past the mouth. The road turns
  # here, so use the local edge of the uphill segment for the cut.
  if i==95:y-=.027*f
  return x+f*(.011+.03106*(z+262.803)),y+f*(-.078-.0373*(z+262.803)),z
 x,y,t=loc(p,n)
 if abs(x)>3.9 or t< -1.4 or t>9.0:return p
 if i in (133,140):
  # Collision ran 29 mm below the actual wearing boards.
  if abs(y+.029)<.001 and -.32<t<-.10 and abs(x)<1.51:
   t=-.033;y=.001
  else:return p
 elif i in (117,118,124,125):
  # Bevel the two lips of the hinged apron. Keep the checker-plate and
  # its little copper rivets together with the casting.
  across=884.74-p[0]
  y-=.057*weight(across,.62)+.029*weight(1.715-across,.63)
 elif n=='Door Fifth tide':
  start=-.3363+.3764*x
  f=weight(t-start,3.11)
  dt=(-.033-start)*f
  x+=-.3764*dt+.02*x*f
  t+=dt
  y+=(-.017+.05263*x)*f
 elif n=='Door Seedfall':
  start=-.035-.06912*x
  f=weight(t-start,2.72)
  t+=(.319-start)*f
  y-=.036*f
 elif n=='Door Kite ascent':
  start=.0354-.07691*x
  f=weight(t-start,2.124)
  t+=(.671-start)*f
  y+=(-.0349-.05737*x)*f
 elif n=='Door North wash':
  start=-.0086+.03485*x
  f=weight(t-start,5.43)
  t+=(1.456-start)*f
  y+=(-.059-.05148*x)*f
 else:return p
 return xyz(n,x,y,t)
def lost(i,n):
 ps,ts=get(i)
 if n=='West':
  # Keep the existing end face, omit the overlapping duplicate.
  end={94:2810,95:2108,96:732,97:6374,98:1257}[i]
  assert not any(ps[a][0]>196.04 for tri in ts[:end]for a in tri)
  return set(range(end,len(ts)))
 if i==12:return set(range(16,len(ts)))
 if i==43:return {j for j in range(len(ts))if j%120>=24}
 if i==118:
  # The small studs, apart from the hinges and the lateral guard iron.
  return {j for j,t in enumerate(ts)if all(abs(ps[k][2]+2588)<1.79 for k in t)}
 if i==128:
  # Remove individual raised plank colliders only where there is a continuous bed.
  omit=set()
  for j,t in enumerate(ts):
   if j+12>len(ts):break
   a,b,c=[ps[k]for k in t]
   if not 3.46<math.dist(a,b)<3.53 or not .22<math.dist(b,c)<.32:continue
   ids={k for face in ts[j:j+12]for k in face}
   if len(ids)!=24:continue
   if not .085<max(ps[k][1]for k in ids)-min(ps[k][1]for k in ids)<.18:continue
   if max(ps[k][1]for k in ids)-max(a[1],b[1],c[1])>.002:continue
   if len({tuple(round(x,3)for x in ps[k])for k in ids})>8:continue
   omit.update(range(j,j+12))
  return omit
 return set()
sets['Turn 3']=[12,20]
sets['Turn 6']=[43,46]
sets['Rails']=[151,152,153]
def make():
 with (base/'Pieces.tsv').open('w')as manifest:
  for n,ids in sets.items():
   for i in ids:
    if i in (119,120,134,135,136,137,141,142,143):continue
    vs,tris=get(i);edits={}
    for k,p in enumerate(vs):
     new=move(i,n,p)
     if math.dist(p,new)>1e-5:edits[k]=new
    lostids=lost(i,n)
    assert edits or lostids,i
    print(*src[i],len(edits),len(lostids),file=manifest,sep='\t')
    with open(out/(str(i)+'.patch'),'wb')as f:
     for k,p in edits.items():f.write(struct.pack('ifff',k,*p))
     for j in sorted(lostids):f.write(struct.pack('i',j))
    print(i,len(edits),len(lostids))

def collars(i):
 ps,ts=get(i)
 active=set(k for t in ts for k in t)
 neighbors=collections.defaultdict(set)
 for tri in ts:
  for k in tri:neighbors[k].update(tri)
 cuts={};assign={}
 for n,u,v,limit in read(base/'Planes.tsv'):
  tag='Turn '+n;u,v,limit=map(float,(u,v,limit))
  a,b,c,l,h,w=spots[tag]
  cosine=u*l+v*h;sine=-u*h+v*l
  def coords(k):
   x,y,t=loc(ps[k],tag)
   return x,y,t,cosine*t+sine*x
  ring=set()
  for k in active:
   x0,y0,z0=ps[k]
   if abs(x0-a)+abs(z0-c)>24 or abs(y0-b)>3.3:continue
   x,y,t,s=coords(k)
   if abs(x)>w+.12 or abs(t)>2 or y>.018 or abs(s)>.068:continue
   if abs(s+.065)<.002 and (abs(y)<.001 or abs(y+.254*w)<.055 or abs(y+.127*w)<.05):ring.add(k)
   if i==2 and abs(s)<.06 and abs(x)>w-.75 and -.15<=y<=.017:ring.add(k)
  # Long edges identify the two halves separately, even at the axis.
  keep=set(k for k in ring if any(coords(h)[3]>3 for h in neighbors[k]))
  keep.update(k for k in ring if not any(coords(h)[3]<-3 for h in neighbors[k]))
  for k in keep:
   x,y,t,s=coords(k)
   z=0
   if i==2 and abs(s)<.06 and abs(x)>w-.75 and -.15<=y<=.017:
    z=(1 if cosine>0 else -1)*(.013 if y<-.08 else .0)
   shift=(z-t)/cosine
   x+=sine*shift
   drop=limit+.021 if tag!='Turn 3' else .012
   if tag=='Turn 6':drop=-.021-.0133*x
   new=xyz(tag,x,y-drop,z)
   assert k not in assign
   assign[k]=new
   cuts[k]=(tag,cosine,sine,7.5 if tag=='Turn 11' else 4 if int(n)>=4 else 2.95)
 # Split any long triangles before warping the ends, interpolating attributes.
 extras=[];faces=[];cache={}
 for tri in ts:
  sides={cuts[k][0] for k in tri if k in cuts}
  polys=[tri]
  for tag in sorted(sides):
   # Split at this end across both edges. A second corner can share the same panel.
   corner=next(k for k in tri if k in cuts and cuts[k][0]==tag)
   _,c,s,span=cuts[corner]
   def dist(k):
    if k>=len(ps):
     a,b,f=extras[k-len(ps)];return (1-f)*dist(a)+f*dist(b)
    x,y,t=loc(ps[k],tag);return c*t+s*x
   def split(a,b):
    if (tag,a,b)in cache:return cache[tag,a,b]
    if (tag,b,a)in cache:return cache[tag,b,a]
    f=(span-dist(a))/(dist(b)-dist(a))
    assert 0<f<1
    idx=len(ps)+len(extras);cache[tag,a,b]=idx;extras.append((a,b,f));return idx
   nxt=[]
   for poly in polys:
    if max(map(dist,poly))<=span or min(map(dist,poly))>=span:
     nxt.append(poly);continue
    left=[];right=[]
    for a,b in zip(poly,poly[1:]+poly[:1]):
     sa=dist(a)<span;sb=dist(b)<span
     (left if sa else right).append(a)
     if sa!=sb:
      k=split(a,b);left.append(k);right.append(k)
    nxt.extend([left,right])
   polys=nxt
  for poly in polys:
   for j in range(1,len(poly)-1):faces.append((poly[0],poly[j],poly[j+1]))
 return assign,extras,faces

def road():
 with (base/'Pieces.tsv').open('a')as table:
  for i in (1,2):
   edits,extras,faces=collars(i)
   print(*src[i],len(edits),0,file=table,sep='\t')
   with open(out/(str(i)+'.patch'),'wb')as f:
    for k,p in edits.items():f.write(struct.pack('ifff',k,*p))
   with open(out/(str(i)+'.split'),'wb')as f:
    f.write(struct.pack('ii',len(extras),len(faces)))
    for a,b,t in extras:f.write(struct.pack('iif',a,b,t))
    for a,b,c in faces:f.write(struct.pack('iii',a,b,c))
if __name__=='__main__':make();road()
