"""Cast end shoes and a drain valve for the service gallery rain collector."""
import struct,math,sys
from pathlib import Path
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z,Body
D=Path('Tools/Companion/Output')
ink='102f38';iron='283942';teal='185b61';edge='2b8380';brass='d89b50';cream='ffe7ad';red='a84229';copper='c06838'
def write(b,key):
 with (D/(key+'.dat')).open('wb')as f:
  f.write(struct.pack('<ii',len(b.v),len(b.t)*3))
  for v in b.v:f.write(struct.pack('<6f4s',*v[:6],v[6]))
  for t in b.t:f.write(struct.pack('<3i',*t))
 print(key,len(b.v),len(b.t))

def roundbar(b,c,a,r,tone,n=12):
 b.rod(c,c+a,r,tone,n)
def rim(b,p,u,v,r,t,colour,count,d):
 normal=u.cross(v)
 faces=[]
 for j in range(count):
  a=j*math.tau/count
  q=u*math.cos(a)+v*math.sin(a)
  faces.append([p+q*(r+w)+normal*z for w,z in [(-t,-d),(t,-d),(t,d),(-t,d)]])
 for j,row in enumerate(faces):
  k=faces[j-1]
  for i in range(4):b.quad(k[i-1],row[i-1],row[i],k[i],colour)
def fittings(mid=False):
 b=Body()
 # Coordinates measured from the pipe end flange. The path runs in X.
 for pt in [V(-2.072,0,-.26),V(.117,0,-5.25)]:
  for low,high,r,c in [(-.018,.078,.219,iron),(.074,.142,.17,brass),(.14,.234,.144,ink),(.221,1.16,.099,teal),(1.12,1.178,.124,copper),(1.176,1.224,.101,brass)]:
   b.rod(pt+Y*low,pt+Y*high,r,c,8)
  for h in [.49,1.069]:
   b.rod(pt+Y*(h-.068),pt+Y*(h+.069),.12,brass,8)
   b.rod(pt-X*.197+Y*h,pt+X*.125+Y*h,.076,teal,8)
  if not mid:
   for h in (.37,.79,.85):roundbar(b,pt+Y*h,Y*.023,.11,edge,8)
   for h in (.49,1.066):roundbar(b,pt+Y*h+X*.12,X*.019,.053,brass,6)
   b.bar(pt-X*.49+Y*.125,pt+Y*.455,.07,.088,teal)
   b.box(pt-X*.49+Y*.112,X*.112,Y*.083,Z*.106,copper)
 # A drain wheel on the branch at the bottom of the tank.
 hub=V(0,.51,0)
 wheel=hub+X*.324
 for x,l,r,c in [(-.19,.225,.205,iron),(-.058,.076,.244,copper),(.016,.029,.226,brass),(.044,.098,.155,teal),(.139,.043,.137,brass),(.172,.196,.043,iron),(.286,.081,.079,red),(.362,.04,.049,brass)]:
  roundbar(b,hub+X*x,X*l,r,c,12 if mid else 20)
 rim(b,wheel,Y,Z,.278,.027,red,12 if mid else 24,.026)
 for j in range(6):
  a=j*math.pi/3;r=Y*math.cos(a)+Z*math.sin(a)
  b.rod(wheel+r*.061,wheel+r*.259,.016,red,6)
  if not mid:roundbar(b,hub+r*.193+X*.039,X*.021,.023,ink,6)
 # A pressure dial facing the gallery approach. Brass needle, enamel face and a high band.
 gauge=V(.048,1.456,.025)
 b.rod(hub-X*.084+Y*.19,gauge-X*.084,.047,copper,8)
 b.rod(gauge-X*.35,gauge-X*.055,.052,iron,8)
 for x,l,r,c in [(-.18,.209,.309,iron),(.019,.064,.322,brass),(.077,.025,.282,ink)]:
  roundbar(b,gauge+X*x,X*l,r,c,16 if mid else 32)
 if not mid:
  for j in range(25):
   a=math.radians(-127+j*254/24)
   n=Y*math.cos(a)+Z*math.sin(a)
   c=red if j<4 else cream
   q=gauge+X*.108
   b.bar(q+n*(.17 if j%4==0 else .205),q+n*.251,.012,.012,c)
  for j in range(3):
   q=gauge+X*.11+Y*(-.133)+Z*((j-1)*.033)
   b.rod(q,q+X*.013,.009,brass,6)
 n=Y*.934+Z*.358
 b.bar(gauge+X*.127-n*.061,gauge+X*.127+n*.207,.017,.018,brass)
 roundbar(b,gauge+X*.105,X*.049,.034,copper,10)
 # Indirect reading of the level from the walkway behind the tank.
 well=V(-.91,0,1.154)
 for y in (.56,1.89):
  b.rod(well+Y*y-Z*.26,well+Y*y,.072,copper,8)
  b.rod(well+Y*(y-.063),well+Y*(y+.063),.114,brass,8)
 b.rod(well+Y*.61,well+Y*1.354,.074,'68c5bb',10)
 b.rod(well+Y*1.35,well+Y*1.845,.074,iron,10)
 b.rod(well+Y*1.327,well+Y*1.382,.081,cream,10)
 for s in (-1,1):b.rod(well+Y*.58+X*(s*.101),well+Y*1.85+X*(s*.101),.014,ink,6)
 if not mid:
  for j in range(13):
   q=well+Y*(.691+j*.087)
   b.rod(q+X*.102,q+X*(.205 if j%3==0 else .153),.009,brass,6)
 # An anchor ring, with a maintenance-side drain and fixing studs.
 base=V(-.915,0,.3)
 rim(b,base+Y*.017,X,Z,1.03,.119,iron,24,.024)
 rim(b,base+Y*.045,X,Z,1.125,.015,brass,24,.009)
 if not mid:
  for j in range(16):
   n=X*math.cos(j*math.tau/16)+Z*math.sin(j*math.tau/16)
   roundbar(b,base+n*1.035+Y*.037,Y*.037,.038,copper,6)
 return b
write(fittings(),'Cock')
write(fittings(True),'Profile')

proxy=Body()
for q in [V(-2.072,0,-.26),V(.117,0,-5.25)]:
 proxy.rod(q,q+Y*1.217,.121,ink)
proxy.rod(V(-.91,.531,1.154),V(-.91,1.95,1.154),.099,teal)
proxy.rod(V(-.28,.51,0),V(.37,.51,0),.29,red,12)
proxy.rod(V(-.255,1.456,.025),V(.16,1.456,.025),.32,iron,12)
write(proxy,'Clearance')
