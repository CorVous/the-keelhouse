"""Check each post against the neighbouring planks in local, slope-corrected coordinates."""
from silk import d,close,np,facing
from collections import Counter
raw=np.dtype([('move','<i4'),('index','<i4'),('pos','<f4',(3,4))])
def read(path,key):return np.fromfile(path/(key+'.bin'),raw)
def xyz(data):return data['pos'][:,:,:3].astype(float)
summary=['mesh\tlegs\tchanged_triangles\told_face_pairs\tnew_face_pairs\tshrink_mm']
legs=Counter();hits=0
for row in (d/'Mesh.tsv').read_text().splitlines():
 name,count,nt,nv,col,path=row.split('\t')
 n=int(count)
 if n==0:continue
 assert name.startswith('Gallery ') and int(nt)==4*n
 before=read(d.parent/'LegBefore',name);a=read(d,name)
 assert a.tobytes()==read(d.parent/'LegTrial',name).tobytes()
 assert np.array_equal(a['index'],before['index']) and np.array_equal(a['move'],before['move'])
 mask=a['move']==1
 assert mask.sum()==12*n and np.array_equal(a[~mask],before[~mask])
 change=before[mask]['pos']-a[mask]['pos']
 assert np.all(change[:,:,[0,2]]==0)
 delivered=change[:,:,1]>.001
 assert np.allclose(change[:,:,1],change[:,:,3],atol=5e-6)
 assert np.allclose(change[:,:,1],.06*delivered,atol=5e-6) and delivered.sum()==24*n
 # Cap and sides of each upright. Every changed triangle has one of two known heights.
 new,old=xyz(a[mask]),xyz(before[mask])
 assert np.all(facing(new)[1]>1e-6)
 assert np.all(np.isclose(old[:,:,1],-.065)|np.isclose(old[:,:,1],.485)|np.isclose(old[:,:,1],.91))
 table=xyz(a[~mask])
 h0=close(old,table);h1=close(new,table)
 if not h0 or h1:print('unexpected',name,len(h0),len(h1))
 assert not h1 and len(set(i for i,j in h0))==4*n
 legs[name.split()[1]]+=n;hits+=len(h0)
 summary.append(f'{name}\t{n}\t{len(new)}\t{len(h0)}\t{len(h1)}\t60')
print(legs,len(summary)-1,sum(legs.values()),hits)
assert len(summary)==155 and sum(legs.values())==1272
(d/'Check.tsv').write_text('\n'.join(summary)+'\n')

