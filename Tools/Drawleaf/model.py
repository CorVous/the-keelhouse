from pathlib import Path
from math import sin,cos,pi,copysign
import struct,ast,re
from collections import defaultdict
root=Path('Tools/Drawleaf')
out=root/'Output'
# Six regional quilts, with different selvages, footboards and cushion fabrics.
palette=[
('206577','DFA948','CC5536'),('AC4233','E6A344','305970'),('2D7C74','DA7145','624D69'),
('324F71','8CBBAD','A34142'),('75435D','EFA642','45666A'),('758643','F1BC67','A33D32')]
wood='A36338';dark='57352A';pine='D29254';brass='EBB559';linen='F4D9AE'
def model(k):
 dye,trim,border=palette[k]
 faces=[]
 def quad(a,b,c,d,col,m=0):faces.append((a,b,c,d,col,m))
 def sweep(sections,col,m=0):
  # Each transverse section winds counterclockwise in the YZ plane.
  for i,(a,b) in enumerate(zip(sections,sections[1:])):
   for j in range(len(a)):
    l=(j+1)%len(a)
    quad(a[j],a[l],b[l],b[j],col(i,j)if callable(col)else col,m)
  for end in [0,-1]:
   a=sections[end];half=len(a)//2
   for j in range(half-1):
    side=(a[j],a[j+1],a[-2-j],a[-1-j])
    quad(*(side if end else side[::-1]),col(0,0) if callable(col)else col,m)
 def rect(x,y,z,h,w):
  return [(x,y+dy*h*.5,z+dz*w*.5)for dy,dz in ((1,1),(-1,1),(-1,-1),(1,-1))]
 def block(x,y,z,l,h,w,col,m=0):
  sweep([rect(x+s*l/2,y,z,h,w)for s in [-1,1]],col,m)
 # Two trestles, twin sea chests, brass catches, and lifting handles.
 for s in (-1,1):
  block(.77*s,.122,0,.13,.252,.82,dark)
  block(.77*s,.032,0,.164,.067,.86,wood)
  block(.77*s,.231,0,.157,.049,.94,pine)
 block(0,.157,0,1.39,.19,.769,dark)
 for s in (-1,1):
  for j in (-1,1):
   block(.34*j,.156,s*.39,.643,.145,.042,wood)
   block(.34*j,.16,s*.419,.12,.069,.018,brass,1)
   block(.34*j,.148,s*.44,.075,.02,.035,dark,1)
 block(0,.272,0,2.09,.061,.882,wood)
 for s in (-1,1):
  for t in [0,1]:
   sections=[]
   for x in [-1.121,-1.08,-1,-.85,-.61,0,.61,.85,1,1.08,1.121]:
    rise=(abs(x)/1.121)**6*(.197+.028*(k%3))*(1 if x<0 else .65)
    sections.append(rect(x,.294+rise+t*.079,s*(.46-.09*(abs(x)/1.121)**8),.035 if t else .128,.072 if t else .056))
   sweep(sections,pine if t else dark)
  for x in [-.88,-.81,.81,.88]:
   block(x,.339 if x<0 else .32,.458*s,.03,.157,.082,brass,1)
 # Bowed head and foot boards. Taller at the pillow end.
 for s in (-1,1):
  h=.65+.034*(k%3)if s<0 else .41
  for band in [0,1]:
   sections=[]
   for j in range(-5,6):
    v=j/5;t=h+.106*(1-v*v)
    p=rect(.417*v,t+.018 if band else (.32+t)/2,-s*(1.036+.049*(1-v*v)),.045 if band else t-.32,.093 if band else .07)
    sections.append([(-z,y,x)for x,y,z in p])
   sweep(sections,trim if band else wood)
 def soft(x,y,z,l,h,w,col,tilt=0):
  rings=[]
  for f,r in [(-1,.59),(-.97,.88),(-.85,.998),(0,1),(.85,.998),(.97,.88),(1,.59)]:
   def curve(t):return copysign(abs(t)**.46,t)
   rings.append([(x+f*l*.5,y+r*h*.5*curve(cos((i+.5)*pi/6))+tilt*f,z+w*r*.5*curve(sin((i+.5)*pi/6)))for i in range(12)])
  sweep(rings,col,4)
 soft(0,.384,0,2.064,.181,.84,linen)
 soft(-.751,.564,0,.524,.227,.706,'FFE6BC',-.041)
 # Folded cover. A turn at the shoulders, narrow woven stripes, and crest motifs.
 start=-.43+.07*(k%3)
 xs=[start,start+.048,start+.071,start+.18,start+.26,.21,.39,.49,.52,.56,.74,.78,.81,.954,.97]
 def peak(x,z):return .498+.011*sin(13*x+1.8*z)+.008*cos(17*z+k)+.02*max(0,1-(x-start)*6)
 def cover(x):
  cross=[(.015,-.48),(.284,-.48),(.431,-.463)]+[(peak(x,z),z)for z in [-.398,-.26,-.13,0,.13,.26,.398]]+[(.431,.463),(.284,.48),(.015,.48)]
  cross[0]=(.26+.027*sin(16*x),-.484);cross[-1]=(.255+.032*cos(12*x),.484)
  scale=.948-.084*(max(x,0)**7)
  a=[(x,y,z*scale)for y,z in cross]
  return a+[(x,y-.022,z*.97)for x,y,z in a[::-1]]
 def tint(i,j):
  if j in (0,11):return trim
  return [border,linen,trim,dye,dye,dye,dye,linen,border,trim,border,linen,dye,trim][i]
 sweep([cover(x)for x in xs],tint,4)
 for x in [-.008,.244]:
  for z in [-.23,0,.23]:
   def mark(x,z):
    a,b=next((a,b)for a,b in zip(xs,xs[1:])if a<=x<=b)
    z=z/.948;j=int(z//.13);u=(x-a)/(b-a);v=z/.13-j
    def ht(t):return (1-v)*peak(t,j*.13)+v*peak(t,(j+1)*.13)
    return x,ht(a)*(1-u)+ht(b)*u+.005,z*.948
   if k%3==1 and x<.1 and z!=0:continue
   if k%3==2 and x>.1 and z==0:continue
   for r in ([1,.58] if k%3==0 else [1,.49] if k%3==1 else [1,.41]):
    N=[4,8,10][k%3]
    for j in range(N):
     def v(a,f):
      t=a*2*pi/N
      R=r*f*(.58 if k%3 and a%2 else 1)
      return mark(x+.101*cos(t)*R,z+.095*sin(t)*R)
     quad(v(j,1),v(j,.62),v(j+1,.62),v(j+1,1),linen if r==1 else trim,4)
 # Store indexed faces per quad for hard timber edges.
 with (out/('Bed%d.bin'%k)).open('wb')as f:
  f.write(struct.pack('<i',len(faces)))
  for a,b,c,d,col,m in faces:
   f.write(struct.pack('<12f',*a,*b,*c,*d)+bytes.fromhex(col)+bytes([m]))
 print(k,len(faces)*2)
if __name__=='__main__':
 for i in range(6):model(i)
