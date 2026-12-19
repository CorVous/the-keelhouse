"""Emit explicit, single-sided, flat-shaded geometry and player-eye witnesses."""
from math import sin, cos, pi, radians
from pathlib import Path
from collections import defaultdict
import struct, numpy as np
here=Path(__file__).parent
V=lambda *v:np.array(v,float)
x,y,z=np.eye(3)
ink='243942'; rust='AC5034'; clay='CD7145'; chalk='FFE6BD'; gold='F0AF47'; blue='25787B'; green='88BCAE'; oak='906044'; dark='503730'
watches=[rust,blue,gold,green]
meshes=defaultdict(list)
views=[]
def site(group,name,origin,eye,target,story,angle=0):
    global o,m,part
    o=V(*origin)
    a=radians(angle)
    m=np.array([x*cos(a)+z*sin(a),y,z*cos(a)-x*sin(a)])
    def fmt(p):return '\t'.join('%.3f'%k for k in o+p@m)
    views.append('\t'.join([group,name,fmt(V(*eye)),fmt(V(*target)),story]))
    part=meshes[group]
def face(c,*p):
    part.append((bytes.fromhex(c),o+np.array(p)@m))
def loft(a,b,r,s,c,n=8):
    a,b=V(*a),V(*b)
    f=b-a
    assert np.linalg.norm(f)>.001
    f/=np.linalg.norm(f)
    u=np.cross(y if abs(f[1])<.999 else z,f); u/=np.linalg.norm(u)
    v=np.cross(f,u)
    if n==0: aa=[u*r/2+v*s/2,-u*r/2+v*s/2,-u*r/2-v*s/2,u*r/2-v*s/2]; bb=aa
    else:
        rays=[u*cos(i*2*pi/n)+v*sin(i*2*pi/n) for i in range(n)]
        aa=np.array(rays)*r; bb=np.array(rays)*s
    A=a+np.array(aa); B=b+np.array(bb)
    face(c,*A[::-1]); face(c,*B)
    for i in range(len(A)):face(c,A[i-1],A[i],B[i],B[i-1])
def box(p,w,h,d,c):loft(p-z*d/2,p+z*d/2,w,h,c,0)
def rod(p,q,r,c,n=6):loft(p,q,r,r,c,n)
def stem(p,h,r,c,n=8):rod(p,p+y*h,r,c,n)
def arc(p,u,v,r,t,c,a=0,b=360,n=12):
    normal=np.cross(u,v)
    def ring(i):
        d=radians(a+(b-a)*i/n)
        ray=u*cos(d)+v*sin(d)
        return [p+ray*(r+t*cos(k*pi/3))+normal*t*sin(k*pi/3) for k in range(6)]
    for i in range(n):
        left,right=ring(i),ring(i+1)
        for k in range(6):
            face(c,left[k-1],right[k-1],right[k],left[k])
    if abs(b-a)<359.99:
        face(c,*ring(0));face(c,*ring(n)[::-1])
def pot(p,c,r=.085):
    loft(p-y*.004,p+y*1.48*r,r*.71,r,c,9)
    stem(p+y*1.45*r,.16*r,r*1.08,gold,9)
    stem(p+y*1.58*r,.06*r,r*.85,ink,9)
    arc(p+r*(.92*x+.85*y),x,y,.48*r,.11*r,c,-102,102,6)
def tube(p,c,h=.32,r=.06):
    stem(p-y*.005,h,r,c)
    stem(p+y*(h-.051),.04,r*1.08,chalk)
    stem(p+y*(h-.003),.043,r*.86,oak)
    stem(p+y*.024,.018,r*1.06,ink)
def tally(p,i,c):
    box(p,.29,.029,.174,c)
    for j in range(i+1):box(p+x*(j-i/2)*.052+y*.018,.018,.012,.115,chalk)
def folded(p,c):
    for i in range(3):box(p+y*(.017+i*.041)+x*.011*i,.34-i*.019,.045,.247-.009*i,c if i!=1 else chalk)
    box(p+y*.127,.063,.008,.235,gold)
def spool(p,c):
    stem(p-y*.003,.196,.049,oak)
    stem(p+y*.018,.133,.081,c)
    for i in range(2):stem(p+y*(.15*i),.022,.098,gold)
    for i in [0,2,3]:stem(p+y*(.04+i*.026),.009,.085,chalk)
def wheel(p,r,c):
    arc(p,x,y,r,.079*r,c,n=14)
    for u in (x,y):rod(p-u*r,p+u*r,r*.056,c)
    rod(p-z*r*.14,p+z*r*.14,r*.186,gold)
    rod(p+r*.94*x,p+r*(.94*x+.42*z),r*.104,oak)
def brace(p,q):
    rod(p,q,.038,ink)
    for end in (p,q):rod(end-z*.083,end+z*.082,.055,gold)
def output(here=here,filename='Upper.bin'):
    with open(here/filename,'wb') as f:
        f.write(struct.pack('<i',len(meshes)))
        total=0
        for group,faces in meshes.items():
            pos=[];colors=[];indices=[]
            for color,verts in faces:
                for j in range(2,len(verts)):indices.extend([len(pos),len(pos)+j-1,len(pos)+j])
                pos.extend(verts);colors.extend([color]*len(verts))
            n=len(pos);k=len(indices)
            assert n<65535 and len(group)<128 and group.isascii()
            pts=np.array(pos);origin=(pts.max(0)+pts.min(0))*.5
            pts=(pts-origin).astype('<f4')
            a,b,c=pts[np.reshape(indices,(-1,3))].transpose(1,0,2)
            assert np.all(np.linalg.norm(np.cross(b-a,c-a),axis=1)>1e-7)
            # Duplicate triangles, including flipped winding.
            assert len({tuple(sorted(tuple(p) for p in tri)) for tri in zip(a,b,c)})==k//3
            f.write(struct.pack('<B',len(group))+group.encode())
            f.write(struct.pack('<fffii',*origin,n,k))
            f.write(pts.tobytes()+b''.join(colors)+np.array(indices,'<u2').tobytes())
            total+=k//3
    assert len({line.split('\t')[1] for line in views})==len(views)
    (here/'Sites.tsv').write_text('Group\tSite\tEyeX\tEyeY\tEyeZ\tTargetX\tTargetY\tTargetZ\tDetail\n'+'\n'.join(views)+'\n')
    print(len(meshes),'renderers',len(views),'views',total,'triangles')


