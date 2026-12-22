"""Read and modify uncompressed single-submesh PNC Unity meshes in the survey.
Keep all serialized IDs, channel layouts and unrelated subassets intact.
"""
from pathlib import Path
import re,json,struct
import numpy as np

root=Path('Tools/SurfaceReview')
out=root/'Output'
data={i:s for s in map(json.loads,open(out/'source.jsonl')) for i in s['ids']}
scene={r['id']:r for r in map(json.loads,open(out/'renderers.jsonl'))}
original={}
working={}
def dump(f,i,v,t):
    f.write(struct.pack('<iii',i,len(v),t.size))
    f.write(v.astype('<f4').tobytes()+t.astype('<u4').tobytes())

def field(b,key):
    return re.search(rb'(?m)^ +'+key+rb': ([^\r\n]*)',b)[1]

def replace(b,key,value):
    b,n=re.subn(rb'(?m)^( +'+key+rb': )[^\r\n]*',lambda m:m[1]+value,b)
    assert n==1,key
    return b

class Mesh:
    def __init__(self,i):
        self.i=i
        info=scene[i]
        assert data[i]['ids']==[i]
        self.path=path=Path(info['asset'])
        if path not in original:
            assert info['guid'] in Path(str(path)+'.meta').read_text()
            original[path]=working[path]=path.read_bytes()
        self.key=b'--- !u!43 &'+str(info['local']).encode()+b'\n'
        assert working[path].count(self.key)==1
        self.raw=b=working[path].split(self.key)[1].split(b'--- !u!')[0]
        assert field(b,b'm_IndexFormat')==b'0' and field(b,b'm_BakedTriangleCollisionMesh')==b''
        assert field(b,b'baseVertex')==b'0' and field(b,b'topology')==b'0'
        assert b'offset: 24\n      format: 2\n      dimension: 4' in b
        self.a=np.frombuffer(bytearray.fromhex(field(b,b'_typelessdata').decode()),'<f4').reshape(-1,7)
        self.v=self.a[:,:3]
        self.t=np.frombuffer(bytes.fromhex(field(b,b'm_IndexBuffer').decode()),'<u2').reshape(-1,3)
        assert int(field(b,b'm_VertexCount'))==len(self.v)
        assert int(field(b,b'firstVertex'))==0 and int(self.t.max())<int(field(b,b'vertexCount'))<=len(self.v)
        assert int(field(b,b'indexCount'))==self.t.size
        with open(out/'source.bin','rb') as f:
            f.seek(data[i]['offset'])
            _,n,m=struct.unpack('<iii',f.read(12))
            self.old=np.fromfile(f,'<f4',3*n).reshape(-1,3)
            self.faces=np.fromfile(f,'<u4',m).reshape(-1,3)
        assert np.array_equal(self.v,self.old) and np.array_equal(self.t,self.faces),path
        ma=np.array(info['matrix']).reshape(3,4)
        assert np.array_equal(ma[:,:3],np.eye(3))
        self.origin=ma[:,3]
        self.quads=[]
        self.idx=[]
    def quad(self,a,b,c,d,color):
        p=np.array([a,b,c,d],dtype=float)
        normal=np.cross(p[1]-p[0],p[2]-p[0])
        normal/=np.linalg.norm(normal)
        assert np.all(np.isfinite(normal))
        q=np.empty((4,7),dtype='<f4')
        q[:,:3]=p-self.origin
        q[:,3:6]=normal
        q[:,6].view('<u4')[:]=int.from_bytes(bytes.fromhex(color+'ff'),'little')
        start=len(self.a)+4*len(self.quads)
        self.idx.extend([(start,start+1,start+2),(start,start+2,start+3)])
        self.quads.append(q)
    def box(self,base,w,h,depth,color,axis=(1,0,0),flare=1):
        x=np.array(axis)*w*.5
        z=np.cross(x,[0,1,0])*depth/w
        low=np.array([-x-z,-x+z,x+z,x-z])
        high=low*flare+base+[0,h,0]
        low+=base
        for j in range(4):
            self.quad(low[j-1],low[j],high[j],high[j-1],color)
        self.quad(*high,color)
        self.quad(*low[::-1],color)
    def finish(self):
        diff=np.any(self.v!=self.old,axis=1)
        if not diff.any() and not self.quads:return False
        touched=diff[self.t].any(1)
        def normals(v):
            a,b,c=v[self.t[touched]].astype(float).transpose(1,0,2)
            return np.cross(b-a,c-a)
        old=normals(self.old)
        new=normals(self.v)
        assert np.all(np.sum(old*new,axis=1)>0),self.i
        if self.quads:
            self.a=np.vstack([self.a]+self.quads)
            self.v=self.a[:,:3]
            assert len(self.v)<65536
            self.t=np.vstack([self.t,np.array(self.idx,dtype='<u2')])
        b=self.raw
        for k,v in [(b'm_VertexCount',len(self.v)),(b'vertexCount',len(self.v)),
                    (b'indexCount',self.t.size),(b'm_DataSize',self.a.nbytes)]:
            b=replace(b,k,str(v).encode())
        b=replace(b,b'_typelessdata',self.a.tobytes().hex().encode())
        b=replace(b,b'm_IndexBuffer',self.t.tobytes().hex().encode())
        lo,hi=self.v.min(0).astype(float),self.v.max(0).astype(float)
        for key,values in [(b'Center',(lo+hi)/2),(b'Extent',(hi-lo)/2+.00025)]:
            vec=(', '.join(f'{k}: {val:.10g}' for k,val in zip('xyz',values))).encode()
            b,n=re.subn(rb'(m_'+key+rb': \{)[^}]+',lambda m:m[1]+vec,b)
            assert n==2
        working[self.path]=working[self.path].replace(self.key+self.raw,self.key+b,1)
        return True

def save(apply):
    changed={p:b for p,b in working.items() if b!=original[p]}
    print('Changed files',len(changed))
    (out/'frame-paths.txt').write_text('\n'.join(p.as_posix() for p in changed))
    if apply:
        assert all(p.read_bytes()==original[p] for p in changed)
        for p,b in changed.items():p.write_bytes(b)

