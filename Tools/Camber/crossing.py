from fit import *
def crossing(n):
 base=[30,60,50,20][n]
 i=210+10*n
 v,t=raw(i)
 L,R=pos(v[t[0][1]]),pos(v[t[1][2]])
 assert L[1]==R[1] and L[2]<R[2]
 y=L[1];z=(L[2]+R[2])*.5
 A,B=pos(v[t[0][0]]),pos(v[t[0][2]])
 slope=[(a[1]-b[1])/(a[0]-b[0])for a,b in [(A,L),(B,R)]]
 def blend(t):return min(1,max(0,t))
 def offset(q):
  k=(q[2]-L[2])/(R[2]-L[2])
  return q[0]-L[0]-k*(R[0]-L[0])
 # Cut to the actual five stations on the east edge of the rising walk.
 station={}
 for q in raw(base)[0]:
  if abs(q[2]-z)<=4.02:station[q[2]]=max(station.get(q[2],0),q[0])
 assert len(station)==5
 def line(w):
  for a,b in zip(sorted(station),sorted(station)[1:]):
   if a<=w<=b:return station[a]+(w-a)/(b-a)*(station[b]-station[a])
  raise RuntimeError(w)
 def clip(poly):
  cuts=[poly]
  for p in sorted(station)[1:-1]:
   cuts=[r for u in cuts for r in split(u,lambda q:q[2]-p) if len(r)>=3]
  return [split(u,lambda q:q[0]-line(q[2]))[1]for u in cuts]
 def warp(q,wood):
  w=blend((q[2]-L[2])/(R[2]-L[2]))
  length=offset(q)
  amount=blend((length-4.3)/9.8)
  change=(1-amount*amount*(3-2*amount))*length*(slope[0]+(slope[1]-slope[0])*w)
  shift=(1-blend((length-3.1)/3))*.030 if wood else 0.
  if not wood and length<14.1:return q[0],y+amount*amount*(3-2*amount)*length*(slope[0]+(slope[1]-slope[0])*w),*q[2:]
  return q[0],q[1]-change-shift,*q[2:]
 for k in (i,i+1,i+3):
  src,tris=raw(k);body=Body()
  wood=k==i+3
  body.v=[warp(q,wood)for q in src]
  for tri in tris:
   pts=[src[j]for j in tri]
   if not wood and min(map(offset,pts))<14.1:
    # Resample the banking through the transition. The first four metres are level.
    parts=clip(pts) if min(map(offset,pts))<3.15 else [pts]
    for step in range(9,29):
     parts=[a for poly in parts for a in split(poly,lambda q:offset(q)-step*.5) if len(a)>=3]
    for poly in parts:
     append(body,[warp(q,False)for q in poly])
    continue
   if min(map(offset,pts))>3.15:body.t.append(tri);continue
   if wood and (min(q[2]for q in pts)<L[2]-.001 or max(q[2]for q in pts)>R[2]+.001 or max(q[1]for q in pts)<y-.14):
    body.t.append(tri);continue
   for poly in clip(pts):
    append(body,[warp(q,wood)for q in poly])
  if wood:
   # A narrow, flush brass seam follows the exact turn of the deck.
   zz=[L[2]]+sorted(station)[1:-1]+[R[2]]
   for a,b in zip(zz,zz[1:]):
    p=V(line(a),y+.029,a);r=V(line(b),y+.029,b)
    u=X*.105
    body.quad(p-u,r-u,r+u,p+u,'d7a257',Y)
    for j in range(len(body.v)-4,len(body.v)):
     q=body.v[j];body.v[j]=(*q[:6],bytes.fromhex('d7a25702'),*q[7:])
  body.save(k)
for n in range(4):crossing(n)
