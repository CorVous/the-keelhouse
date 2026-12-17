from pathlib import Path
from collections import Counter
import re
base=Path('Tools/Stillwater')
rows=[l.split('\t') for l in (base/'Output/Inventory.tsv').read_text().splitlines()]
def eligible(r):return r[2]=='False' and r[3]==r[4]=='BlendProbes'and r[6]=='False'and '|'not in r[7] and r[7].startswith('Assets/Nightjar/')
shaders=Counter(r[7]for r in rows if eligible(r))
# Only native project passes using custom, position-based illumination. No probe
# consumers, Unity surface shaders, unknown includes, or runtime material swaps.
allowed={'UnityCG.cginc','Assets/Nightjar/Daywatch.cginc','Assets/Nightjar/BasinAir.cginc','Assets/Nightjar/DeckGrain.cginc','DeckGrain.cginc','Assets/Nightjar/KeelSurface.cginc','Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc'}
blocked=r'(?i)unity_SH\w*|unity_Spec\w*|ShadeSH|\w*Probe\w*|#pragma surface|UNITY_LIGHTMODEL_AMBIENT|UNITY_SAMPLE_TEXCUBE|unity_light|shadowmask|LightVolume(?!AdditiveSH_L0|s.cginc|s/)'
def safe(p):
 text=Path(p).read_text(encoding='utf8')
 includes=set(re.findall(r'#include\s+"([^"]+)"',text))
 if not includes<=allowed:return False
 if not re.match(r'^\s*Shader\s+"Nightjar/',text):return False
 if set(re.findall(r'(?i)UsePass\s+"([^"]+)"',text))-{'Legacy Shaders/VertexLit/SHADOWCASTER'}:return False
 for inc in includes:
  if inc.startswith('Assets/Nightjar/'):text+='\n'+Path(inc).read_text(encoding='utf8')
 return re.search(blocked,text) is None
approved={p for p in shaders if safe(p)}
picked=[r for r in rows if eligible(r) and r[7] in approved]
assert len(set(r[0]for r in picked))==len(picked)
(base/'Shaders.tsv').write_text(''.join(p+'\t'+str(shaders[p])+'\n'for p in sorted(approved)),newline='\n')
(base/'Output/Chosen.tsv').write_text(''.join(r[0]+'\t'+r[7]+'\n'for r in picked),newline='\n')
print(len(picked),len(approved),'excluded',[Path(p).stem for p in set(shaders)-approved][:12])
