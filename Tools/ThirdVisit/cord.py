"""Independent checks on rope contact, headings, chord error and planks."""
from silk import d,cut,close,load,np,facing
from collections import defaultdict
root=d.parent/'CordTrial'
spans=defaultdict(list)
for s in (root/'Spans.tsv').read_text().splitlines():
 x=s.split('\t')
 spans[int(x[0])].append(np.array(x[1:],float).reshape(2,3))
knots=defaultdict(list)
for s in (root/'Knots.tsv').read_text().splitlines():
 i,a,t,m,depth,k=s.split('\t')
 knots[int(i)].append((int(a),int(t),int(m),float(depth),np.fromstring(k,sep=',')))
rows={}
supports=[[],[]];materials={}
for row in (root/'Mesh.tsv').read_text().splitlines():
 i,name,initial,frag,start,end,total,posts,path=row.split('\t')
 i=int(i);a=load('Final'+str(i));j=i%8
 stored=np.fromfile(root/f'Original{j}.bin','<f4').reshape(-1,3,3)
 removed=np.loadtxt(root/f'Removed{i}.txt',int)
 assert len(a)==int(total) and np.array_equal(np.delete(stored,removed,axis=0),a[:int(start)])
 if i<8:assert len(removed)==int(frag)+(224 if i==4 else 0)
 if d!=root:assert (root/f'Final{i}.bin').read_bytes()==(d/f'Final{i}.bin').read_bytes()
 assert len(spans[j])==len(knots[i])
 rows[i]=(a,int(start),int(end),int(initial))
 materials[i]=set(map(bytes,np.ascontiguousarray(a[:int(start)].astype('<f4'))))
 supports[int(i>=8)].extend([a[:int(start)],a[int(end):]])
support=[np.concatenate(v) for v in supports]
report=['id\told_tris\tnew_tris\tspans\tcontacts\tmax_sag_mm\tmax_chord_error_mm\tpeak_turn_deg\tunattached\tdegenerate\tclose_pairs\tmissing_plank_faces']
for i,(a,start,end,original) in rows.items():
 g=support[int(i>=8)]
 mx=0;maximum=0;deep=0;count=0
 nearby=g[(g[:,:,1].max(1)>a[start:end,:,1].min()-.2)]
 missing=0
 if i>=8:
  # Match the high transverse top triangles independently. At this stage the hidden substrate is also consumed.
  b,n,_,_=rows[i-8]
  for t in b[:n]:
   if np.linalg.norm(np.ptp(t[:,[0,2]],axis=0))>3.26 and np.cross(t[1]-t[0],t[2]-t[0])[1]>.008:
    if bytes(t.astype('<f4')) not in materials[i]:missing+=1
 for j,(offset,tri,n,depth,ts) in enumerate(knots[i]):
  span=a[offset:offset+tri]
  assert len(span)==(len(ts)-1)*n*2
  rings=span.reshape(-1,n,2,3,3)
  centers=np.vstack([rings[:,:,0,0].mean(1),rings[-1,:,1,2].mean(0)])
  p,q=spans[i%8][j]
  v=q-p;r=np.linalg.norm(v[[0,2]])
  def exact(t):return p+v*t[:,None]-np.array([0,1,0])*np.minimum(.148,.0178*r*r)*4*(t*(1-t))[:,None]
  assert np.linalg.norm(centers-exact(ts),axis=1).max()<.00025
  tang=np.diff(centers,axis=0);tang/=np.linalg.norm(tang,axis=1)[:,None]
  mx=max(mx,np.degrees(np.arccos(np.clip((tang[1:]*tang[:-1]).sum(1),-1,1))).max())
  deep=max(deep,depth)
  probe=np.linspace(ts[0],ts[-1],121)
  cord=np.array([np.interp(probe,ts,u) for u in centers.T]).T
  maximum=max(maximum,np.linalg.norm(cord-exact(probe),axis=1).max())
  for point,clip in [(p,span[:n*2]),(q,span[-n*2:])]:
   local=nearby[(np.abs(nearby-point).min(1)<.14).all(1)]
   if len(local) and cut(clip,local):count+=1
   else:print('No contact',i,j,point)
 deg=(facing(a[start:])[1]<1e-7).sum()
 overlap=len(close(a[start:end],nearby))
 res=[i,original,len(a),len(spans[i%8]),count,round(1000*deep,3),round(1000*maximum,3),round(mx,2),len(spans[i%8])*2-count,deg,overlap,missing]
 print(*res,flush=True);report.append('\t'.join(map(str,res)))
assert len(rows)==15 and sum(map(len,spans.values()))==180
assert all(r.endswith('\t0\t0\t0\t0') and float(r.split('\t')[6])<10 and float(r.split('\t')[7])<8 for r in report[1:])
(d/'Check.tsv').write_text('\n'.join(report)+'\n')

