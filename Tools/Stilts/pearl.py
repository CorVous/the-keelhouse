from frame import *
# All growth starts at original trunk and buttress indices. Negative indices
# in the bridge triangles refer back to those rings in the live Unity mesh.
def shell(i,far):
 name=data[i]+('far' if far else '')
 seq=table(name)
 v=[V(*map(float,row[0].strip('()').split(',')))for row in seq]
 n=18 if far else 54
 k=6 if far else 14
 centre=sum(v[:n],V(0,0,0))*(1/n)
 R=sum(dist(centre,p)for p in v[:n])/n
 assert len(v)==20*n+6*k*(6 if far else 13)
 points=[];tris=[]
 def emit(ps,l,h,id,fade=255):
  a=len(points)
  for j,p in enumerate(ps):
   u=tau*j/len(ps)
   points.append((*p,l,h,id,fade,p[1]*.39+.16*sin(u*3+p[1]*.2),3.57))
  return list(range(a,len(points)))
 def start(idx,num):return [-q-1 for q in range(idx,idx+num)]
 def strip(a,b):
  for j in range(len(a)):
   tris.extend([(a[j-1],a[j],b[j]),(a[j-1],b[j],b[j-1])])
 def disk(a):
  tris.extend((a[0],a[j-1],a[j])for j in range(2,len(a)))
 def bead(o,r,tone,glow,elong=1.35):
  b=None
  cuts=28 if r>.5 else 10
  steps=16 if r>.5 else 6
  for u in range(steps+1):
   w=(u/steps-.5)*3.10
   iris=int(glow+(238-glow)*min(1,.31+.78*sin(w+.24)))
   iris=max(48,iris)
   a=emit([o+Y*(elong*r*sin(w))+horizontal(j*tau/cuts)*r*cos(w)for j in range(cuts)],244,179,tone,iris)
   if b:strip(b,a)
   else:disk(a[::-1])
   b=a
  disk(b)
 variant=(i-84)//2
 tone=[28,211,40,216][variant]
 count=[5,4,6,3][variant]
 base=math.atan2(v[20*n][2]-centre[2],v[20*n][0]-centre[0])
 a=start(0,n)
 # Rolled rim. The inside returns toward the pendant at the crown.
 for h,scale,l,b in [(-4.45,1.02,187,52),(-4.92,1.015,225,89),(-5.24,.987,250,137),(-5.42,.955,187,111),(-6.52,.898,168,65),(-8.1,.803,227,96),(-8.4,.756,255,159),(-8.35,.695,228,177),(-7.68,.665,159,125),(-6.6,.55,194,102),(-6.4,.35,220,177),(-6.98,.233,244,188),(-7.59,.134,248,210),(-8.11,.03,202,215)]:
  ps=[]
  for j,p in enumerate(v[:n]):
   t=tau*j/n;depth=max(0,min(1,(-4-h)*.35))
   wave=cos((t-base)*count)*.75+.28*sin(t*3+variant)
   ps.append(above(centre+(p-centre)*scale,h-depth*wave))
  q=emit(ps,l,b,tone)
  strip(a,q);a=q
 disk(a)
 # Six ribs grow out of the original relief and curl into the rolled edge.
 for j in range(6):
  idx=20*n+j*k*(6 if far else 13)
  a=start(idx,k);rim=v[idx:idx+k];p=sum(rim,V(0,0,0))*(1/k)
  for z,scale,w in [(-4.6,.98,1.04),(-6.15,.89,.94),(-7.15,.76,.77),(-7.08,.63,.45),(-6.25,.57,.15)]:
   c=above(centre+(p-centre)*scale,z)
   q=emit([c+(u-p)*w for u in rim],234,87,55)
   strip(a,q);a=q
  disk(a)
 # Vaulted openings at swimming depth. Roots descend outside the chamber.
 local=[]
 for j in range(count):
  ang=base+j*tau/count;hand=[1,-1,1,-1][variant]
  sectors=9 if far else 18
  prev=None
  for y,d,s,turn in [(-5.17,.67,.193,0),(-7,.68,.256,.03),(-8.55,.73,.228,.075),(-10.5,.79,.185,.16),(-12.1,.83,.158,.232),(-15,.84,.137,.326),(-17.3,.819,.149,.393),(-19.8,.76,.181,.435),(-21,.74,.192,.45),(-22,.711,.176,.46),(-28,.64,.153,.504),(-54,.615,.144,.6),(-85,.69,.184,.7),(-94,.76,.224,.72)]:
   u=ang+hand*turn;w=horizontal(u);z=horizontal(u+pi*.5)
   p=above(centre+w*(R*d),y)
   a=emit([p+(w*cos(b)+z*(1.34*sin(b)))*(R*s*(1+.108*sin(3*b+y*.47)))for b in (h*tau/sectors for h in range(sectors))],201 if y>-21 else 151,119 if y>-22 else 72,tone)
   if prev:strip(prev,a)
   else:disk(a[::-1])
   prev=a
  disk(a)
  if not far:feet.append((i,*p,R*.36))
  local.append(above(centre+horizontal(ang+hand*.325)*(.84*R),-15))
  if not far:
   # Overlapping annular growth plates spiral around the upper buttresses.
   for m in range(4):
    y=-10.5-m*.64
    angle=ang+hand*(.16+.034*m)
    cent=above(centre+horizontal(angle)*(R*(.79+.014*m)),y)
    prev=None
    for dh,width,l,lum in [(.25,.78,167,255),(.1,1.03,202,255),(-.21,1.12,250,204),(-.306,1.09,203,254),(-.4,.81,155,255)]:
     pts=[]
     for v0 in range(24):
      b=v0*tau/24
      rim=width*(1+.094*cos(3*b+.3*m))*(.185-.008*m)
      h=.215*sin(2*b+.4*j)+.24*sin(b)
      pts.append(cent+(horizontal(angle)*cos(b)+horizontal(angle+pi/2)*(sin(b)*1.34))*(R*rim)+Y*(dh+h))
     q=emit(pts,l,158,tone,lum)
     if prev:strip(prev,q)
     prev=q
   # Nest of little mantle lights under the lip. Stem enters the rolled shell.
   for f in [-1,0,1]:
    angle=ang+.28+f*.067
    pos=above(centre+horizontal(angle)*R*.44,-4.65)
    length=3.27+1.5*(.51+.49*sin(ang*7+f*1.78))
    prev=None
    for h,r in [(0,.24),(.37,.22),(.59,.076),(.79,.063),(.94,.153),(1,.161)]:
     c=pos-Y*(h*length)+horizontal(angle)*(.56*h*h-.75*sin(h*3.4))
     a=emit([c+horizontal(hh*tau/6)*r for hh in range(6)],219,188,tone)
     if prev:strip(prev,a)
     prev=a
    disk(a)
    bead(c-Y*.115,.205 if f else .264,tone,69)
    # Curved protective valves spring from the stem around each light.
    for l in range(4):
     bearing=angle+l*pi/2
     along=horizontal(bearing);side=horizontal(bearing+pi/2)
     leaf=None
     for drop0,spread,width in [(-.23,.075,.065),(-.09,.205,.122),(.105,.279,.091),(.36,.253,.04),(.45,.213,.008)]:
      pos0=c-Y*drop0+along*spread
      q=emit([pos0-side*width,pos0+along*.033,pos0+side*width],235,145,tone,215)
      if leaf:
       for h0 in [0,1]:
        tris.extend([(leaf[h0],leaf[h0+1],q[h0]),(q[h0],leaf[h0+1],q[h0+1])])
      leaf=q
 # Annular shelf connects the feet below the swim-throughs.
 last=None
 for h,d in [(-21.6,.86),(-22.3,.90),(-23.2,.82),(-24.4,.71),(-24.4,.58),(-22.9,.49),(-21.8,.48),(-21.24,.55),(-21.6,.86)]:
  a=emit([above(centre+horizontal(j*tau/n)*(d*R),h+.38*cos((j*tau/n-base-.45*hand)*count))for j in range(n)],207,132,tone)
  if last:strip(last,a)
  last=a
 # A single brood pearl, partly encased, only in the smallest chamber.
 if variant==3:
  bead(above(centre,-8.68),1.18,18,122,1.06)
  for k in range(11):
   angle=k*tau/11
   prev=None
   for h,d,width in [(-6.3,1.9,.68),(-7.21,1.59,.55),(-7.64,1.07,.38),(-8.29,1.18,.32),(-8.86,1.21,.24),(-9.28,1.03,.145),(-9.52,.838,.025)]:
    turn=angle-h*.18
    p=above(centre+horizontal(turn)*d,h)
    q=emit([p+horizontal(turn)*(.12*cos(j*tau/8))+horizontal(turn+pi*.5)*(width*sin(j*tau/8)) for j in range(8)],227,131,202,238)
    if prev:strip(prev,q)
    prev=q
   disk(q)
   if not far:bead(above(centre+horizontal(angle)*1.4,-7.65+sin(k)*.29),.248,208,184)
 if not far:archive.append((i,*centre,R))
 with (D/(name+'.dat')).open('wb') as file:
  file.write(struct.pack('<3i',len(v),len(points),len(tris)*3))
  for a in points:file.write(struct.pack('<3f4B2f',*a))
  for a in tris:file.write(struct.pack('<3i',*a))
 return len(tris)
if __name__=='__main__':
 wood();wash();tide()
 nt=sum(shell(i,f)for i in (84,86,88,90)for f in (False,True))
 for key,(art,low) in chunks.items():
  art.write(key);low.write(key+'C')
 (D/'Chunks.txt').write_text(''.join(k+'\n'for k in chunks))
 for name,a in [('Contacts',contacts),('Feet',feet),('Shells',archive)]:
  (D/(name+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n'for r in a))
 print(len(chunks),len(contacts),len(feet),nt)
 print('Near, horizon steel',*(sum(len(p[j].t)for p in chunks.values())for j in (0,1)))
