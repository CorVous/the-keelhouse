"""Two marsh feeding poses. Cross-sections follow the keel, folded primaries and throat."""
from menders import *
plumage='f4efda';sun='fff7dc';silk='d0ddda';shadow='a1bcbe';ochre='f7ac28';slate='2d4040';yellow='ffd459'
def bird(p,angle,hunt):
 forward=X*sin(angle)+Z*cos(angle)
 right=Y.cross(forward)
 def at(z,y,x=0):return p+Y*y+forward*z+right*x
 def form(rows,palette,n=12):
  # Swept elliptical rings, including the inside of the S.
  rings=[]
  for i,(z,y,x,w,h) in enumerate(rows):
   a=rows[max(i-1,0)];b=rows[min(i+1,len(rows)-1)]
   up=(Y*(b[0]-a[0])-forward*(b[1]-a[1])).unit()
   rings.append([at(z,y,x)+right*w*cos(t)+up*h*sin(t)for t in steps(n)])
  for i,(a,b)in enumerate(pairwise(rings)):strip(b,a,palette[min(i,len(palette)-1)])
  face(palette[0],*rings[0][:-1]);face(palette[-1],*rings[-1][-1:0:-1])
 def mid(rows,c,n=12):form([(z,y,0,w,h)for z,y,w,h in rows],c,n)
 # Staggered feet curl around the split grain. The tibiae brace at the hocks.
 for s in sides:
  x=s*.043
  foot=at(.049*s,.008,x);knee=at(-.075+s*.031,.235,x*.98)
  frustum(foot,knee,.009,.012,slate,7)
  frustum(knee,at(.019,.454,x*.86),.013,.017,slate,7)
  frustum(knee-Y*.014,knee+Y*.013,.015,.014,iron,7)
  frustum(at(-.023,.352,x),at(.02,.443,x*.85),.023,.039,silk,7)
  for k in [-1,0,1]:
   frustum(foot,foot+forward*(.109-abs(k)*.022)+right*k*.054-Y*.004,.006,.0028,slate,5)
  frustum(foot,foot-forward*.051-Y*.005,.006,.003,slate,5)
 mid([(-.344,.44,.005,.004),(-.257,.459,.047,.022),(-.169,.468,.082,.062),(-.086,.462,.111,.104),(.016,.468,.121,.125),(.12,.473,.098,.119),(.184,.475,.072,.086),(.211,.493,.025,.048)],[shadow,silk,silk,plumage,plumage,sun,plumage],14)
 for s in sides:
  form([(z,y,s*x,w,h)for z,y,x,w,h in [(-.31,.432,.031,.003,.005),(-.2,.47,.062,.042,.047),(-.056,.493,.084,.055,.091),(.058,.504,.084,.048,.079),(.122,.502,.075,.018,.042),(.139,.505,.063,.005,.01)]],[shadow,silk,plumage,sun,plumage],12)
  for j in range(5):
   a=.037-j*.026
   h=.415+j*.026
   k=.085+.042*sin(.26+j*.59)
   tail=-.256-j*.012
   form([(tail,.424+j*.016,s*.069,.003,.003),(-.147,h+.004,s*(k-.018),.009,.017),(a-.042,h+.028,s*k,.013,.025),(a,h+.043,s*(k-.012),.004,.006)],[silk,plumage,sun],6)
  for j in range(3):
   path([at(-.075-.29*t,.578-.124*t*t-j*.016,s*(.061+j*.013+.031*t))for t in (0,.3,.6,.8,1)],.0023,sun,4)
 if hunt:
  neck=[(.096,.534,.066),(.18,.528,.068),(.244,.482,.06),(.249,.418,.046),(.207,.383,.04),(.164,.34,.035),(.173,.276,.034),(.247,.223,.032),(.313,.217,.033),(.361,.199,.041)]
  z,h,tilt=.374,.201,-.68
 else:
  neck=[(.108,.457,.067),(.167,.503,.084),(.211,.58,.062),(.21,.644,.048),(.172,.705,.042),(.099,.774,.036),(.076,.835,.031),(.101,.899,.032),(.143,.947,.036),(.183,.966,.042)]
  z,h,tilt=.19,.966,-.16
 # Cubic interpolation keeps the throat supple through both turns.
 line=[]
 for i in range(len(neck)-1):
  a,b,c,d=neck[max(0,i-1)],neck[i],neck[i+1],neck[min(i+2,len(neck)-1)]
  for t in (0,.5):
   f=lambda j:.5*(2*b[j]+(-a[j]+c[j])*t+(2*a[j]-5*b[j]+4*c[j]-d[j])*t*t+(-a[j]+3*b[j]-3*c[j]+d[j])*t**3)
   line.append((f(0),f(1),f(2),f(2)*.95))
 line.append((z,h,.039,.039))
 mid(line,[plumage]*6+[sun],10)
 def xy(a,b):return(z+a*cos(tilt)-b*sin(tilt),h+a*sin(tilt)+b*cos(tilt))
 def head(rows,cs,n):mid([(*xy(a,b),w,d)for a,b,w,d in rows],cs,n)
 head([(-.06,0,.013,.015),(-.022,.005,.041,.044),(.013,.004,.043,.046),(.045,.001,.031,.033),(.073,0,.018,.019)],[silk,sun,sun,'b6ca8d'],12)
 head([(.042,-.004,.02,.018),(.073,-.004,.018,.019),(.173,-.012,.009,.009),(.225,-.02,.001,.002)],[ochre,yellow,'b16c25'],7)
 for s in sides:
  a=at(*xy(.025,.009),.034*s)
  for c,r,t in [(slate,.012,.008),(yellow,.009,.01),(ink,.006,.011),(sun,.0023,.012)]:
   offset=Y*.0028 if c==sun else O
   rod(a+offset,a+offset+right*s*t,r,c,9)
  path([at(*xy(k,-.005-.049*(k-.062)),s*r)for k,r in [(.049,.022),(.083,.0176),(.169,.009),(.221,.0014)]],.0011,'8c5326',4)
def perch(p,angle,hunt):
 rod(p-Y*2.45,p,.184,oak,11)
 rod(p-Y*.146,p-Y*.093,.197,iron,11)
 rod(p-Y*.008,p+Y*.005,.179,'ab825d',11)
 for k in range(6):
  d=X*cos(k*1.047)+Z*sin(k*1.047)
  rod(p+Y*.006+d*.11,p+Y*.006+d*.172,.0025,shade,4)
 for i in range(3):
  y=-.36+i*.041
  rod(p+Y*y,p+Y*(y+.032),.192,'ac946c',11)
 bird(p+Y*.006,angle,hunt)

