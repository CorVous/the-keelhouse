"""First Soil. A submerged cradle and a low footbridge to the actual walking edge."""
from survey import *
from math import sin,cos,pi
walk=get('First Soil/Soil Home past the roots')
p=walk.reshape(-1,3)
q=np.unique(p[(abs(p[:,1]-.62)<.001)&(p[:,2]<-594.33)],axis=0)
assert len(q)==3 and abs(q[1,0]-701.64404)<.001
cx=q[1,0]
# Ends taper gently onto a shallow tray carrying the three grades of mud.
profiles=np.array([
 [0,-616.40,700,-2.49,1.68],[1,-615.65,700,-2.49,1.56],
 [2,-613.22,700.14,-1.83,1.39],[3,-609.48,700.44,-.683,1.34],
 [4,-605.86,700.96,.442,1.41],[5,-604.57,701.18,.724,1.53],
 [6,-603.53,701.37,.787,1.62],[7,-601.3,cx,.787,1.41],
 [8,-598.5,cx,.695,1.345],[9,-596.5,cx,.62,1.29],[10,q[1,2],cx,.62,1.29]])
def at(s,x=0,y=0):
    z,c,h,r=[np.interp(s,profiles[:,0],row) for row in profiles.T[1:]]
    if s==10:z=np.interp(c+x,q[:,0],q[:,2])
    return np.array([c+x,h+y,z])
V=[];T=[];C=[];M=[]
def face(v,col,k=1):
    n=len(V)
    V.extend(v);C.extend([col]*len(v));M.extend([k]*len(v))
    for j in range(1,len(v)-1):T.append((n,n+j,n+j+1))
def span(a,b,c,k=1):
    face(a[::-1],c,k);face(b,c,k)
    for j in range(len(a)):face([a[j-1],a[j],b[j],b[j-1]],c,k)
def rod(a,b,r,c,k=1,n=8,r2=None):
    d=b-a;d/=np.linalg.norm(d)
    u=np.cross(d,[0,1,0] if abs(d[1])<.98 else [1,0,0]);u/=np.linalg.norm(u)
    v=np.cross(d,u)
    ring=[v*sin(2*pi*j/n)+u*cos(2*pi*j/n) for j in range(n)]
    span([a+x*r for x in ring],[b+x*(r2 or r) for x in ring],c,k)
def width(s):return np.interp(s,profiles[:,0],profiles[:,-1])
def section(s,bottom=-.155,top=0,inset=0):
    r=width(s)-inset
    return [at(s,-r,bottom),at(s,r,bottom),at(s,r,top),at(s,-r,top)]
dark='294447';green='35776B';copper='B85A30';gold='E5A74F';chalk='FFF1C5';lamp='FFDA7D'
# Open ends at joints. One continuous top, one continuous collision skin.
for j in range(10):
    a=section(j);b=section(j+1)
    for i in range(4):face([a[i-1],a[i],b[i],b[i-1]],dark)
face(section(0)[::-1],green)
face(section(10),green)
# feet welded to the tray and the buoyancy tanks
for j in (6,9):
    for sign in (-1,1):
        o=at(j,sign*1.02,-.09)
        bottom=o.copy();bottom[1]=-2.49
        rod(bottom,o,.113,green,1,9)
        rod(bottom+[0,.94,0],bottom+[0,1.16,0],.151,copper)
        rod(o-[0,.53,0],o-[sign*.58,.04,0],.055,gold)
for sign in (-1,1):
    def post(s,h=0):return at(s,sign*(width(s)-.055),h)
    for j in range(11):
        if j==10:break
        rod(post(j,-.107),post(j,1.048),.058,green)
        rod(post(j,.946),post(j,1.078),.076,gold)
        rod(post(j,1.034),post(j,1.116),.068,chalk)
        if j<9:
            for y,r,c in [(.982,.048,gold),(.49,.029,green),(-.115,.069,copper)]:
                rod(post(j,y),post(j+1,y),r,c)
        else:
            end=post(9.965,.974)
            rod(post(j,.982),end,.048,gold)
            rod(end,post(9.965,-.086),.052,green)
# brace the apron to the tray, keeping the submerged mouth open between knees
for sign in (-1,1):
    a=at(6,1.02*sign,-1.88)
    rod(a,at(3,sign*1.16,-.109),.09,green)
    rod(a,at(5,sign*1.19,-.086),.09,copper)
collider=len(T)
# shallow non-contact planks overhead. The seam itself is bare.
for j in range(10):
    n=round((profiles[j+1,1]-profiles[j,1])/.299)
    for i in range(n):
        t=j+(i+.026)/n
        u=j+(i+.974)/n
        shade=np.array([72,60,58])+(np.array([208,159,99])-[72,60,58])*min(t/8,1)+9*sin(t*27)
        c=''.join(f'{int(a):02x}' for a in shade)
        span(section(t,-.009,.015,.095),section(u,-.009,.015,.095),c,0)
        if i==0 or i==n//2:
            for sign in (-1,1):
                pos=at((t+u)/2,(width(t)-.257)*sign,.012)
                rod(pos,pos+[0,.015,0],.034,gold,1,6)
# lit gauge, stacked amber lenses on the left and three sediment samples on the right
for sign in (-1,1):
    o=at(6,sign*(width(6)-.055),1.016)
    rod(o,o+[0,1.29,0],.065,green)
    for j in range(3):
        b=o+[0,.14+j*.364,0]
        rod(b,b+[0,.112,0],.156,copper)
        rod(b+[0,.09,0],b+[0,.346,0],.118,lamp if sign<0 else ['70443A','BD784F','E8BC79'][j],6 if sign<0 else 1)
    rod(o+[0,1.211,0],o+[0,1.34,0],.235,green,1,12,.065)
    for j in (0,2,4,8):
        b=at(j,sign*(width(j)-.055),.809)
        rod(b,b+[0,.102,0],.072,lamp,6)
# checked-in binary shared with the editor snippet
v=np.array(V,dtype='<f4');t=np.array(T,dtype='<i4')
assert np.isfinite(v).all()
with open(home/'Silt.bin','wb') as f:
    f.write(struct.pack('<iii',len(V),t.size,3*collider))
    for p,c,k in zip(v,C,M):f.write(struct.pack('<fff',*p)+bytes.fromhex(c)+bytes([k]))
    f.write(t.tobytes())
print(len(V),'vertices',len(T),'triangles',collider,'collision')
np.save(home/'Output/new.npy',v[t])
np.savetxt(home/'Stations.tsv',profiles,fmt='%.7f',delimiter='\t')
# Close the slim step at the upper end of the existing dry-room return.
p=latest('Wash Caisson').reshape(-1,3)
a,b=np.unique(p[(abs(p[:,0]-995.957)<.003)&(abs(p[:,1]-.31)<.01)],axis=0)
v=np.array([a,b,[996,.329,b[2]],[996,.329,a[2]]],dtype='<f4')
with open(home/'Lip.bin','wb') as f:
    f.write(struct.pack('<iii',4,6,6))
    for p in v:f.write(struct.pack('<fff',*p)+bytes.fromhex(gold)+bytes([1]))
    t=np.array([[0,1,2],[0,2,3]],dtype='<i4')
    f.write(t.tobytes())
np.save(home/'Output/lip.npy',v[t])
