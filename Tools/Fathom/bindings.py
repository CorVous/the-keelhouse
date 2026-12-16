import sys,collections
from pathlib import Path
sys.path.insert(0,"Tools")
import Seats.verify as s
groups=[]
sdk={'c8df303ceb45ae84f85a11591f741734':'VRCWorldSettings','566cc00e27d5822449529a3785eae366':'AvatarScalingSettings','17830d157f00b09408e9c38c2091a851':'WorldQualitySettings'}
ignored={'bd60f315ac85c994cabd7343747235d9','78b75a58aad622e40bdf6e6d713d2487','d722b6db295ca634790a0beebd593b48'}
for scene in s.raw:
 s.scene(scene)
 pairs=collections.Counter()
 for n,p,a,l,i in s.beh:
  if not a or n in ignored:continue
  r=s.docs[114,i]
  program=s.key(r,b'serializedProgramAsset')
  prompt=s.field(r,b'interactText')
  assert len(program)==32 and prompt==b'use' and (n in s.names.values() or (n in sdk and l=='VRCWorld'))
  pairs[sdk.get(n,n),p,s.key(r,b'programSource'),program,prompt]+=1
 groups.append(pairs)
# Only exclude the RED_SIM manager and light emitters from the rehearsal.
a,b=groups
assert set(a)==set(b)
print('Shared custom programs',len({k[0] for k in a}-set(sdk.values())),'active combinations',len(a))
print('Active instances',sum(a.values()),sum(b.values()))
out=Path('Tools/Fathom/Output/Programs.tsv')
out.parent.mkdir(exist_ok=True)
out.write_text('Program\tReach\tPrompt\tWorld\tTrials\n'+''.join(f'{k[0]}\t{k[1]}\t{k[-1].decode()}\t{a[k]}\t{b[k]}\n'for k in sorted(a)))
