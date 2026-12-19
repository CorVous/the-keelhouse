"""The salvaged bunting on the original wooden benches, plus work at the grading stalls."""
import freight as f
import numpy as np
from pathlib import Path
from math import pi,sin,cos
from freight import box,bar,rod,p,disk,mark,coord,begin,bundle,cream,brass,wood,ink,green,paper,yellow,red,blue,bronze,dark,Y
rows=f.tsv(f.out/'all.tsv')
seats=[r for r in rows if r['path'].startswith('Nightjar - Lockwater/') and r['path'].endswith('/Seat')]
backs=[f.v3(r) for r in rows if r['path'].startswith('Nightjar - Lockwater/') and r['path'].endswith('/Backrest')]
assert len(seats)==len(backs)==22
def pad(x,y,z,w,c):
 # Turned stitched edge and a sunken centre at the weight-bearing seam.
 def ring(scale,h):
  return [p(x+scale*u,y+h,z+scale*v) for u,v in [(-w/2+.054,-.234),(-w/2,-.181),(-w/2,.181),(-w/2+.054,.234),(w/2-.054,.234),(w/2,.181),(w/2,-.181),(w/2-.054,-.234)]]
 a,b,d,e=ring(.97,-.002),ring(1,.019),ring(.997,.026),ring(.931,.045)
 f.face(a[::-1],ink)
 for start,end,col in [(a,b,c),(b,d,cream),(d,e,c)]:
  for m in range(8):f.face([start[m-1],start[m],end[m],end[m-1]],col)
 mid=p(x,y+.038,z)
 for m in range(8):f.face([e[m-1],e[m],mid],c)
 disk(x,y+.037,z,.021,.005,brass)
for i,r in enumerate(seats):
 chair=f.v3(r);front=np.array([float(r['fx']),0,float(r['fz'])])
 back=chair-front*.32+Y*.37
 assert min(np.linalg.norm(back-x) for x in backs)<.002
 length=max(float(r['sx']),float(r['sz']))
 title=r['path'].split('/')[1]
 tones=[green,green,blue,blue,blue,green,red,red,red,red,red,'844859','844859',yellow,yellow,'C46032','C46032','6A3981','286071','0A4C67','8B4124','8B4124']
 c=tones[i];begin('Spare cloth '+str(i+1),chair);coord(chair,front)
 # Tacks on the seat fascia sit in pairs directly in front of the foot mortises.
 for s in [-1,1]:
  u=s*(length*.5-.164)
  box(u,0,.366,.163,.137,.018,bronze)
  for t in [-1,1]:rod((u+t*.049,0,.374),(u+t*.049,0,.393),.014,brass,7,.011)
 # Small bands over the outer ends are handles for shifting the heavy seats.
 for side in [-1,1]:
  t=side*(length*.5-.131)
  box(t,.367,-.254,.088,.564,.018,bronze)
  box(t,.654,-.32,.098,.017,.147,brass)
  for y in [.144,.58]:rod((t,y,-.248),(t,y,-.236),.023,brass,8,.017)
 # Household fabrics remain within the original bench footprint.
 n=max(2,int((length-.12)/.82));w=(length-.32)/n
 gaps=(i*7)%n
 for j in range(n):
  x=w*(j-(n-1)*.5)
  if i not in (3,19) and (gaps!=j or i%4==0):
   pad(x,.09,.034,w-.043,c if j%2==0 else f.pal[i%10])
  if gaps==j:
   width=min(.436,w*.74)
   h=.225+(i%4)*.035
   box(x,.656,-.32,width+.007,.021,.168,c)
   box(x,.656-h*.5,-.25,width,h,.021,c)
   box(x,.657-h*.32,-.39,width,h*.64,.019,c)
   for m in range(2+i%2):
    box(x,.69-h+m*.035,-.238,width*.98,.015,.006,cream if m==0 else yellow)
   for m in range(9):
    q=x+width*((m+.5)/9-.5)
    rod((q,.66-h,-.248),(q+.006,.629-h-.012*sin(m),-.23),.0065,cream,4)
 eye=chair+front*1.59+Y*.96+f.X*.256
 mark('Rest '+str(i+1)+' '+title,eye,chair+Y*.302,'Reinforced ends and household cloth. Keep original blankets and upholstery.')
for j,(q,z,kind) in enumerate([
 ([623.22,963.555,1495.54],[1,0,0],'chart'),([626.78,963.555,1495.54],[-1,0,0],'weights'),
 ([67.72,2.1325,-69.55],[1,0,0],'shell'),([67.72,2.1325,-67.10],[1,0,0],'weights'),
 ([59.31,4.5825,-196.78],[0,0,1],'letters'),([57.84,4.5825,-196.78],[0,0,1],'pigment'),
 ([-298.45,69.5065,-1127.29],[1,0,0],'cuttings'),([-298.45,69.5065,-1122.46],[1,0,0],'repair'),([-298.45,69.5065,-1119.24],[1,0,0],'seeds')]):
 q=np.array(q);begin('Between turns '+str(j+1),q);coord(q,z)
 bundle(kind,j)
 mark(['Noon','Grading pier','Ledger','Grafting bench'][0 if j<2 else 1 if j<4 else 2 if j<6 else 3]+str(j+1),q+f.Z*1.29+Y*.54,q+Y*.064,kind)
f.here=f.out
f.finish()
Path('Tools/Visit/Mending.bin').write_bytes((f.out/'Freight.bin').read_bytes())
Path('Tools/Visit/Mending.tsv').write_bytes((f.out/'Views.tsv').read_bytes())



