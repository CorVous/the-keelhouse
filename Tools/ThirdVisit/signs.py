"""Audit all 33 boards with no manual exceptions for the post spacing."""
from silk import d,load,np,cut,close
log=['tube\tx\told_intersections\tnew_board_intersections\tfitted_brackets\tnear_pairs']
for n in range(1 if d.name=='SignsPilot' else 3):
 b=load('Bench'+str(n));a=load('Final'+str(n))
 old=np.fromfile(d.parent/'SignsBefore'/f'Final{n}.bin','<f4').reshape(-1,3,3)
 if d.name=='SignsSaved':
  assert (d/f'Final{n}.bin').read_bytes()==(d.parent/'SignsTrial'/f'Final{n}.bin').read_bytes()
 assert len(a)==len(old)+1936
 fixed=a[:len(old)]
 assert np.array_equal(old[:,:,:2],fixed[:,:,:2])
 high=old[:,:,1]>.4
 assert np.allclose(old[:,:,2]-fixed[:,:,2],high*.046,atol=.0001)
 extra=a[len(old):]
 for j in range(11):
  x=28*(j-5)
  band=(abs(old[:,:,0].mean(1)-x)<1)&(old[:,:,1].mean(1)>.4)
  plate=fixed[band]
  rails=b[(b[:,:,0].min(1)<x+.5)&(b[:,:,0].max(1)>x-.5)&(b[:,:,2].mean(1)>1.6)]
  mounts=extra[j*176:(j+1)*176]
  oldhits=len(cut(old[band],rails));newhits=len(cut(plate,rails))
  near=len(close(mounts,mounts,True))+len(close(mounts,rails))+len(close(mounts,plate))
  good=0
  for k,m in enumerate(np.split(mounts,4)):
   hits=cut(m[:20],rails)
   onrail=all(abs(rails[t,:,1].mean()-(.49 if k%2==0 else 1.06))<.05 for i,t in hits)
   # The strap terminates inside the plate. The bolt on the front penetrates its face.
   if hits and onrail and cut(m[:20],plate) and cut(m[20:32],plate) and cut(m[32:],m[20:32]):good+=1
  log.append(f'{n}\t{x}\t{oldhits}\t{newhits}\t{good}\t{near}')
  if near or good<4 or newhits:print(log[-1])
 print(n,'original without rail contact',sum(r.split('\t')[2]=='0' for r in log[-11:]))
assert all(r.endswith('\t0\t4\t0') for r in log[1:])
(d/'Check.tsv').write_text('\n'.join(log)+'\n')
print(len(log)-1,'markers passed')

