from routes import *
from math import sin,cos,pi
bed=[tuple(map(float,row.split())) for row in (root/'Seabed.tsv').read_text(encoding='utf-8-sig').splitlines()]
def toe(p):
 return min(j[1]for j in sorted(((x-p[0])**2+(z-p[2])**2,y)for x,z,y in bed)[:4])-.75
wood=['b97949','c38351','c48854','b2784d','d39259','cd8852','be7b4a']
deep='153439';copper='af582e';light='eab767';blue='146c72';brass='da9546'
def fan(m,p,u,d,far):
 # Enamel tile tilted towards an arriving visitor. Shell ribs point to the baths.
 n=Y*.8-d*.6
 d=d*.8+Y*.6
 def disk(q,r,a,b,c,k=20):m.rod(q+n*a,q+n*b,r,c,k if not far else max(k//2,6))
 disk(p,.349,-.084,-.012,iron,32)
 disk(p,.358,-.035,-.004,brass,32)
 disk(p,.331,-.01,.002,deep,32)
 disk(p,.275,.001,.004,blue,24)
 q=p-d*.129+n*.008
 for i in range(-4,5):
  t=i*.253
  def point(angle,r):return q+(d*cos(angle)+u*sin(angle))*r
  r=.353-.0085*i*i
  m.face([point(t-.109,.025),point(t+.109,.025),point(t+.109,r-.018),point(t,r),point(t-.109,r-.018)],milk if i%2==0 else light,n)
 disk(q,.045,.002,.009,gold,10)
 if not far:
  for i in range(12):
   t=i*pi/6
   disk(p+(u*sin(t)+d*cos(t))*.302,.012,.001,.008,brass,6)
  for i in [-1,1]:
   a=q-d*.075+u*(i*.06)
   m.quad(a+d*.032,a+u*.036,a-d*.032,a-u*.036,light,n)
def board(num):
 seq=lines[num]
 end=len(seq)-1;k=points(num)[1]
 def nearest(f):return min(range(end+1),key=lambda j:abs(seq[j][2]-f))
 # Force supports on either side of the swimming pier and workshop opening.
 breaks={2,end-2,nearest(k),nearest(k+1)}
 if num==23:
  breaks.update([nearest(8.145),nearest(8.855)])
 fixed=sorted(breaks)
 for a,b in zip(fixed,fixed[1:]):
  if (b-a)<21:continue
  n=round((b-a)/10)
  breaks.update(round(a+(b-a)*i/n)for i in range(1,n))
 B=sorted(breaks)
 def gap(j,s):
  q=seq[j][2]
  if k<q<k+1 and s==(1 if num==20 else -1):return True
  return num==23 and s==-1 and 8.14<q<8.86
 def at(j,s,far=False):
  p=section(num,j,s,far)
  delta=dist(seq[j][0],wharf(num,0))
  return p+Y*((.022+(.004*s if num==17 else 0))*(1-smooth(delta/1.4)))
 c=Body()
 for far in [False,True]:
  m=Body()
  indices=list(range(end+1))if not far else sorted(set(list(range(0,end,3))+B+[0,1,end-1,end]))
  for j,h in zip(indices,indices[1:]):
   # Split the thresholds so the end of every board follows the arc or the cambers.
   cuts=[-1,1]
   if j==0 or h==end:
    isbath=(num==17)==(h==end)
    if isbath:
     cuts=[-1,0,1] if far else [-1,-7.52*sin(pi/32)/1.22,0,7.52*sin(pi/32)/1.22,1]
    elif num==23:cuts=[-1,(144.7-north[1][0])/1.27,1]
    else:cuts=[-1,0,1]
   for i,f in zip(cuts,cuts[1:]):
    a,b,r,l=[at(x,t,far)for x,t in [(j,i),(j,f),(h,f),(h,i)]]
    thick=Y*.148
    if not far:
     ca,cb,cr,cl=[section(num,x,t)for x,t in [(j,i),(j,f),(h,f),(h,i)]]
     c.quad(ca,cb,cr,cl,deep,Y);c.quad(ca-thick,cb-thick,cr-thick,cl-thick,iron,Y*-1)
    # Timber planks with a darker bevel on the exposed arris.
    col=wood[(j*13+j//7)%7] if j!=0 and h!=end else '935130'
    if far:m.quad(a,b,r,l,col,Y)
    else:
     g=blend(r,b,.043);f0=blend(l,a,.043)
     m.quad(a,b,g,f0,col,Y)
     m.quad(f0,g,r-Y*.006,l-Y*.006,'975632',Y)
     m.quad(l-Y*.006,r-Y*.006,r,l,chest,(a-l))
     m.quad(a-thick,b-thick,r-thick,l-thick,chest,Y*-1)
   for s in [-1,1]:
    p=at(j,s,far);q=at(h,s,far);out=seq[j][1]*s
    m.quad(p,q,q-thick,p-thick,chest,out)
    if not far:
     cp,cq=section(num,j,s),section(num,h,s)
     c.quad(cp,cq,cq-thick,cp-thick,iron,out)
     if j%2==0:
      for w in [.14,.226]:
       x=blend(p,q,.48)-out*(w/1.22)
       m.rod(x-Y*.01,x+Y*.004,.017,deep,5)
    m.bar(p-Y*.189,q-Y*.189,.123,.167,deep)
    if not gap((h+j)//2,s) and j>=2 and h<=end-2:
     m.bar(p+Y*.003,q+Y*.003,.061,.039,'9c6039')
  for j in B:
   mid=seq[j][0];right=seq[j][1].unit()
   m.bar(mid-right*1.33-Y*.29,mid+right*1.33-Y*.29,.183,.186,oak)
   for s in (-1,1):
    a=at(j,s)
    # Keep a clear swim channel from the east mouth under the slung deck.
    hanging=num==20 and 119.2<a[0]<123.6
    q=a+Z*1.62 if hanging and s<0 else a
    if hanging and s>0:q=a-Z*1.2
    if dist(q,a)>.04:m.bar(a-Y*.31,q-Y*.31,.16,.22,teal)
    foot=V(q[0],toe(q),q[2])
    m.rod(foot,q-Y*.15,.128,deep,6 if far else 9)
    if not far:c.rod(foot,q-Y*.15,.123,deep,6)
    if not far:
     m.rod(q-Y*.83,q-Y*.69,.146,teal,8)
     m.rod(q-Y*.70,q-Y*.676,.148,brass,8)
     m.bar(q-Y*1.01,a-right*(s*.54)-Y*.24,.094,.108,oak)
    if gap(j,s):continue
    m.rod(a-Y*.255,a+Y*.92,.082,deep,6 if far else 9)
    m.rod(a+Y*.79,a+Y*.863,.101,brass,7)
    if not far:
     for lo,hi,r,col in [(.08,.19,.099,teal),(.22,.25,.092,copper),(.705,.745,.095,milk)]:
      m.rod(a+Y*lo,a+Y*hi,r,col,8)
     c.rod(a-Y*.14,a+Y*.9,.08,deep,6)
  for j,h in zip(B,B[1:]):
   for s in [-1,1]:
    if gap((j+h)//2,s):continue
    a=at(j,s)+Y*.785;b=at(h,s)+Y*.785
    if not far:
     # A taut waist rope follows each bay and yields a little under its own weight.
     pp=a
     for l in range(1,5):
      t=l/4;qq=blend(a,b,t)-Y*(.46*t*(1-t))
      m.bar(pp,qq,.047,.048,'e4c991');pp=qq
     if j%3==0:
      for a0,b0 in [(a,b),(b,a)]:
       m.rod(a0-Y*.035,blend(a0,b0,.079)-Y*.048,.041,copper,7)
    else:m.bar(a,b,.053,.056,'daba94')
  # Enamel fan at the entrance end. Set it on the deck tangent, clear of the camber.
  j=7 if num==17 else end-7
  d=front(seq[j+1][0]-seq[j-1][0])*(1 if num==17 else -1)
  u=Y.cross(d)
  inner=at(j,1)
  # Carry the plaque above the rope with a post on the outer stringer.
  post=inner+seq[j][1]*.076
  p=post+Y*1.237
  m.rod(post-Y*.212,p-Y*.062,.069,teal,8)
  m.rod(p-Y*.292,p-Y*.171,.089,brass,8)
  m.rod(p-Y*.202,p-Y*.08,.106,deep,8)
  m.bar(inner-Y*.179,post-Y*.179,.14,.126,deep)
  fan(m,p,u,d,far)
  m.save(num+2*int(far))
 c.save(num+1)
if __name__=='__main__':
 for num in slips:board(num)
