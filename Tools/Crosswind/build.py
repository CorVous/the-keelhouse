"""Rain gauges carried by the underside of the recorder's platform."""
import struct,math,sys
from pathlib import Path
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z,Body
initial='--initial' in sys.argv
D=Path('Tools/Crosswind/Output')
ink='102f38';metal='283942';teal='166063';patina='358780';gold='e4ac56';red='c26533'
cream='ffe4a7';sea='46aeb7';glass='91c5be'
# z from the top landing, y in world coordinates, x across the gallery
def p(z,y,x=.75):return V(x,y-25.035,z-6)
def ground(z):return 25-z*(.3125 if z<0 else 7.5/33.69995)
def build(level):
 b=Body();near=level==0
 def plate(z,y,x,w,h,d,c):b.box(p(z,y,x),X*(w/2),Y*(h/2),Z*(d/2),c)
 def pipe(a,v,r,c):b.rod(a,v,r,c,10 if near else 6)
 def relief(z,y,x,w,h,d,c):
  b.quad(p(z-d/2,y-h/2,x),p(z+d/2,y-h/2,x),p(z+d/2,y+h/2,x),p(z-d/2,y+h/2,x),c,X)
 def strip(z0,z1,x0,x1,dy,c):
  def pt(x,z):return p(z,ground(z)+dy,x)
  b.quad(pt(x0,z0),pt(x0,z1),pt(x1,z1),pt(x1,z0),c,Y)
 # Thin metal saddle fitted to the 35 mm lip at the door.
 a=p(-.177,25.059,-.421);u=p(.049,25.056,-.421);width=X*1.143
 b.quad(a,u,u+width,a+width,gold,Y)
 if level==2:
  # Continuous cheek with a return at both ends. Stay inside the existing deck.
  foot=[p(.045,24.88,.905),p(15.8,21.33,.905),p(15.8,21.33,-.44),p(.045,24.88,-.44)]
  head=[V(t[0],-.013,t[2])for t in foot]
  for j in range(4):
   b.quad(foot[j],head[j],head[(j+1)%4],foot[(j+1)%4],ink)
  return b
 # Continuous guide on the main road and a contrasting collar at the door.
 for lo,hi in ((-2.5,0),(0,15.79)):
  strip(lo,hi,1.018,1.186,.009,ink)
  strip(lo,hi,1.083,1.122,.014,gold)
 for j in range(3):
  z=-.32-j*.136
  strip(z-.045,z,-.392,.659,.008,teal)
 for j in range(5):
  z=15.93+j*.206
  strip(z,z+.088,.61+.09*j,1.189,.012,red)
 # A braced curb along the bases of the original pillars.
 posts=[.72,2,5,7.9,10.7,13.73,15.57]
 b.bar(p(.42,ground(.42)+.043,.763),p(15.79,ground(15.79)+.043,.763),.258,.141,metal)
 b.bar(p(.58,ground(.58)+.118,.862),p(15.79,ground(15.79)+.118,.862),.063,.047,red)
 for j,z in enumerate(posts[1:]):
  g=ground(z)
  plate(z,g+.105,.718,.414,.264,.356,ink)
  plate(z,g+.253,.726,.378,.042,.303,gold)
  if z>2:
   plate(z,(24.747+g+.244)/2,.743,.237,24.747-g-.244,.205,teal)
   plate(z,24.564,.75,.29,.158,.312,metal)
   if near:
    for y in (g+.15,24.558):
     pipe(p(z,y,.854),p(z,y,.948),.046,gold)
 for j,(lo,hi)in enumerate(zip(posts,posts[1:])):
  if j<3:
   a=lo+.08;v=hi-.08
   if j==0:a=1.46
   b.quad(p(a,ground(a)+.063,.709),p(v,ground(v)+.063,.709),p(v,24.737,.709),p(a,24.737,.709),teal,X)
   b.quad(p(a,ground(a)+.063,.697),p(v,ground(v)+.063,.697),p(v,24.737,.697),p(a,24.737,.697),ink,X*-1)
   if j==0:continue
   b.bar(p(a+.085,24.625,.758),p(v-.103,ground(v)+.212,.758),.1,.123,patina)
   if near:
    for k in range(2,11):
     z=a+(v-a)*k/12
     if ground(z)+.36<24.6:relief(z,24.51,.718,0,.047 if k%3 else .12,.028,gold)
  else:
   b.bar(p(lo,ground(lo)+.24,.564),p(hi,24.612,.564),.1,.15,teal)
   b.bar(p(hi,ground(hi)+.23,.442),p(lo,24.611,.442),.1,.15,metal)
 # Sight tubes share an upper datum. Feeds follow the six catch cups on the table.
 tubeZ=[8.52,9.36,10.15,11.34,12.22,13.1]
 for z in [8.04,10.8]:
  plate(z+1.31,23.903,.665,.085,1.228,2.616,ink)
  for y in (23.29,24.51):plate(z+1.31,y,.721,.179,.087,2.62,teal)
 for j,z in enumerate(tubeZ):
  source=10.037+j*.373
  start=p(source,24.85,-.285);end=p(z,24.533,.802)
  if near:
   pipe(p(source,25.971,-.285),p(source,25.011,-.285),.036,red)
   for y in [25.089,25.89]:pipe(p(source,y,-.285),p(source,y+.055,-.285),.062,gold)
   pipe(start,p(z,24.59,.59),.035,red)
   pipe(p(z,24.59,.59),end,.036,red)
  pipe(end,p(z,24.343,.802),.042,red)
  k=23.492+[.273,.372,.495,.694,.437,.599][j]
  pipe(p(z,23.412,.802),p(z,k,.802),.078,sea)
  pipe(p(z,k,.802),p(z,24.35,.802),.078,glass)
  for y,c,h in [(23.422,red,.115),(24.355,red,.114),(k,cream,.036)]:
   pipe(p(z,y-h/2,.802),p(z,y+h/2,.802),.101,c)
  if near:
   for y in (23.469,24.304):
    pipe(p(z,y-.014,.802),p(z,y+.014,.802),.109,gold)
   for tick in range(13):
    relief(z-.186,23.493+tick*.066,.715,0,.019,.14 if tick%3==0 else .069,cream)
   for tick in range(j+1):
    relief(z+(tick-j*.5)*.049,24.519,.815,0,.052,.028,gold)
  pipe(p(z,23.415,.802),p(z,23.223,.802),.04,red)
 # Drain and inspection wheel discharge through the open side of the gallery.
 pipe(p(8.32,23.239,.798),p(14.67,23.239,.798),.073,red)
 pipe(p(14.67,23.239,.798),p(14.67,22.282,.798),.073,red)
 pipe(p(14.67,22.282,.798),p(14.67,22.22,-.845),.073,red)
 for y in (23.235,22.285,22.79):pipe(p(14.67,y-.073,.798),p(14.67,y+.073,.798),.12,gold)
 if near:
  center=p(14.67,22.79,.951)
  pipe(center-X*.1,center+X*.04,.05,metal)
  ring=[center+Y*(.232*math.cos(i*math.tau/16))+Z*(.232*math.sin(i*math.tau/16))for i in range(16)]
  for i,a in enumerate(ring):
   b.rod(a,ring[(i+1)%16],.022,'bf472c',6)
   if i%4==0:b.rod(center,a,.014,gold,5)
 # Shielded brass gauge lamp
 plate(10.7,24.657,.944 if initial else .929,.326 if initial else .295,.09,.211,metal)
 first=len(b.v)
 pipe(p(10.7,24.604,1.062),p(10.7,24.686,1.062),.173,teal)
 pipe(p(10.7,24.57,1.062),p(10.7,24.609,1.062),.155,gold)
 pipe(p(10.7,24.352,1.062),p(10.7,24.571,1.062),.099,'ffecb7')
 pipe(p(10.7,24.319,1.062),p(10.7,24.359,1.062),.122,metal)
 if near:
  for i in range(4):
   u=(X*math.cos(i*math.pi/2)+Z*math.sin(i*math.pi/2))*.111
   b.rod(p(10.7,24.354,1.062)+u,p(10.7,24.589,1.062)+u,.009,gold,5)
 # Oval bulkhead lens, flush to the gauge side of the walking lane.
 for k in range(first,len(b.v)) if not initial else ():
  x,y,z,nx,ny,nz,*rest=b.v[k]
  normal=V(nx/.36,ny,nz).unit()
  b.v[k]=(1.062+(x-1.062)*.36,y,z,*normal,*rest)
 return b
for level in range(3):
 b=build(level)
 with (D/f'{level}.dat').open('wb')as f:
  f.write(struct.pack('<2i',len(b.v),3*len(b.t)))
  for v in b.v:f.write(struct.pack('<6f4s',*v[:6],bytes.fromhex('ffecb700')if v[6].hex()=='ffecb7ff'else v[6]))
  for t in b.t:f.write(struct.pack('<3i',*t))
 print(level,len(b.v),len(b.t))
