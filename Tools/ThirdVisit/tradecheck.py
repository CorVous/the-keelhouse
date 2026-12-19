"""Check service models and contacts after rounding at actual Unity locations."""
from silk import d,load,close,cut,facing,np
trial=d.parent/'TradeTrial'
report=['site\tadded\tkept\tself\tkept_faces\tfurniture\told_intersections\tother_checks']
for row in (trial/'Views.tsv').read_text().splitlines():
 if not row.startswith('Mesh'):continue
 _,n,_,_,was,keep,total,_=row.split('\t')
 base=np.fromfile(trial/('Original'+n+'.bin'),'<f4').reshape(-1,3,3)
 a=load('Final'+n);b=load('Bench'+n)
 assert len(a)==int(total) and len(base)==int(was)
 assert np.array_equal(a,np.fromfile(trial/('Final'+n+'.bin'),'<f4').reshape(-1,3,3))
 old=a[:int(keep)];a=a[len(old):]
 assert np.array_equal(old,base[-len(old):])
 assert np.isfinite(a).all() and facing(a)[1].min()>1e-7
 counts=[len(close(a,a,True)),len(close(a,old)),len(close(a,b)),len(cut(a,old))]
 parts={};k=0
 for line in (d.parent/f'Parts{n}.tsv').read_text().splitlines():
  key,q=line.split();parts[key]=a[k:int(q)];k=int(q)
 assert k==len(a)
 checks=[]
 if n=='0':
  urn=load('Urn0')
  assert not cut(a,urn) and not close(a,urn)
  # Handle clearance and separate servings.
  for key,p in parts.items():
   if key!='cups':
    assert not cut(p,parts['cups'])
    assert p[:,:,1].min()<=.0005 and p[:,:,1].min()>-.001
    assert not any(cut(p,v) for name,v in parts.items() if key!=name and name!='cups')
  cups=np.split(parts['cups'],16)
  for j,c in enumerate(cups):
   assert all(not cut(c,other) for other in cups[j+1:] if abs(c[:,:,1].min()-other[:,:,1].min())<.02)
  checks.append('16 cups, seven plates, slice and server clear')
 else:
  assert (abs(a[:,:,0])<2.35).all() and (abs(a[:,:,2])<.58).all()
  line=parts['line'];whips=parts['whipping'];eye=parts['eye']
  active=cut(line,b)
  for j in range(5):
   x=-1.30+.655*j
   checks.append(str(sum(abs(b[k,:,0].mean()-x)<.13 and .16<b[k,:,1].mean()<.24 for _,k in active)))
   assert cut(parts['flange'+str(j)],b)
  assert all(cut(w,line) for w in np.split(whips,4))
  assert all(cut(w,line) for w in np.split(eye,3))
  assert not cut(eye,b[b[:,:,1].mean(1)>.05])
  for end in (line[line[:,:,0].mean(1)<-1.8],line[line[:,:,0].mean(1)>1.8]):
   assert -.001<end[:,:,1].min()<.001
 result='\t'.join(map(str,[n,len(a),len(old),*counts,' '.join(checks)]))
 print(result,flush=True)
 report.append(result)
assert len(report)==8 and all(line.split('\t')[3:7]==['0']*4 and '0' not in line.split('\t')[-1].split() for line in report[1:])
(d/'Check.tsv').write_text('\n'.join(report)+'\n')

