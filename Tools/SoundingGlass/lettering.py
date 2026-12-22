"""Keelhouse Lettersea mesh decoder and sign compositor from the original Yard conversion."""
from pathlib import Path
import math,sys,re,array,struct
import meshdata as inv
sys.path.insert(0,str(Path(__file__).resolve().parent.parent/'Lockwater'))
from lettersea import strokes,translate

def scan(b):
 n,s,fmt,idx,raw,fields,simple=inv.parse(b)
 if not fields.startswith('0-0-0-3,1-12-0-3,3-24-2-4'):return []
 m=array.array('IH'[1-fmt],idx)
 v=memoryview(raw).cast('f')
 if s%4:return []
 step=s//4
 out=[]
 for i in range(0,len(m)-5,3):
  if m[i]!=m[i+3] or m[i+2]!=m[i+4]:continue
  a=m[i]*step;b=m[i+1]*step;c=m[i+2]*step
  x=v[b]-v[a];y=v[b+1]-v[a+1];z=v[b+2]-v[a+2]
  ww=x*x+y*y+z*z
  if ww<.000004 or ww>.09:continue
  u=v[c]-v[b];t=v[c+1]-v[b+1];w=v[c+2]-v[b+2]
  ll=u*u+t*t+w*w
  if ll<ww*5 or ll>ww*240 or abs(x*u+y*t+z*w)>ww*.55:continue
  if abs(v[a+4])>.045 and abs(v[a+4])<.955:continue
  h=math.sqrt(ww)/.084
  ratio=math.sqrt(ll/ww)
  if abs(v[a+4])<.135:
   yy=abs(t)*(1-.84/ratio)/h
   xx=math.hypot(u,w)*(1-.84/ratio)/h
   if abs(yy-round(yy*4)*.25)>.067 or abs(xx-round(xx/.165)*.165)>.067 or xx>.35:continue
  d=m[i+5]*step
  if abs(v[d]+x-v[c])+abs(v[d+1]+y-v[c+1])+abs(v[d+2]+z-v[c+2])>.016*h:continue
  out.append((i,tuple(v[a:a+6]),tuple(v[b:b+3]),tuple(v[c:c+3]),raw[m[i]*s+24:m[i]*s+28],h))
 return [a for j,a in enumerate(out) if (j and out[j-1][0]+6==a[0] and out[j-1][4]==a[4] and abs(out[j-1][5]/a[5]-1)<.13) or (j+1<len(out) and out[j+1][0]-6==a[0] and out[j+1][4]==a[4] and abs(out[j+1][5]/a[5]-1)<.13)]

def sub(a,b):return tuple(x-y for x,y in zip(a,b))
def add(a,b):return tuple(x+y for x,y in zip(a,b))
def scale(a,h):return tuple(x*h for x in a)
def unit(a):return scale(a,1/math.hypot(*a))
def cross(a,b):
 x,y,z=a;u,v,w=b
 return y*w-z*v,z*u-x*w,x*v-y*u
Y=(0,1,0)
def stroke_points(s):
 i,a,b,c,color,h=s
 up=unit(sub(c,b))
 return add(scale(add(a,b),.5),scale(up,.42*.084*h)),sub(add(c,scale(sub(a,b),.5)),scale(up,.42*.084*h))
def glyphs():
 code=(inv.proj/'Assets/Editor/Nightjar/RailStations.cs').read_text().split('alphabet={')[1].split('};')[0]
 def node(c):
  j=ord(c)-65
  return ((j%3-1)*.165,(2-j//3)*.25)
 for i,letter in enumerate(re.findall('"([^"]+)"',code)):
  yield chr(65+i),[node(c)for part in letter.split()for a,b in zip(part,part[1:]) for c in (a,b)]
alphabet=sorted(glyphs(),key=lambda a:-len(a[1]))
def runs(seq):
 prev=-99;h=0;part=[]
 for a in seq:
  if prev+6!=a[0] or abs(h/a[5]-1)>.04 or color!=a[4] or math.dist(a[1][3:],part[-1][1][3:])>.1:
   if part:yield part
   part=[]
  part.append(a);prev,color,h=a[0],a[4],a[5]
 if part:yield part
def decode(run,U,R):
 pts=[p for a in run for p in stroke_points(a)]
 h=sum(a[5] for a in run)/len(run)
 def point(x,y):return scale(add(scale(R,x),scale(U,y)),h)
 i=0;sign=''
 while i<len(pts):
  for letter,template in alphabet:
   if len(pts)-i<len(template):continue
   p=sub(pts[i],point(*template[0]))
   if all(math.dist(add(p,point(*xy)),pts[i+j])<h*.047 for j,xy in enumerate(template)):
    if sign:
     gap=round(math.dist(p,last)/(.165*4.35*h))
     if not 1<=gap<=9 or math.dist(p,add(last,point(.165*4.35*gap,0)))>h*.045:return
     sign+=' '*(gap-1)
    else:first=p
    sign+=letter;last=p;i+=len(template);break
  else:return
 return sign,scale(add(first,last),.5),R,U,h,run[0][0],run[-1][0]+6
def read(run):
 n=run[0][1][3:]
 if abs(n[1])<.045:return decode(run,Y,unit(cross(Y,n)))
 for u in [(0,0,1),(1,0,0)]:
  a=decode(run,u,cross(Y,u))
  if a:return a

# Open twin sliding doors with arrows at the jambs.
portal=[(-.31,-.44,-.31,.44),(-.31,.44,.31,.44),(.31,.44,.31,-.44),
 (-.37,0,-1,0),(-1,0,-.78,.22),(-1,0,-.78,-.22),(.37,0,1,0),(1,0,.78,.22),(1,0,.78,-.22)]
def lettering(sign,h):
 phrase=translate(sign,h)
 if phrase=='@':return portal
 pieces=phrase.split()
 width=sum(1.17*len(w)/2 for w in pieces)+.4*(len(pieces)-1)-.281
 factor=min(1.04,(len(sign)*.71775-.27)/width)
 x=-width*.5
 for w in pieces:
  a=len(w)*.585-.281
  for u,v,r,s in strokes(w):
   yield factor*(x+a/2+u),v,factor*(x+a/2+r),s
  x+=a+.681
def field(d,key,value):
 i=d.index(key+b': ')+len(key)+2
 j=d.index(b'\n',i)
 return d[:i]+str(value).encode()+d[j-(d[j-1]==13):]
def rebuild(data,labels,band=False):
 n,s,f,idx,raw,fields,simple=inv.parse(data)
 assert simple
 m=array.array('I',array.array('IH'[1-f],idx))
 output=array.array('I');extra=bytearray();start=0
 for sign,p,R,U,h,i,j in sorted(labels,key=lambda r:r[5]):
  assert start<=i<j<=len(m)
  output.extend(m[start:i]);start=j
  if sign=='TO STOP':
   # Both knob cylinders directly follow the obsolete trolley stencil.
   # Only accept the exact axis levels and radius of these two bars.
   while start<len(m):
    x,y,z=struct.unpack_from('<3f',raw,m[start]*s)
    if min(abs(abs(x+1.702)-level) for level in [.076,.161,.162,.206])>.0001:break
    if math.hypot(y-1.22,z-p[2])>.1642:break
    start+=1
   assert start-j in (48,384),(sign,p,start-j)
  original=m[i]*s
  attrs=raw[original+12:original+s]
  direction=cross(R,U)
  normal=struct.unpack_from('<3f',attrs)
  flip=sum(x*y for x,y in zip(direction,normal))<0
  def node(x,y):return add(p,add(scale(R,h*x),scale(U,h*y)))
  for x,y,a,b in (portal if translate(sign,h)=='@' else lettering(sign,h)):
   A=node(x,y);B=node(a,b)
   u=unit(sub(B,A))
   v=scale(cross(u,direction),h*.046)
   if flip and not band:v=scale(v,-1)
   A=sub(A,scale(u,h*.036));B=add(B,scale(u,h*.036))
   z=n+len(extra)//s
   for pt in [sub(A,v),add(A,v),add(B,v),sub(B,v)]:extra.extend(struct.pack('<3f',*pt)+attrs)
   output.extend([z,z+1,z+2,z,z+2,z+3])
 output.extend(m[start:])
 raw+=extra
 remap={v:i for i,v in enumerate(sorted(set(output)))}
 raw=b''.join(raw[j*s:j*s+s]for j in remap)
 count=len(remap);f=int(count>=65535)
 idx=array.array('IH'[1-f],map(remap.__getitem__,output)).tobytes()
 for key,val in [(b'vertexCount',count),(b'm_VertexCount',count),(b'indexCount',len(output)),(b'm_IndexFormat',f),(b'm_DataSize',len(raw)),(b'm_IndexBuffer',idx.hex()),(b'_typelessdata',raw.hex())]:
  data=field(data,key,val)
 assert inv.parse(data)[3:5]==(idx,raw)
 return data
