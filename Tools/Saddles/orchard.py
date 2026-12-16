import piers as b
from piers import *

def first():
 origin=V(71,-10,-7)
 bay(4,origin)
 foot=plant(4,origin,4.3)
 seq=[(foot,3.88,'284147'),(foot+Y*2.8,2.4,'31575b'),(mix(foot,origin,.72),1.49,'416569'),(origin,1.63,'4e8a7d'),(origin+Y*.96,2.23,'87a99b'),(origin+Y*1.39,2.09,'dbac79'),(origin+Y*1.68,1.37,'f2dab5')]
 form(b.art,42,X,seq,.07)
 form(b.col,14,X,seq)
 for j,g in enumerate(clusters(4,lambda q:q[1]<-.73)):
  a=V(*min(g,key=lambda q:dist(centre(g),q)+2*(q[1]+1.31)))
  joint(4,a,1)
  u=flat(a-origin).unit();s=Y.cross(u)
  # Wrap the three horns around a central bowl. Ribs run up each horn,
  # becoming the pale flanges that meet the uneven foot of the valve.
  def path(t):
   bend=sin(t*pi)
   p=mix(origin+u*1.06-Y*1.16,a+Y*.16,t)+u*(1.27*bend)+s*(.71*bend)
   w=.68+.49*(1-t)**3+.59*t**5
   return p,w
  tones=['416768','508478','668b80','719f8b','89afa2','b5c7b2','cfc6ac','d6ba9a','f6dcb3','f9edde']
  rows=[(*path(i/9),c)for i,c in enumerate(tones)]
  form(b.art,24,u,rows,.05,1.32)
  form(b.col,10,u,[rows[i]for i in [0,2,4,6,8,9]],.03,1.32)
  for k in [-1,0,1]:
   v=u*cos(k*1.1)+s*(sin(k*1.1)*1.32)
   form(b.art,8,u,[(p+v*w,w*(.1 if k else .14),c)for (p,w,_),c in zip(rows,['416768','4c7773','649786','95ae92','9ebba6','cfcbad','d7bc97','dbb77b','fcdeb5','ffefcf'])])
 # A juvenile valve cradled in sparse gill fans.
 core=origin+Y*2.44
 for j in range(11):
  u=horizontal(j*tau/11)
  h=.36+.44*sin(j*2.3)
  v=Y.cross(u)
  petal=[]
  for k,c in enumerate(['894447','a5464a','bc5354','ce5e50','de7c57','ef9b61','ffcc7a','ffe7b2']):
   t=k/7
   q=core+Y*(-.89+t*(h+.89))+u*(.84+.32*sin(t*2.46)+t**6*.27)+v*(.29*t**2)
   petal.append((q,.012+.132*(sin(t*pi)**.72),c))
  form(b.art,12,u,petal,0,2.4)
  form(b.art,7,u,[(q+u*r,r*.23,'ffbc6b')for q,r,c in petal])
 pearl=[(core+Y*(.84*sin(k*pi/12)),max(.018,.79*cos(k*pi/12)),['745759','ad6560','de8b67','eda976','f6bf84','fad794','fff2c6','fff2d8','fffaf3','fbf3f9','f1d9e3','dfafb5','aa737a'][k+6])for k in range(-6,7)]
 form(b.art,24,Z,pearl)
 form(b.col,10,Z,[(p,r*1.62,c)for p,r,c in pearl[::2]])
 for i,x,y,r in [(3,64,-3.6,1.24),(2,79,-1.5,1.05)]:
  p=V(x,y,3);joint(i,p,r)
  a=plant(i,p,2*r)
  seq=[(a,1.87*r,'314851'),(a+Y*2.4,r,'395358'),(p-Y*4.2,.73*r,'41716b'),(p-Y*1.59,.88*r,'54776e'),(p-Y*.98,r*1.23,'8b6c55'),(p-Y*.79,r*1.24,'e1af61'),(p-Y*.56,r*1.18,'975f39'),(p+Y*.17,r*1.1,'446460')]
  form(b.art,24,X,seq,.052)
  form(b.col,12,X,seq)
  for j in range(8):
   u=horizontal(tau*j/8)
   rod(b.art,p-Y*3.27+u*.68*r,p-Y+u*r*1.1,.128,'957450',7,.182,'efc990')
  collar(p-Y*3,r*.92,.12,'685c47',20)
 piles=sorted([centre(g)for g in clusters(14,lambda p:p[1]<-2.99)],key=lambda v:-v[2])
 for a,c in zip(piles[::2],piles[1::2]):
  p=mix(a,c,.5)-Y*2.84
  toe=plant(14,p,.79)
  rail(toe,p+Y*.34,.57,'294349',.286,'557462',10)
  for q in [a,c]:
   joint(14,q,.134)
   rail(p,mix(p,q,.81),.207,'405b59',.151,'ab7847')
   rail(mix(p,q,.78),q+Y*.091,.183,'845632',.222,'b98355')
   collar(q-Y*.17,.248,.061,'50655b')
  for h in [-.31,-.09]:collar(p+Y*h,.386,.06,'daa55a')
  collar(p-Y*.2,.365,.11,'754b39')

if __name__=='__main__':
 run()
 first()
 save()
