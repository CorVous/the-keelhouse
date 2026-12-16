from fit import *
from itertools import groupby
avoid={a.split(' ')[0]for a in (D/'avoid.tsv').read_text(encoding='utf-8-sig').splitlines()}
keys=[]
def emit(m,key):
 if key[-1]!='~':keys.append(key)
 with (D/(key+'.dat')).open('wb') as f:
  assert 0<len(m.v)<65535
  f.write(struct.pack('<ii',len(m.v),3*len(m.t)))
  for p in m.v:f.write(struct.pack('<3f4s',*p[:3],p[6]))
  for t in m.t:
   a,b,c=[V(*m.v[i][:3])for i in t]
   n=(b-a).cross(c-a)
   assert n.dot(n)>1e-9
   f.write(struct.pack('<3i',*t))
 print(key,len(m.t))
navy='203e46';dark='122c37';verd='457773';rim='ba7948';reed='e6ac61';rust='95472b'; marine='426169'
def bearing(i,c,r,R,detail):
 m=Body()
 # Apothem at the maximum reach of the flutes. Lap both edges into the original belt.
 def good(j):return f'P{i}_{j%32}'not in avoid
 for j in range(32):
  if not good(j):continue
  theta=j*tau/32
  u=V(cos(theta),0,sin(theta))
  v=u.cross(Y)
  w=R*math.tan(tau/64)
  at=lambda h,rho,k:c+Y*h+(u+v*(math.tan(tau/64)*k))*rho
  paint=([marine,'486d73','4b7771',marine,'405862'][(i*13+j*7)%5] if (j+i*5)%23 else rust)
  prof=[(-5.2,.68*r,dark),(-7.7,R-.42,navy),(-6.48,R+1.0,rim),(-5.38,R+1.0,dark),(-4.75,R,paint),(4.72,R,navy),(5.3,R+1.17,rust),(6.26,R+1.17,reed),(6.72,R+.77,rim),(7.8,R-.41,rust),(6.51,.68*r,dark)]
  if not detail:prof=[prof[k] for k in (0,1,2,3,4,5,6,8,9,10)]
  for (h,rho,col),(hh,rr,_)in zip(prof,prof[1:]):
   m.quad(at(h,rho,-1),at(hh,rr,-1),at(hh,rr,1),at(h,rho,1),col,u*(hh-h)+Y*(rho-rr))
  for s in (-1,1):
   if not good(j+s):
    for (h,rho,_),(hh,rr,_)in zip(prof[1:-2],prof[2:-1]):
     m.quad(at(h,rho,s),at(hh,rr,s),at(hh,.68*r,s),at(h,.68*r,s),rim,v*s)
  p=c+u*R
  # The key plates are spaced with the 32 old climbing bolts.
  if detail:
   for k in [-1,1]:
    m.box(p+v*((w-.32)*k)+u*.16,v*.23,Y*4.99,u*.29,navy)
    for f in [-3.65,3.65]:
     a=p+v*((w-.32)*k)+Y*f
     m.box(a+u*.56,v*.25,Y*.25,u*.17,reed)
   m.rod(p-u*.2,p+u*.51,3.93,dark,8)
   m.rod(p+u*.45,p+u*.85,3.34,verd,8)
   m.rod(p+u*.8,p+u*1.98,2.44,reed,6)
   m.rod(p+u*1.94,p+u*2.26,1.63,rim,8)
   angle=.37*sin(173*j+i*3.764)
   m.box(p+u*2.26,(v*cos(angle)+Y*sin(angle))*.91,(Y*cos(angle)-v*sin(angle))*.19,u*.12,dark)
  else:m.rod(p-u*.35,p+u*2,2.7,reed,6)
  # Paired wedges disappear into the stone above and below the belt.
  if j%4==(i%2) and good(j-1) and good(j+1):
   for s in [-1,1]:
    core=c+Y*(s*7.45)
    for k in [-1,1]:
     a=core+v*(k*w*.48)
     b=a+u*(R-.77)
     end=a+u*(r*.515)+Y*(s*6.25)
     m.bar(b-Y*(s*.72),end,1.55,2.42,rust)
     if detail:m.bar(b+Y*(s*.64),end+Y*(s*.72),.63,.78,rim)
 return m
for i,c,r,rho in collars():
 for detail in (True,False):emit(bearing(i,c,r,rho,detail),f'Bearing {i-2:02d}'+(''if detail else '~'))

def drain(m,d,n,a,b,detail,kind):
 # Shallow recess, rolled half-pipe, shoe plates and the two inspection boxes.
 L=math.dist(a,b)
 mid=(a+b)*.5
 paint=[rust,verd,'99604b','466d70'][kind]
 if not detail:
  # Folded metal profile including the face and both returns. Buried backs omitted.
  points=[(-4.41,-.21),(-3.91,.88),(-2.16,.91),(-1.4,2.83),(1.4,2.83),(2.16,.91),(3.91,.88),(4.41,-.21)]
  strip=[Z*x+n*h for x,h in points]
  for j,(x,y) in enumerate(zip(strip,strip[1:])):
   m.quad(a+x,b+x,b+y,a+y,[dark,marine,paint,paint,paint,marine,dark][j],n)
  for t,p in [(1,a),(-1,b)]:
   m.box(p+d*t*2.43+n*1.61,d*2.45,Z*4.12,n*1.99,navy)
  for i in range(max(1,round((L-10)/22))):
   p=a+d*(5+(i+.5)*(L-10)/max(1,round((L-10)/22)))
   m.quad(p+Z*1.44+n*2.89-d*.88,p+Z*1.44+n*2.89+d*.88,p-Z*1.44+n*2.89+d*.88,p-Z*1.44+n*2.89-d*.88,rim,n)
  return
 m.box(mid-n*.28,d*(L*.5),Z*4.45,n*.5,navy)
 m.rod(a+n*.42,b+n*.42,2.54,paint,10 if detail else 6)
 if detail:
  for s in (-1,1):
   p=mid+Z*(s*3.31)
   m.box(p+n*.54,d*(L*.5),Z*.54,n*.63,'758789')
   m.box(p+n*1.13,d*(L*.495),Z*.2,n*.23,rim)
 for k,p in enumerate([a+d*2.4,b-d*2.4]):
  m.box(p+n*1.2,d*2.51,Z*4.07,n*1.98,marine)
  m.box(p+n*3.41,d*1.96,Z*3.55,n*.38,dark)
  if detail:
   for j in range(-2,3):
    m.box(p+n*3.95+d*(.69*j),d*.18,Z*2.85,n*.33,rim if k else verd)
 count=max(1,round((L-10)/22))
 for i in range(count):
  p=a+d*(5+(i+.5)*(L-10)/count)
  m.box(p+n*.59,d*.72,Z*4.21,n*.85,navy)
  ring=[p+n*(.47+2.93*sin(tau*j/10))+Z*(2.93*cos(tau*j/10))for j in range(6)]
  for l,h in zip(ring,ring[1:]):
   m.quad(l-d*.79,h-d*.79,h+d*.79,l+d*.79,rim if i%3 else verd,n)
  for s in (1,-1):
   m.face([r+d*(s*.79)for r in ring],navy,d*s)
  if detail:
   for k in (-1,1):
    q=p+Z*(k*3.46)+n*1.36
    m.box(q+n*.23,Z*.42,d*.42,n*.34,reed)
   if i%3==1:
    q=p+n*.45
    m.rod(q+n*2.67,q+n*3.88,1.49,dark,6)
    m.rod(q+n*3.78,q+n*4.18,1.21,reed,6)
    m.box(q+n*4.2,d*.24,Z*.77,n*.12,rust)
def sections():
 for s,j,f,a,b,w in ribs():
  d=(b-a).unit()
  n=V(d[1],-d[0],0)*(s*f)
  for k in (-1,1):
   if (j+4)%5==0 and k==-s:continue
   def free(l):return f'R{s}_{j}_{f}_{k}_{l}'not in avoid
   for ok,seq in groupby(range(20),free):
    portion=list(seq)
    if not ok:continue
    off=Z*(k*w*.29)
    p=a+off+(b-a)*(portion[0]/20)+d*2
    q=a+off+(b-a)*((portion[-1]+1)/20)-d*2
    if math.dist(p,q)>26:
     yield ('Port' if s<0 else 'Starboard')+f' {j//4+1:02d}',(d,n,p,q,(j+k+f)%4)
parts=list(sections())
print('Runs',len(parts))
for title,group in groupby(parts,lambda p:p[0]):
 items=list(group)
 for detail in (True,False):
  m=Body()
  for _,(d,n,a,b,kind)in items:drain(m,d,n,a,b,detail,kind)
  emit(m,title+('' if detail else '~'))
(D/'Chunks.txt').write_text('\n'.join(keys))
