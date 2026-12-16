"""Tide brakes and tally plates. Additive, under Orchard - growing beds. No hides."""
from meshkit import *
from context import home,masts,mesh
import meshkit as geo
import hashlib,csv,re
ox='a3442b'; ox2='ce6939'; rust='75342b'; dark='4e2923'
bronze='966238'; brass='d6994d'; salt='ffdc95'; chalk='fff1d1'; enamel='195055'
wood='794e38'; green='458c7f'; steel='3c4c4e'
def wheel(i,w):
 # Hand brake and spindle are aligned to the diagonal's joint on the truss.
 u=Y.cross(w)
 p=Y*1.493
 def z(t):return p+w*t
 rod(z(.73),z(1.195),.173,ink,10)
 frustum(z(1.168),z(1.245),.273,.208,bronze,12)
 rod(z(1.24),z(1.399),.144,enamel,12)
 rod(z(1.398),z(1.432),.098,brass,8)
 a=z(1.331)
 # Six cast spokes with a rolled hardwood grip and two binding strips.
 for j in range(6):
  t=tau*j/6+i*.44
  d=cos(t)*u+sin(t)*Y
  frustum(a+d*.104,a+d*.49,.048,.029,brass if j%2 else bronze,5,False)
 profile=[(-.045,.466),(-.052,.523),(-.022,.562),(.021,.562),(.053,.519),(.041,.466)]
 rings=[circle(a+w*h,u,Y,r,24)for h,r in profile]
 for k,(front,back) in enumerate(pairwise(rings+[rings[0]])):
  for j in range(24):
   c=[bronze,brass,wood,brass,'b87536',bronze][k]
   if (j+2*i)%8==0:c=green if k in [2,3] else enamel
   face(c,back[j],back[j+1],front[j+1],front[j])
 d=u*cos(i*.44)+Y*sin(i*.44)
 b=a+d*.493
 rod(b+w*.026,b+w*.174,.046,ink,8)
 frustum(b+w*.147,b+w*.224,.062,.043,salt,8)
def plate(w,i):
 # Enamel tallies mirror the one-to-five narrow bands at the matching fork ends.
 u=Y.cross(w)
 p=Y*1.49+w*1.156
 def rect(c,o,x,y,z):box(o,u*x/2,Y*y/2,w*z/2,c)
 rect(ink,p,.934,.628,.098)
 rect(brass,p+w*.058,.898,.588,.027)
 rect(enamel,p+w*.076,.853,.532,.017)
 for j in range(i+1):
  rect(chalk,p+w*.093+u*(j-i*.5)*.132,.052,.31,.019)
 for j in sides:
  rod(p+u*.376*j+w*.082,p+u*.376*j+w*.108,.032,salt,6)
def foundations(i):
 # Perimeter beams are attached to the Cantor slab. No coplanar surfaces.
 for j,w in enumerate([X,Z,-X,-Z]):
  u=Y.cross(w)
  box(w*1.31+Y*.097,u*(1.353 if j%2 else 1.264),Y*.16,w*.045,ox if (i+j)%2 else rust)
  box(w*1.333+Y*.247,u*(1.378 if j%2 else 1.284),Y*.032,w*.047,ox2)
  box(w*1.33-Y*.045,u*(1.373 if j%2 else 1.283),Y*.031,w*.045,dark)
  # A single thin reflected highlight and uneven runs of rust at the tide face.
  for k in range(5):
   q=w*1.359+u*(.48*(k-2)+.086*sin(i+j*k))+Y*.214
   face([dark,rust,'80331f'][k%3],q-u*.04,q+u*.061,q-Y*(.095+.097*cos(2*i+j+k)))
  # Exterior knee plates at each upright.
  for s in sides:
   q=w*1.319+u*(s*1.061)
   a=q-u*s*.361+Y*.271;b=q+u*s*.149+Y*.271;c=q+u*s*.042+Y*1.104
   if s<0:a,b=b,a
   # Mount cheeks deliberately stand clear of shoebox and tie directly into post.
   face(ox,c,b,a)
   face(rust,a-w*.121,b-w*.121,c-w*.121)
   strip([a,b,c,a],[a-w*.121,b-w*.121,c-w*.121,a-w*.121],rust)
   rod(q+Y*.541-w*.188,q+Y*.541+w*.037,.056,brass,6)
   rod(q+Y*.855-w*.188,q+Y*.855+w*.026,.046,bronze,6)
  # The existing slab hangs on a single dark pier. Add four corroded pile boots.
  p=w*.985+u*.985
  frustum(p-Y*1.22,p-Y*.078,.218,.184,steel,8,False)
  rod(p-Y*.245,p-Y*.078,.225,bronze,8)
  rod(p-Y*.372,p-Y*.312,.223,enamel,8)
 for h,r,c in [(.54,.903,ink),(.663,.899,brass),(1.878,.809,bronze),(2.04,.799,enamel)]:
  rod(Y*(h-.047),Y*(h+.047),r,c,10)
 wheel(i,[X,-X,-X,-X,-Z][i])
 plate([Z,Z,-Z,Z,-X][i],i)
def output(file,items):
 (home/file).write_text(''.join('\t'.join(map(str,r))+'\n' for r in items),encoding='utf8')
def export():
 models=[];ids=[]
 source=[l.split('\t')for l in (home.parent/'lockwater/original.tsv').read_text(encoding='utf8').splitlines()]
 def vec(s):return V(*map(float,re.findall(r': (-?[\d.]+)',s)))
 group='Orchard - growing beds'
 anchor=next(r for r in source if r[:2]==['Nightjar - Lockwater',group])
 for i,o in enumerate(masts):
  row=next(r for r in source if r[:2]==[group,'Cultivation crane']and vec(r[7])+vec(anchor[7])==o+Y*15)
  assert row[4:6]==['0','True']
  geo.verts=[];geo.tris=[];geo.lookup={}
  foundations(i)
  verts=geo.verts;tris=geo.tris
  assert len(verts)<65535
  pts=[V(*struct.unpack_from('<fff',r))for r in verts]
  for tri in tris:
   a,b,c=[pts[k] for k in tri]
   n=(c-a).cross(b-a)
   assert n.dot(n)>1e-14 and n.dot(V(*struct.unpack_from('<3f',verts[tri[0]],12)))>0
  data=b''.join(verts)+b''.join(struct.pack('<3H',*t)for t in tris)
  name='Tally - tide brake '+str(i+1)
  (home/(name+'.bin')).write_bytes(data)
  models.append((name,'Body',*o,len(verts),len(tris),hashlib.sha256(data).hexdigest()))
  ids.append((name,anchor[2],row[2],row[3],[1839074858,1721046187,714287678,96083734,1672809182][i],*o))
  print(name,len(verts),len(tris))
 output('Models.tsv',models);output('Hide.tsv',[])
 output('Anchors.tsv',[('name','parent','mast','disabled renderer','live Cantor Voice','x','y','z')]+ids)
if __name__=='__main__':export()
