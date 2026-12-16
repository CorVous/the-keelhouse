from thresholds import *
lanes=[]
def lane(name,pts):
 out=[pts[0]]
 for a,b in zip(pts,pts[1:]):
  if dist(a,b)<.001:continue
  count=max(1,round(dist(a,b)/.04))
  for j in range(count):out.append(blend(a,b,(j+1)/count))
 lanes.append(name+'\t'+' '.join(','.join(f'{x:.6f}'for x in p) for p in out))
def route(i,k):
 n=len(lines[i])
 out=[section(i,j,k)for j in range(n)]
 if i==17:out.reverse()
 d={17:Z,20:X*-1,23:Z*-1}[i]
 inside=out[0]+d*2.16
 ext={17:V(.13,0,.99),20:V(.34,0,-.94),23:V(-.34,0,.94)}[i]
 beyond=out[-1]-ext*1.54
 return [inside]+out+[beyond]
for i,name in zip(slips,['South','East','North']):
 for k in range(-2,3):lane(name+' '+str(k),route(i,.31*k))
 o,d,u=approach(i)
 for k in [-.58,0,.58]:
  pts=[V(o[0],slip_h(i,s),o[2])+d*s+u*k for s in [0,1.22,2.8,3.1,4,5,6,7,7.5]]
  lane('Slip'+str(17 if i==17 else 18 if i==23 else 19)+' '+str(k),pts)
for k in [-.58,0,.58]:
 a=route(20,k);b=route(23,k)
 lane('Crossing '+str(k),a[-17:]+list(reversed(b[-17:])))
for k in [-1.7,-.85,0,.85,1.7]:
 lane('Drain '+str(k),[loom+side*k+dx*x for x in [-.78,1.22,1.575,3.74]])
for k in [-.91,-.45,0,.45,.91]:
 lane('AcrossSouth '+str(k),[V(x,(x-99.77)*.034+.25,44.3-.126*(x-99.77)+k)for x in [96.8,99.77,103.2]])
 lane('AcrossBank '+str(k),[V(x,.49,85.04+.361*(x-146.05)+k)for x in [141.08,145,150.8]])
# Keep the harbour end and follow the circular gallery on the inside of the stairs.
def onring(a,r):
 return centre+V(math.sin(a)*r,0,math.cos(a)*r)
for k in [-1,0,1]:
 q=3.85+.30*k
 arc=[onring(i*math.pi/96,q)for i in range(193)]
 lane('Pond '+str(k),arc)
 lane('Pilgrimage '+str(k),list(reversed(route(17,0)))+[onring(i*math.pi/96,q)for i in range(96,47,-1)]+route(20,0)+list(reversed(route(23,0)))+[onring(i*math.pi/96,q)for i in range(97)]+route(17,0))
for i in slips:
 o,d,u=approach(i)
 for off in [-.54,0,.54]:
  for b in [-1,1]:
   pts=[o+u*(off+1.91*b),o+u*(off+.85*b)+d*.04,o+u*off+d*.95]
   for z in [1.22,2.8,3.18,4,5.1,6.12,7.5,8.3,9.6,10.6,11.95,13.02,13.37]:
    pts.append(o+d*z+Y*(slip_h(i,z)-o[1])+u*off)
   lane('Dive'+str(i)+' '+str(off)+' '+str(b),pts)
(D/'Lanes.tsv').write_text('\n'.join(lanes)+'\n')
print(len(lanes)*4)
