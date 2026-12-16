from reef import *
def stair():
 g=clusters(194,lambda p:p[1]<-1.20 and p[6].hex()[:6]=='193c43')
 ps=[above(centre(a),bounds(a)[1][0])for a in g]
 for r in (ps[:6],ps[6:]):
  a=r[0];z=r[-1];d=(z-a).unit()
  pole(a-d*.22,z+d*.157,.096,'195059',8)
  for p in r:
   rod(b.art,p-d*.073,p+d*.073,.117,'c58f51',8)
   contacts.append((194,*p,.05))
  for j in [1,4]:
   p=r[j];s=1 if p[2]>75 else -1
   pole(p,V(p[0]+.53,p[1]+1.01,p[2]-s*.19),.065,'306c65')
  anchor=V(112.52,-4.02,76.83 if a[2]>75 else 73.15)
  pole(z,anchor,.088,'1c5855')
 for a,z in zip(ps[:6],ps[6:]):
  pole(a,z,.056,'705c4b')
def globe(q,r):
 for k in range(21):
  u=pi*(k+.12)/20.24
  colors=['633a3d','9e644d','d59268','fdbb81','ffdaa1','f2b38d','d29997','b796ac','9797bf','8cadd1','91cbd0','a4ddcf','cde6bc','f7e7bb','fff7da','e4eaff','f4dbed','fff4de','fffbdf','fff3dd','fffbea']
  poles=[];cs=[]
  for j in range(32):
   a=-tau*j/32
   n=horizontal(a)*sin(u)-Y*cos(u)
   t=max(0,min(20,round(k+1.4*sin(a*2+k*.28)*sin(u))))
   c=colors[t]
   if n.dot(V(.43,.74,.52).unit())>.982 or n.dot(V(-.55,.55,-.64).unit())>.995:c='ffefbf0a'
   poles.append(q+n*r);cs.append(c)
  ring=b.art.loop(poles,cs)
  if k:b.art.strip(last,ring)
  else:b.art.cap(ring[::-1])
  last=ring
 b.art.cap(last)
def chamber():
 p=V(108,-10.32,75);chunk(p)
 stair()
 q=ground(p,2.68,194)
 pole(q,p,2.66,'3c5058',23,2.48,'638181')
 rod(b.art,p-Y*.047,p+Y*.083,2.53,'ad8255',40)
 pole(p+Y*.076,p+Y*.173,2.49,'27646a',40,2.37,'174449')
 for j in range(32):
  d=horizontal(j*tau/32)
  a=p+d*2.23+Y*.176
  rod(b.art,a-Y*.012,a+Y*.035,.048 if j%4 else .073,'d69d50'if j%4 else 'ff96310e',7)
 def pt(t,f,k):
  a=math.exp(.136*t)
  r=a*(.285+.291*f)
  return p+horizontal(t+.2)*r+Y*(.304+.064*a+k)
 # Each vaulted chamber opens into the next turn of the spiral.
 for j in range(39):
  t0=j*.251;t1=t0+.246
  hue=['36878b','81c2a6','4d9a98','db9b6a','dfb582','95be9e','4c9091'][j%7]
  for ia,ib in [(t0,(t0+t1)/2),((t0+t1)/2,t1)]:
   edge=[(0,-.52),(.04,.016),(.15,-.013),(.70,.014),(.92,.064),(1,.082),(1,-.49)]
   for l,(a,h) in enumerate(edge):
    pair=b.art.loop([pt(t,a,h)for t in (ia,ib)],['675043','cd9452',hue,hue,'f1ca91','fff2c8','906853'][l])
    if l:b.art.t.extend([(last[0],last[1],pair[0]),(last[1],pair[1],pair[0])])
    last=pair
  for t in (t0,t1):
   cap=b.art.loop([pt(t,a,h)for a,h in edge],"b38046")
   b.art.cap(cap[::-1] if t==t0 else cap)
  rod(b.art,pt(t0,.015,.017),pt(t0,.99,.079),.022,'ffdb9d',6)
 rod(b.col,p+Y*.17,p+Y*.45,1.91,'245662',24)
 socket(p+Y*.49,.312,.32,'9e6e4c')
 socket(p+Y*.544,.36,.074,'e6c690')
 globe(p+Y*.777,.338)
 rod(b.col,p+Y*.399,p+Y*1.01,.31,'305462',10)
 for i in range(10):
  d=horizontal(i*tau/10)
  cluster(p+d*2.41-Y*(.15+.27*cos(i*1.74)),d,.21+.085*sin(i*1.4),i%3)
 for j in range(4):
  for s in [-1,1]:
   p=V(112.51,-5.71-j*.96,75+s*1.836)
   d=V(-.23,0,-s).unit()
   cluster(p+d*.24,d,.174+.062*cos(j*1.47),1 if j%2 else 0)
if __name__=='__main__':
 structure()
 reef()
 chamber()
 save()
