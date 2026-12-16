from frame import *
red='c83b24';white='ffefd2';sea='217572';brass='e4ac56';black='193c43'
def hardware(m,n,i):
 v,t=raw(i)
 # Keep each sign, depth marker, handrail and submerged bearing.
 # There are two immersion stripes on the old toe and twelve long edge strips.
 cut={n:1416,n+1:12,n+2:212}[i]
 if i!=n+1:assert v[t[cut][0]][6].hex()[:6]=='153439'
 m.v=v.copy()
 for tri in t[cut:]:
  c=v[tri[0]][6].hex()[:6]
  if c==black or c=='9f633d':continue
  if c in (red,white) and all(v[j][1]<axes(n)[0][1]+.37 for j in tri):continue
  m.t.append(tri)
 # Discard unreferenced vertices of the old entrance.
 used=sorted({j for tri in m.t for j in tri})
 ix={j:k for k,j in enumerate(used)}
 m.t=[tuple(ix[j]for j in tri)for tri in m.t]
 m.v=[v[j]for j in used]
def cross(n,k,t):
 start=edge(n,k)[0]
 return start+(crest(n)-start)*t
def shoulder(m,n,phys,far):
 ks=seam(n)
 first=max(edge(n,k)[0]for k in ks)
 # The end plank follows the angle of the pier and curves to meet the rails.
 def at(k,t,y):
  x=cross(n,k,t)
  return floor(n,x,k,y)
 rows=[0,.25,.5,.75,1] if phys else [0,.066,.33,.56,.78,1]
 for j,(a,b)in enumerate(zip(rows,rows[1:])):
  for k,l in zip(ks,ks[1:]):
   if phys:
    for y,s in [(0,1),(-.143,-1)]:
     m.quad(at(k,a,y),at(l,a,y),at(l,b,y),at(k,b,y),oak,Y*s)
   else:
    y=.022
    c=[brass,'90502a','b86c43','af633e','c7814a'][j]
    m.quad(at(k,a,y),at(l,a,y),at(l,b,y),at(k,b,y),c,Y)
    m.quad(at(k,a,-.139),at(l,a,-.139),at(l,b,-.139),at(k,b,-.139),chest,Y*-1)
    if not far and j>0:
     m.quad(at(k,a,y+.001),at(l,a,y+.001),at(l,a+.008,y+.001),at(k,a+.008,y+.001),chest,Y)
  for k in (-1.14,1.14):
   m.quad(at(k,a,-.14),at(k,a,.022 if not phys else 0),at(k,b,.022 if not phys else 0),at(k,b,-.14),sea,axes(n)[2]*k)
 if phys:return
 o,d,u=axes(n)
 for k in (-1.103,1.103):
  p=at(k,0,.027);q=at(k,1,.027)
  m.bar(p,q,.068,.035,sea)
  if not far:
   for t in [.15,.44,.75]:
    a=at(k*.89,t,.023);m.rod(a-Y*.006,a+Y*.009,.026,brass,7)
 # Inlaid wave and the crossing's colour on a flush plate.
 p=floor(n,crest(n)-.472,0,.03)
 m.box(p,d*.334,Y*.009,u*.464,brass)
 m.box(p+Y*.01,d*.303,Y*.006,u*.435,sea)
 for j in [-1,0,1]:
  def wav(k):return p+Y*.022+u*(k*.066)+d*(.133*j+.038*sin(k*.95))
  for k in range(-5,5):m.bar(wav(k),wav(k+1),.029,.009,white)
 for s in [-1,1]:
  for j in range(3):
   a=p+u*(s*(.62+.1*j))+Y*.004
   m.box(a,d*(.09 if j!=1 else .139),Y*.01,u*.027,white if j==1 else brass)
def ramp(m,n,phys,far):
 o,d,u=axes(n);a=crest(n);e=mount(n)+10.6
 count=32 if not far else 16
 def q(x,k,y=0):return floor(n,x,k,y)
 if phys:
  steps=[a+.03875*j for j in range(17)]+[a+.62+(e-a-1.24)*j/24 for j in range(1,25)]+[e-.62+.03875*j for j in range(1,17)]
  for x,z in zip(steps,steps[1:]):
   for y,s in [(0,1),(-.14,-1)]:
    m.quad(q(x,-1.14,y),q(x,1.14,y),q(z,1.14,y),q(z,-1.14,y),oak,Y*s)
   for k in (-1.14,1.14):m.quad(q(x,k),q(z,k),q(z,k,-.14),q(x,k,-.14),oak,u*k)
  m.quad(q(e,-1.14),q(e,1.14),q(e,1.14,-.14),q(e,-1.14,-.14),oak,d)
  return
 cuts=sorted(set([j/count for j in range(count+1)]+[j/6 for j in range(7)]+[j/80 for j in [1,2,3,4,5,75,76,77,78,79]]))
 for t0,t1 in zip(cuts,cuts[1:]):
  x=a+t0*(e-a);z=a+t1*(e-a)
  j=int((t0+t1)*count*.5)
  c=['cb8b58','ad663a','c18354','c77b45','bc7950','da9568','a9684b'][j%7]
  m.quad(q(x,-1.14,.022),q(x,1.14,.022),q(z,1.14,.022),q(z,-1.14,.022),c,Y)
  m.quad(q(x,-1.14,-.14),q(x,1.14,-.14),q(z,1.14,-.14),q(z,-1.14,-.14),chest,Y*-1)
  for s in [-1,1]:
   k=s*1.14
   m.quad(q(x,k,-.14),q(x,k,.022),q(z,k,.022),q(z,k,-.14),oak,u*s)
   for ka,kb,tint in [(.944,1.059,red if int(3*(t0+t1))%2==0 else white),(1.062,1.14,sea)]:
    m.quad(q(x,s*ka,.028),q(x,s*kb,.028),q(z,s*kb,.028),q(z,s*ka,.028),tint,Y)
  if not far and abs(t0*count-round(t0*count))<1e-6:
   m.quad(q(x,-.94,.024),q(x,.94,.024),q(x+.009,.94,.024),q(x+.009,-.94,.024),chest,Y)
  if not far and abs(t0*count-round(t0*count))<1e-6 and j%2==0:
   m.bar(q(x+.05,-.86,.031),q(x+.05,.86,.031),.044,.026,brass if j%4 else 'a0c3b3')
 m.quad(q(e,-1.14,-.14),q(e,1.14,-.14),q(e,1.14,.022),q(e,-1.14,.022),brass,d)
 # The stringers follow the new camber, with no battens in the collider.
 for s in [-1,1]:
  k=.931*s
  for x,z in [(cross(n,k,0),a),(a,a+.42),(a+.42,e-.42),(e-.42,e)]:
   m.bar(q(x,k,-.169),q(z,k,-.169),.135,.143,black)
  for x in [mount(n)+6.8,mount(n)+10.55]:
   pt0=q(x,s*1.089,-.35)
   for j in range(4):
    p=pt0-Y*j*.18
    m.rod(p-Y*.178,p,.125,white if j%2 else red,8)
   m.rod(pt0-Y*.83,pt0-Y*.713,.132,brass,8)
 for x in [mount(n)+j for j in [0,3.4,6.8,10.55]]:
  for s in (-1,1):
   m.bar(q(x,s*1.089,-.97),q(x,0,-.178),.118,.115,'9f633d')
   if x==mount(n):
    a0=q(x,1.089*s,-.11)
    m.rod(a0,a0+Y*.248,.164,black,10)
    m.rod(a0+Y*.141,a0+Y*.175,.181,brass,10)
 for j in range(2):
  x=e-.16-j*.15
  m.bar(q(x,-.83,.032),q(x,.83,.032),.068,.022,white)
def wings(m,n,phys,far):
 # Extra turning room where the diagonal shortcut would graze the water.
 if n not in [221,224,230,248]:return
 o,d,u=axes(n)
 for s in (-1,1):
  def point(t,l,y):
   k=s*(1.14+t*1.55)
   x=edge(n,k)[0]
   return flat(o)+d*(x+l*(.83+.22*sin(t*pi)))+u*k+Y*(height(n)+y)
  y0=0 if phys else .022
  for j in range(7):
   a=j/7;b=(j+1)/7
   for y,normal,color in [(y0,Y,'ba7148'if j%2 else 'cd854e'),(-.15,Y*-1,chest)]:
    m.quad(point(a,0,y),point(a,1,y),point(b,1,y),point(b,0,y),color,normal)
   m.quad(point(a,1,y0),point(b,1,y0),point(b,1,-.15),point(a,1,-.15),sea,d)
   if not phys:
    m.bar(point(a,1,.015),point(b,1,.015),.077,.083,sea)
    if not far:
     q=point((a+b)/2,.87,.023)
     m.rod(q-Y*.006,q+Y*.011,.031,brass,8)
     m.bar(point(a,.04,.022),point(a,.96,.022),.01,.004,chest)
  m.quad(point(1,0,y0),point(1,1,y0),point(1,1,-.15),point(1,0,-.15),chest,u*s)
  if not phys:
   m.bar(point(1,0,.015),point(1,1,.015),.077,.083,sea)
   for t in [.26,.78]:m.bar(point(t,-.44,-.32),point(t,.895,-.18),.133,.15,chest)
   a=point(.94,.93,.02)
   m.rod(a-Y*.22,a+Y*.64,.066,sea)
   m.rod(a+Y*.62,a+Y*.71,.082,brass)
   m.rod(a+Y*.71,a+Y*.82,.071,white)
   m.rod(a+Y*.82,a+Y*.848,.08,brass)
  else:
   a=point(.94,.93,.02)
   m.rod(a-Y*.14,a+Y*.812,.069,sea,6)
def build(n):
 for i in range(n,n+3):
  m=Body();hardware(m,n,i)
  shoulder(m,n,i==n+1,i==n+2)
  ramp(m,n,i==n+1,i==n+2)
  wings(m,n,i==n+1,i==n+2)
  m.save(i)
if __name__=='__main__':
 for n in ids:build(n)
