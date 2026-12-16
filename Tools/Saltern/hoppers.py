"""Grading the crest. Salt grows on six coils of wire exposed to each pump feed."""
def specimens(b):
 p=b
 V,X,Y,Z=p.V,p.X,p.Y,p.Z
 def hopper(q,u,v,size,col):
  # A stepped recess on the outer face lets you see the low amber centre.
  n=u.cross(v)
  if p.far:
   p.box(q,u*size,v*size,n*(size*.39),col)
   return
  def frame(r,d):
   return [q+size*((i*u+j*v)*r+d*n) for i,j in [(-1,-1),(-1,1),(1,1),(1,-1),(-1,-1)]]
  def layer(r,d,t,e,c):
   a=frame(r,d);b=frame(t,e)
   for j in range(4):
    p.face(c,a[j],a[j+1],b[j+1],b[j])
  layer(1,-.39,1,.39,col)
  p.face(col,*frame(1,-.39)[3::-1])
  for i in range(3):
   r=1-i*.258;d=.39-.21*i
   layer(r,d,r-.258,d,p.wax if i==0 else col)
   layer(r-.258,d,r-.258,d-.21,p.salts[min(5,i+2)])
  p.face(p.lit,*frame(.226,-.24)[:4])
 words=[p.terms[k]for k in ('one','two','three','four','five','six')]
 def halo(a,j,r,c):
  # Suspended by three stays bolted to the underside of a truss.
  hub=a-Y*.84
  p.rod(a,a-Y*.23,.062,p.ink,8)
  p.rod(a-Y*.17,a-Y*.29,.114,p.edge,8)
  p.path(p.circle(hub,X,Z,r,12 if p.far else 30),.042,p.brass)
  if not p.far:p.path(p.circle(hub-Y*.123,X,Z,.97*r,30),.022,p.teak)
  p.rod(hub,hub-Y*.891,.025,p.edge,7)
  p.lantern(hub-.71*Y,.89)
  for i in range(12):
   t=p.tau*i/12
   d=X*p.cos(t)+Z*p.sin(t)
   anchor=hub+d*r
   if i%4==0:
    p.rod(anchor,a-Y*.225,.024,p.teak,6)
    p.rod(anchor,hub,.031,p.brass,6)
   h=.348+.782*(.5+.5*p.sin(t*(j%3+1)+j*.813))
   p.rod(anchor,anchor-Y*h,.013,p.warm,5)
   tangent=d.cross(Y)
   for k in range(2 if h>.61 else 1):
    theta=.644+.29*p.sin(3*i+k)
    u=p.cos(theta)*tangent+p.sin(theta)*Y
    v=p.sin(theta)*tangent-p.cos(theta)*Y
    # tangent × -Y faces outward
    hopper(anchor-Y*(h-k*.325),u,v,.14+.046*p.cos(i+j+2*k),c)
   p.tip(anchor-Y*(h+.15),-Y,.043,p.lit,7)

 root=p.Path(__file__).resolve().parents[2]/'Concepts/Keelhouse/Harp/Paths.tsv'
 with root.open(encoding='utf-8-sig')as f:rows={r[0]:[V(*p.ast.literal_eval(t))for t in r[1:]]for r in p.csv.reader(f,delimiter='\t')}
 line=rows['Harp crest']
 for j,i in enumerate([4,10,15,27,33,42]):
  if p.far:continue
  p.kit.base=line[i+1]
  h=4.85 if i in [15,27]else 3.86
  s=-1 if i<20 else 1
  for side in (-1,1):
   base=X*side*2.29-Z*.34*s
   # Stem on the gauge post, outboard of the visitor's shoulder.
   end=base+Y*2.72+side*X*.068
   a=end+Z*.59*s
   p.rod(end,a,.067,p.indigo)
   p.rod(end-Y*.46,a,.034,p.brass)
   q=a-Y*.331
   p.rod(a,q,.026,p.warm)
   p.rod(q-Z*.044,q+Z*.044,.365,p.brass,20)
   p.rod(q-Z*.06,q+Z*.06,.33,p.indigo,20)
   for n in (-1,1):
    p.textbar(q+Z*.074*n,-n*X,Y,.38,words[j],n)
   p.rod(q-.306*Y,q-.558*Y,.024,p.edge)
   for n in (-1,1):
    hopper(q-.648*Y+.031*Z*n,(X+Y)*.707,(Y-X)*(.707*n),.155,p.salts[j])
   # Crystalline scale on the pipe joints at the outer side of the walk.
   for k in range(8):
    t=k*.691
    d=X*p.cos(t)+Z*p.sin(t)
    a=X*(side*2.73)+Y*(1.88+.09*p.cos(k*4))+d*.244
    p.box(a,d*.066,Y*(.047+.038*p.cos(k)),d.cross(Y)*.078,p.salts[j]if k%2 else p.wax)
  p.batch('Brine mark '+['one','two','three','four','five','six'][j])
 # Over the raised walk, six trusses carry the six exposed samples in order.
 p.kit.base=(line[22]+line[23])*.5
 length=(line[24][2]-line[21][2])*.5
 for j,k in enumerate([1,2,3,6,7,8]):
  z=-length+2*length*k/9
  halo(V(0,5.24,z),j,.892+abs(k-4.5)*.093,p.salts[j])
  if j in [2,5]:p.batch('Crown of the '+('ebb'if j==2 else 'flood'))
 # Six coloured panes either side of each arch and a central salt emblem.
 for s in (-1,1):
  origin=V(0,5.45,length*s)
  c=origin+Z*.32*s
  p.rod(c-Z*.23*s,c,.994,p.indigo,48)
  p.path(p.circle(c,Y,X,.951,36),.062,p.edge)
  for j in range(6):
   a=p.tau*j/6
   d=p.sin(a)*X+p.cos(a)*Y
   u=d.cross(Z*s)
   hopper(c+.56*d+.095*s*Z,u,d,.202,p.salts[j])
   x=j-2.5
   # Hung between the grille bars above the door, with staggered bottom edges.
   for t in (-1,1):
    q=c+X*(t*(3.1+j*.5))
    p.cube(q-.15*s*Z+Y*(.439+.18*p.cos(x)),.408,1.014+.361*p.cos(x),.058,p.salts[j])
    p.rod(q-Z*.14*s+Y*.71,q-Z*.32*s+Y*.71,.041,p.teak,5)
  p.rod(c,c+Z*.23*s,.222,p.lit,14)
  p.sign(c+Y*2.16,4.57,.829,p.terms['salt']+p.terms['harp'])
  for t in (-1,1):p.rod(c+Y*2.16+X*t*1.71,c+Y*2.16+X*t*1.71-Z*.367*s,.051,p.teak)
 p.batch('Window of the six pans')

