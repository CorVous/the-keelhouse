from math import *
from pathlib import Path
from struct import unpack_from
out=Path(__file__).resolve().parent/'Output'
notes=[69,71,74,76,79,76,73,74]
def bell(i):
 angle=(i+.38)*pi/4
 x=-74.0672225952+1.43*cos(angle)
 z=-220.033302307+1.43*sin(angle)
 length=2.31*2**((69-notes[i])/12)
 return x,z,length
from struct import pack
lines=(out/'Rim.tsv').read_text().splitlines()
vertices={int(line.split()[0]):tuple(map(float,line.split('(')[1][:-1].split(',')))for line in lines}
meta=[]
for i in range(8):
 x,z,L=bell(i)
 shape=[k for k,(u,v,w)in vertices.items()if hypot(u-x,w-z)<.115 and -.23<v+6.75+L<.38]
 assert len(shape)==50 and shape==list(range(min(shape),max(shape)+1))
 H=L-.26
 scale=(L/2)**.41
 bronze='c97741';gold='ffd179';jade='165d59';ivory='ffebb4'
 # d measured down from the inner crown. The head fits against the inside
 # of the flared sound bow. The weighted tail is visible from below.
 rings=[(-.024,.005,jade),(-.018,.081,jade),(.018,.081,gold),(.062,.032,bronze),
 (.55,.026,bronze),(.563,.049,jade),(.594,.049,jade),(.599,.034,gold),
 (.612,.085,bronze),(.642,.122,gold),(.685,.119,gold),(.72,.065,bronze),
 (.73,.037,jade),(.824,.028,bronze),(.843,.058,gold),(.864,.097,gold),(.902,.11,jade),
 (.927,.101,jade),(.93,.104,gold),(.943,.1,ivory),(.976,.065,gold),(1.,.013,bronze),(1.001,.001,bronze)]
 angle=(i+.38)*pi/4
 V=[];tri=[]
 N=14
 for j,(d,r,col) in enumerate(rings):
  for k in range(N):
   a=tau*k/N
   V.append((r*scale*cos(a),-H*d,r*scale*sin(a),bytes.fromhex(col+'ff')))
   if j:
    l=j*N+k;m=j*N+(k+1)%N
    tri.extend([l-N,m-N,m,l-N,m,l])
 # Intersect the striking surface with all 18 inner facets. Use millimetre clearance.
 def gap(theta):
  d=cos(theta);e=sin(theta)
  small=1.
  for u,v,w,col in V:
   dep=-(u*e+v*d)/H
   if dep<.002 or dep>.8:continue
   r=(.12+.13*(dep-.01)/.6 if dep<.61 else .25+.087*(dep-.61)/.19)*scale*cos(pi/18)
   along=u*d-v*e
   f=atan2(w,along)+angle
   clearance=r-hypot(along,w)*cos(f%(pi/9)-pi/18)
   small=min(small,clearance)
  return small
 lo=0.;hi=.55
 for _ in range(24):
  t=.5*(lo+hi)
  if gap(t)>.001:lo=t
  else:hi=t
 assert .00099<gap(lo)<.00101 and min(gap(lo*t/100)for t in range(-35,101))>.00098
 # Confirm that the burled striking head reaches the bronze before the tail.
 prev=V
 V=[q for q in V if not (.612<=round(-q[1]/H,3)<=.72)]
 assert gap(lo)>.002
 V=prev
 anchor=-6.75-.26-.20*H
 meta.append((x,anchor,z,angle,degrees(lo),min(shape),len(shape)))
 with (out/f'Tongue{i}.bin').open('wb')as f:
  f.write(pack('<ii',len(V),len(tri)))
  for p in V:f.write(pack('<3f4s',*p))
  f.write(pack(f'<{len(tri)}i',*tri))
 print(i,notes[i],round(degrees(lo),2),round(gap(lo)*1000,2),'mm')
(out/'Hinges.tsv').write_text(''.join('\t'.join(map(str,row))+'\n'for row in meta))
