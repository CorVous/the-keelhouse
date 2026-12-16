from fit import *
for i in (104,114):
 b=Body();b.v,b.t=raw(i)
 idx=(i-104)//10
 for end in [0,1]:
  y=60.088+4.25*(idx+end)
  z=-1110+(20 if idx==0 else -20)*end
  posts=set(pos(q)for q in b.v if abs(q[1]-y-1.06)<.001 and abs(q[2]-z)<3)
  assert len(posts)==2
  for p in posts:
   a=p-Y*1.06
   b.rod(a-Y*.025,p+Y*.048,.061,'244648',8)
   for low,high,radius,col in [(-.01,.042,.128,'283d46'),(.04,.157,.089,'365452'),(.141,.17,.091,'edac52'),(.456,.529,.067,'ba7740'),(.998,1.094,.08,'33595e'),(1.088,1.126,.083,'ecaf57')]:
    b.rod(a+Y*low,a+Y*high,radius,col,8)
   for s in (-1,1):
    q=a+X*(s*.099)
    b.rod(q+Y*.041,q+Y*.053,.015,'dda759',6)
 # Match the brass sole plates at the orchard sills to the Soundings crossings.
 for x,y,z in [(-269.65-idx*10,60.088+idx*4.25,-1110),(-274-idx*10,64.338+idx*4.25,-1090-idx*40)]:
  c=V(x,y,z)
  b.box(c-Y*.006,X*.071,Y*.011,Z*1.399,'ba8244')
  for s in (-1,1):
   b.box(c+X*(s*.057)+Y*.005,X*.006,Y*.0015,Z*1.394,'efd48a')
   for j in range(4):
    q=c+Z*(s*(1.31-.356*j))
    b.rod(q+Y*.004,q+Y*.009,.019,'594437',6)
 b.save(i)
