"""Rail equipment, birdlife and instruments along uncovered walks."""
from pathlib import Path
import numpy as np,math,re,csv,sys,collections
sys.path.insert(0,'Tools/UpperVisit')
import watch as w
from watch import x,y,z,V,site,box,rod,arc,loft,stem,face,pi,cos,sin,clay,gold,rust,chalk,blue,green,oak,ink,dark
here=Path('Tools/Visit')
out=here/'Output'
verm='DD462D';teal='1D8B84';coal='152431';bone='FFEAAE';aqua='6BCACC';white='FFF8EB'
def disc(q,axis,r,l,c,n=10):rod(q-axis*l/2,q+axis*l/2,r,c,n)
def sphere(p,a,b,h,c,n=8):
 # a,b,h are three semiaxes
 rings=[]
 for lat in (-1.28,-.67,0,.67,1.28):
  rings.append([p+x*a*cos(k*2*pi/n)*cos(lat)+z*b*sin(k*2*pi/n)*cos(lat)+y*h*sin(lat) for k in range(n)])
 face(c,*rings[0]);face(c,*rings[-1][::-1])
 for u,v in zip(rings,rings[1:]):
  for j in range(n):face(c,u[j-1],v[j-1],v[j],u[j])
def arm(q,s,paint):
 # Two through bolts sit above the slab edge, entirely outside the walk.
 box(-z*.177+y*.034,.292,.094,.499,ink)
 for i in [-1,1]:
  stem(x*i*.105-z*.05+y*.074,.028,.026,gold,6)
  rod(x*i*.098+y*.035-z*.28,x*i*.045-z*.475+y*.29,.023,paint)
 rod(V(0,.04,-.351),q-y*.027,.062,ink,8)
 rod(V(0,.081,-.362),V(0,.254,-.405),.072,paint,9)
 disc(q-y*.042,y,.109,.066,paint)
 disc(q-y*.007,y,.087,.026,gold)
def ring(q,s,c):
 p=q+y*.245+z*.149
 box(q+y*.216,.091,.516,.108,ink)
 for sg in (-1,1):
  rod(q+y*.056,q+x*.225*sg-z*.01-y*.014,.024,ink)
  rod(q+x*.225*sg-z*.01-y*.014,q+x*.225*sg+z*.187-y*.033,.022,gold)
  stem(q+x*.225*sg+z*.187-y*.039,.11,.024,gold)
 for i in range(4):
  a=i*90
  arc(p,x,y,.32,.074,verm,a+12,a+78,7)
  arc(p,x,y,.32,.074,white,a+78,a+102,3)
  t=pi/4+i*pi/2
  rod(p+.37*(cos(t)*x+sin(t)*y),p+.421*(cos(t)*x+sin(t)*y),.017,chalk)
 arc(p,x,y,.415,.012,bone,n=24)
 for j in range(4):arc(q-x*.332-y*(.078+.012*j)+z*(.016*j),x,y,.089+.002*j,.006,oak,n=10)
 rod(q-x*.345,q+x*.02,.019,ink)
def bell(q,s,c):
 stem(q,.764,.044,ink);rod(q+y*.745-x*.31,q+y*.745+x*.31,.043,c)
 for i in [-1,1]:
  rod(q+y*.698,q+y*.738+x*i*.235,.017,gold)
  p=q+x*.193*i+y*.695;d=.093+(i+1)*.029
  stem(p-y*.048,.103,.019,ink)
  loft(p,p-y*.075,.027,.082,clay)
  loft(p-y*.072,p-y*(.11+d*.76),.078,d,gold,12)
  disc(p-y*(.109+d*.76),y,d+.012,.024,clay)
  disc(p-y*(.12+d*.76),y,d*.94,.011,dark)
  stem(p-y*.354,.17,.009,coal);sphere(p-y*(.14+d*.83),.029,.029,.04,ink)
  rod(p-y*.352,p-y*.421+x*.047*i,.009,c)
  arc(p-y*.458+x*.047*i,x,y,.041,.011,c,n=9)
def scope(q,s,c):
 stem(q,.122,.058,ink);p=q+y*.189
 for sign in [-1,1]:
  u=p+x*sign*.148
  rod(q+x*.04*sign,u,.027,c,7)
  disc(u,x,.066,.046,gold)
 disc(p,x,.024,.385,ink)
 for sign in [-1,1]:
  axis=(z+y*.18)*.98418
  u=p+x*sign*.086+y*.081
  rod(u-axis*.223,u+axis*.195,.061,c,10)
  for d,r,m in [(-.218,.082,gold),(-.257,.069,aqua),(.09,.069,brass),(.198,.042,ink),(.218,.036,aqua)]:
   disc(u+axis*d,axis,r,.038,m)
  rod(p+sign*x*.099,u,.021,coal)
 arc(p+x*.235,x*0+z,y,.102,.016,clay,n=12)
 disc(p+x*.209,x,.022,.114,ink)
 for a in [z,y]:rod(p+x*.235-a*.098,p+x*.235+a*.098,.009,clay)
def nests(q,s,c):
 loft(q,q+y*.111,.12,.297,oak,13)
 disc(q+y*.108,y,.295,.024,dark,14)
 for j in range(3):arc(q+y*(.125+j*.028),x,z,.268-j*.007,.019,[clay,oak,gold][j],n=13)
 for i in [-1,0,1]:
  a=q+x*(.103*i)+z*(.083 if i else -.062)+y*.171
  sphere(a,.043,.047,.067,white if i else aqua)
 bird=q+y*.235-z*.15
 for d in [-.037,.037]:
  rod(bird+z*d-y*.045,bird+z*d+y*.117,.011,clay)
  rod(bird+z*d-y*.05,bird+z*d-y*.06+x*.065*s,.012,gold)
 b=bird+y*.153
 sphere(b,.213,.101,.103,white,10)
 for sign in [-1,1]:
  loft(b+x*.08*s+z*.065*sign,b-x*.264*s+z*.083*sign+y*.042,.074,.019,'879FA9')
  loft(b-x*.223*s+z*.083*sign+y*.036,b-x*.31*s+z*.073*sign+y*.047,.031,.004,ink)
 neck=b+x*s*.127
 rod(neck,neck+y*.133+x*s*.031,.047,white)
 h=neck+y*.141+x*.035*s
 sphere(h,.072,.063,.068,white)
 loft(h+x*.056*s,h+x*.194*s-y*.014,.025,.004,gold)
 for a in [-1,1]:sphere(h+x*s*.023+z*.058*a+y*.011,.011,.007,.011,ink,6)
def rain(q,s,c):
 # Water enters the funnel and collects in a blue graduated tube. Tap goes over the edge.
 disc(q+y*.057,y,.154,.12,c,12)
 disc(q+y*.278,y,.106,.36,aqua,12)
 level=q+y*(.24+s*.083)
 disc(level,y,.113,.024,blue,12)
 for j in range(6):
  box(q+y*(.143+.05*j)+z*.107,.103 if j%2==0 else .056,.009,.013,ink)
 disc(q+y*.468,y,.126,.058,gold)
 u=q+y*.5
 loft(u,u+y*.218,.081,.294,c,14);arc(u+y*.217,x,z,.291,.017,gold,n=14)
 disc(u+y*.218,y,.28,.01,ink,14);disc(u+y*.224,y,.097,.012,blue)
 rod(q+y*.064+x*.13,q+y*.064+x*.272,.024,clay)
 stem(q+x*.269-y*.082,.161,.028,oak)
 stem(q+x*.206+y*.071,.077,.013,ink);disc(q+x*.206+y*.149,z,.013,.11,verm)
def reels(q,s,c):
 p=q+y*.243
 for sign in [-1,1]:
  rod(q+sign*x*.084,p+sign*x*.213,.044,ink)
  disc(p+sign*x*.171,x,.233,.032,c,14)
  disc(p+sign*x*.194,x,.069,.037,gold,8)
 disc(p,x,.036,.561,ink)
 disc(p,x,.159,.316,oak)
 for j in range(10):arc(p+x*(.0295*j-.133),y,z,.156,.014,chalk,n=12)
 a=p+x*.272*s
 rod(a,a+y*.198,.022,clay)
 disc(a+y*.202+x*.08*s,x,.024,.182,gold)
 rod(p-y*.046-z*.151,p-y*.69-z*.218,.012,chalk)
 r=p-y*.705-z*.218
 loft(r,r-y*.126,.04,.093,ink);loft(r-y*.121,r-y*.263,.096,.018,clay)
def chimes(q,s,c):
 box(q+y*.024,.722,.066,.14,c)
 for j in range(-3,4):
  h=.487+j*s*.062
  a=q+x*.096*j
  stem(a+y*.052,h,.033,brass,9);disc(a+y*(.048+h),y,.041,.036,c)
  disc(a+y*(.068+h),y,.027,.009,ink)
  box(a+y*.113+z*.032,.039,.045,.006,ink)
 box(q+y*.174-z*.028,.669,.03,.023,oak)
def trap(q,s,c):
 # Crown of a suspended lantern net with a narrowing entrance.
 p=q+y*.586;stem(q,.67,.036,c)
 rod(p-x*.308,p+x*.308,.021,gold)
 for i in [-1,1]:
  a=p+x*i*.231; rod(a,a-y*.198+z*.185,.01,bone)
  rod(a,a-y*.198-z*.191,.01,bone)
 for j in range(3):
  a=p-y*(.189+.239*j);r=.302-j*.083
  arc(a,x,z,r,.019,c,n=14)
  if j:
   for i in range(12):
    d=pi*i/6
    rod(a+r*(x*cos(d)+z*sin(d)),a+y*.239+(r+.083)*(x*cos(d+.259)+z*sin(d+.259)),.007,bone)
 disc(p-y*.672,y,.136,.041,oak)
brass='BD7940'
themes={
 ring:'Lifebuoy with four grips and a coiled throw line',bell:'Two cast bells with pull cords and visible clappers',
 scope:'Paired telescope barrels with an elevation wheel',nests:'Three eggs under a nesting tern with folded wingtips',
 rain:'Rain collector with level marks, valve and tap',reels:'Hand crank with a sounding lead over the drop',
 chimes:'Seven tuned pipes arranged by pitch',trap:'Three-tier shell nursery hanging by four lines'}
def expect(name):
 if re.search('Voice|eleven voices|bell|reed|organ|gill',name,re.I):return [bell,chimes,scope]
 if re.search('Soil|Rain|dew line|Wick|Borrowed|seed|Basin|plume',name,re.I):return [rain,nests,scope,reels]
 if re.search('Draft|Windward|Eye of|Moth|archive|Sling|bridge|Meridian',name,re.I):return [scope,reels,bell,nests]
 return [ring,trap,reels,nests]
def chosen():
 keys=collections.Counter();each=collections.Counter();used=collections.Counter()
 seen=[];rows=list(csv.reader(open(here.parent/'LinesLife'/'Clear.tsv',encoding='utf8'),delimiter='\t'))
 existing=np.array([[float(r[u]) for u in ['targetX','targetY','targetZ']] for r in csv.DictReader(open(here/'Sites.tsv',encoding='utf8'),delimiter='\t') if not r['group'].endswith('Life')])
 def pick(row):
  i,rail,path,px,py,pz,ax,az,fall,name=row
  group=path.split('/')[0]
  pt=V(float(px),float(py),float(pz));normal=V(float(ax),0,float(az))
  if re.search(r'truss|landing gate|walls?|header|junctions|draft sleeve|shaft|flywheel|throat|sails|piles|legs|supports|shutters|floor 0|facade|board surface apron',path,re.I):return
  if each[group]>=(13 if group in ('First Soil - Western beds','Windward','The high and low gates','The Walking Wood','The Undermarket') else 8):return
  if keys[name]>=2 or float(fall)<1.3:return
  if np.linalg.norm(existing-pt,axis=1).min()<5:return
  if seen and np.linalg.norm(np.array(seen)-pt,axis=1).min()<37:return
  seen.append(pt);keys[name]+=1;each[group]+=1
  mode=expect(path)
  seed=int(i)
  if pt[1]<5.0:mode=[ring,trap,nests,reels]
  a=seed%len(mode);mode=mode[a:]+mode[:a]
  method=min(mode,key=lambda f:used[group,f])
  used[group,method]+=1
  return method,pt,normal,path,name,seed,rail
 for row in sorted(rows,key=lambda r:(r[1],int(r[0])*7919%11743)):
  t=pick(row)
  if t:yield t
def forge(q,s,c):
 # Hammers are hung through the end board. A second tool has open jaws.
 box(q+y*.295,.584,.612,.059,ink)
 for i in [-1,1]:
  box(q+y*.294+x*i*.285,.032,.63,.074,c)
  box(q+y*(.3+.292*i),.559,.023,.07,oak)
 h=q-x*.132*s+z*.101
 stem(h+y*.047,.436,.024,oak)
 stem(h+y*.038,.152,.028,verm)
 disc(h+y*.46,x,.056,.186,'819398')
 disc(h+y*.46+x*.108*s,x,.05,.054,brass)
 for pos in [h,q+x*.117*s+z*.105]:
  for n in [-1,1]:
   p=pos+x*n*.049+y*.39
   rod(p-z*.085,p+z*.021,.009,gold)
   stem(p+z*.02,.038,.011,gold)
 h=q+x*.117*s+z*.105
 arc(h+y*.116,x,y,.044,.016,brass,n=9)
 stem(h+y*.145,.286,.024,brass)
 arc(h+y*.464,x,y,.062,.02,gold,132,408,12)
def sand(q,s,c):
 # A fire pail and an angled shovel.
 box(q+y*.029,.614,.057,.278,ink)
 p=q-x*.082*s+y*.053
 loft(p,p+y*.362,.117,.172,verm,14)
 disc(p+y*.313,y,.17,.041,white,14)
 disc(p+y*.354,y,.179,.027,dark,14)
 disc(p+y*.366,y,.15,.014,'D0AF6D',14)
 arc(p+y*.317,x,y,.182,.009,ink,0,180,14)
 disc(p+y*.498,x,.019,.127,oak)
 a=q+x*.197*s+y*.063
 box(a+y*.093,.123,.189,.025,clay)
 stem(a+y*.161,.435,.019,oak)
 arc(a+y*.641,x,y,.056,.013,gold,n=10)
 rod(a+y*.328-z*.074,a+y*.328-z*.019,.013,ink)
 rod(a+y*.329-z*.066,a+y*.214-z*.01,.009,ink)
 rod(a+y*.324-z*.074,q-z*.087+y*.054,.016,ink)
def gauge(q,s,c):
 a=q+y*.365
 stem(q,.27,.049,c)
 stem(q+y*.04,.046,.079,gold)
 disc(a,z,.235,.128,ink,16)
 disc(a+z*.071,z,.216,.028,brass,16)
 disc(a+z*.087,z,.197,.013,white,16)
 for j in range(-6,7):
  r=x*sin(j*.35)+y*cos(j*.35)
  rod(a+r*(.135 if j%3==0 else .151)+z*.095,a+r*.18+z*.095,.005,verm if j>3 else ink)
 u=x*s*.69+y*.72
 rod(a+z*.102-u*.04,a+z*.102+u*.165,.011,verm)
 disc(a+z*.108,z,.027,.052,ink)
 rod(q+y*.101,q+y*.101+x*.312,.023,brass)
 b=q+y*.101+x*.289
 rod(b,b+z*.106,.015,ink)
 arc(b+z*.119,x,y,.071,.012,verm,n=12)
 for r in [x,y]:rod(b+z*.118-r*.069,b+z*.118+r*.069,.008,c)
def planter(q,s,c):
 # Nursery pots with a stake, broad paired leaves and a flowering tip.
 box(q+y*.024,.715,.06,.211,oak)
 for j in [-1,0,1]:
  a=q+x*j*.233+y*.049
  loft(a,a+y*.17,.075,.107,clay,10)
  disc(a+y*.164,y,.115,.029,c)
  disc(a+y*.178,y,.098,.016,dark,10)
  h=.57+.117*j*s
  stem(a+y*.178,h-.18,.011,'3F624A')
  for k in range(4):
   d=(-1)**k
   r=a+y*(.209+(h-.255)*k*.25)
   loft(r,r+x*d*.101+y*.092+z*.05,.034,.003,green if k%2 else teal,5)
  b=a+y*h
  for k in range(6):
   d=x*cos(k*pi/3)+y*sin(k*pi/3)
   loft(b+d*.013,b+d*.076,.014,.029,verm if j==0 else gold,5)
  disc(b+z*.018,z,.029,.037,oak)
themes.update({forge:'Maintenance board with a mallet and an open jaw spanner',sand:'Sand pail and fire shovel',gauge:'Pressure gauge with isolation wheel',planter:'Three nursery pots at different stages of growth'})
def choose(j,method):
 if j in (3,8,14,25,30,64,70,71,77,92,114):return gauge
 if j in (2,16,27,33,40,44,48,58,65,88,96,107,116):return planter
 if j in (6,19,23,46,51,63,66,69,74,81,87,100,105,110,113,121,129):return forge
 if j in (13,20,61,72,78,79,80,84,91,99,120,128):return sand
 if j in (22,41,43,62,115,124):return scope
 return method

def run():
 for j,(method,pt,normal,path,name,k,rail) in enumerate(chosen()):
  col=[blue,verm,oak,'356389',rust,teal][(k+3*j)%6]
  method=choose(j+1,method)
  depth=.677
  h=1.057 if rail=='1' else .965
  if method in (rain,bell,chimes):h-=.022
  s=1 if k%2 else -1
  q=V(0,h,-depth)
  title='Line '+str(k)
  eye=V(.48*s,1.56,1.47)
  aim=q+y*(.16 if method in (reels,trap) else .26)
  site(title,name+' '+str(k),pt,eye,aim,themes[method],math.degrees(math.atan2(-normal[0],normal[2])))
  arm(q,s,col)
  method(q,s,col)
 w.output(here.parent/'LinesLife','Life.bin')
 print(collections.Counter(x.split('\t')[-1] for x in w.views))
if __name__=='__main__':run()

