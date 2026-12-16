from routes import *
from board import toe
def slip_h(n,x):
 o,d,u=approach(n)
 if x<=2.8:return o[1]
 return o[1]-(o[1]+2.931)*ease(x-2.8,10.6,.38)
def returnfit(n):
 o,d,u=approach(n)
 for id in range(slips[n],slips[n]+3):
  m=Body();v,t=raw(id)
  collision=id==slips[n]+1
  feet=[]
  for sign in [-1,1]:
   for s in [0,3.4,6.8,10.55]:
    old=1.61+s
    y=-3.9 if not s else o[1]+.082-(o[1]+3.013)*s/10.6-2.72
    q=o+u*(sign*1.089)+d*(old+1.19)
    feet.append((old,sign*1.089,y,toe(q)))
  def convert(p):
   a=V(*p[:3])
   x=(a-o).dot(d)
   along=1.22+(x+.58)*(1.58/2.19)if x<1.61 else x+1.19
   h=o[1]+.082-.063*max(0,1-(x+.58)/1.21)-(o[1]+3.013)/10.6*max(x-1.61,0)
   y=slip_h(n,along)-h
   for station,lateral,level,bottom in feet:
    if abs(a[1]-level)<.001 and abs(x-station)<.16 and abs((a-o).dot(u)-lateral)<.16:
     y=bottom-a[1]
   return (*(a+d*(along-x)+Y*y),*p[3:])
  m.v=[convert(p)for p in v];m.t=t
  if id==slips[n]:
   # Stripe blocks formerly spanned the easing arc in a single chord.
   def stripe(tri):
    if v[tri[0]][6].hex()[:6]not in ('ffefd2','c83b24'):return False
    return all(.94<abs((atv(v,j)-o).dot(u))<1.07 and 1.58<(atv(v,j)-o).dot(d)<12.21 and v[j][1]<o[1]+.35 for j in tri)
   m.t=[tri for tri in t if not stripe(tri)]
   assert len(t)-len(m.t)==124
   def point(s,b):return o+d*s+u*(b*1.01)+Y*(slip_h(n,s)+.008-o[1])
   for b in [-1,1]:
    for j in range(6):
     a=2.8+j*1.76
     cuts=[a,a+1.76]
     if not j:cuts[1:1]=[a+.095*i for i in (1,2,3,4)]
     if j==5:cuts[1:1]=[13.02+.085*i for i in range(4)]
     for g,h in zip(cuts,cuts[1:]):
      m.bar(point(g+.001,b),point(h-.001,b),.094,.045,'ffefd2'if j%2 else 'c83b24')
  if not collision:
   # Repeat the colour of the surface uprights below the low-water end.
   for sign in [-1,1]:
    for s in [9.6,13.35]:
     x=o+d*s+u*(sign*1.089)
     bottom=slip_h(n,s)-.29
     for j,c in enumerate(['ffefd2','c83b24','ffefd2','c83b24']):
      p=V(x[0],bottom-.175*j,x[2])
      m.rod(p-Y*.174,p,.116,c,8)
     p=V(x[0],bottom-.75,x[2])
     m.rod(p-Y*.126,p+Y*.051,.137,gold,8)
     if id==slips[n]:
      # Small mussel rosettes cling directly to the shaded side of each sleeve.
      for j in range(17):
       a=j*2.4+sign;nrm=u*math.cos(a)+d*math.sin(a)
       q=p-Y*(.148+j*.023)+nrm*.084
       axis=(Y*.75+nrm).unit()
       stage=axis.cross(d if abs(axis.dot(d))<.85 else Y).unit()
       wide=axis.cross(stage)
       tip=q+axis*(.082+.026*math.sin(a*5))
       loop=[q+axis*.03+stage*(math.cos(k*math.pi/3)*.048)+wide*(math.sin(k*math.pi/3)*.028)for k in range(6)]
       for k in range(6):
        m.face([q,loop[k],loop[k-1]],'242f44')
        m.face([tip,loop[k-1],loop[k]],['3e5068','606387','7388a6','405575','728795','293349'][k])
  if collision:
   # Keep the striped piles and the two deep posts at each station.
   m.t=m.t[12:]
   def point(x,k):
    return V(o[0],slip_h(n,x),o[2])+d*x+u*(k*1.14)
   ss=[1.22]+[2.8+j*.038 for j in range(11)]+[3.18+9.84*j/36 for j in range(1,37)]+[13.02+j*.038 for j in range(1,11)]
   for a,b in zip(ss,ss[1:]):
    for h,sgn in [(0,1),(-.135,-1)]:
     m.quad(*[point(q,k)+Y*h for q,k in [(a,-1),(a,1),(b,1),(b,-1)]],oak,Y*sgn)
  m.save(id)
def casing():
 # The existing linen bridge spanned from the middle of the walk onto a raised deck.
 # Retain the equipment and replace the three bars and their overlay with a drain.
 for i,(start,count) in zip([29,30,31],[(4162,180),(426,6),(1678,180)]):
  m=Body();v,t=raw(i)
  for tri in t[start:start+count]:
   for j in tri:
    q=V(*v[j][:3])-loom
    assert abs(q.dot(side))<2.44 and .22<q.dot(dx)<2.04 and abs(q[1])<.25,(i,q)
  # Recess the round tops of the piling row directly under the entrance.
  for j,r in enumerate(v):
   offset=atv(v,j)-loom
   if abs(offset.dot(side))<.28 and abs(offset.dot(dx)-2)<.27:
    if abs(r[1]-.58)<.001:v[j]=(r[0],.52,r[2],*r[3:])
    elif r[6].hex()=='a96936ff'and .55<r[1]<.66:v[j]=(r[0],r[1]-.116,r[2],*r[3:])
  m.v=v;m.t=t[:start]+t[start+count:]
  p=loom+dx*1.3975
  if i==30:m.box(p-Y*.07,side*2.43,Y*.07,dx*.1775,iron)
  else:
   m.box(p-Y*.078,side*2.43,Y*.066,dx*.176,iron)
   for k in [-1,1]:
    m.box(p+dx*(.146*k)-Y*.003,side*2.43,Y*.013,dx*.029,gold)
   for j in range(-29,30):
    q=p+side*(j*.082)
    m.box(q-Y*.003,side*.029,Y*.011,dx*.116,teal if j%4 else gold)
  m.save(i)
def kerbs():
 # Match the gold timber edges by colour and centroid using the visible twin
 # where the collision stream has no vertex colours.
 for i in (75,76,77,80,81,82):
  m=Body();v,t=raw(i)
  if i==76:
   v,t=raw(75)
   assert t==raw(76)[1]
  def remove(pts):
   x,y,z=[sum(p[k]for p in pts)/3 for k in range(3)]
   if pts[0][6].hex()[:6]!=gold:return False
   if i<80:return 97.81<x<101.735 and z>45
   high=z>85+(x-146)*.36
   return (141.62<x<147.5)if high else (144.57<x<148.49)
  m.v=v;m.t=[tri for tri in t if not remove([v[j]for j in tri])]
  print('kerb',i,len(t)-len(m.t))
  m.save(i)
if __name__=='__main__':
 for i in slips:returnfit(i)
 casing();kerbs()
