from pathlib import Path
from array import array
import wave, math, csv, shutil, zipfile
from math import cos,sin,pi
root=Path(__file__).resolve().parent
p=root/'Output'
dest=root.parents[1]/'Concepts/Keelhouse/Wash'
dest.mkdir(exist_ok=True)
clips=[]
for title in ['Quay wash','Vault draft','Weather side']:
 fn=title+'.wav'
 assert (p/fn).read_bytes()==(root.parents[1]/'Assets/Nightjar/Keelhouse/Tide'/fn).read_bytes()
 with wave.open(str(p/fn))as f:
  assert f.getframerate()==24000
  clips.append(array('h',f.readframes(f.getnframes())))
env=[list(map(float,x))for x in csv.reader((p/'Envelope.tsv').read_text().splitlines(),delimiter='\t')]
assert len(env)==2600
L,R=[[0.]*4 for i in range(2)]
samples=array('h')
for j,row in enumerate(env):
 t,y,water,vault,wind,cut=row
 # Approximate a two-pole filter at the source sample rate. The player
 # spatializer, local sounds and the listener's own HRTF are absent here.
 w=2*pi*min(cut,11000)/24000
 alpha=sin(w)/(2*.8);b=(1-cos(w))/(2*(1+alpha));a1=-2*cos(w)/(1+alpha);a2=(1-alpha)/(1+alpha)
 for k in range(240):
  frame=j*240+k
  gain=min(1.,frame/10800,(624000-frame)/14400)
  for i,v in enumerate([L,R]):
   q=clips[0][frame]*water*(.93 if i==0 else 1)+clips[1][2*frame+i]*vault+clips[2][2*frame+i]*wind
   value=b*(q+2*v[0]+v[1])-a1*v[2]-a2*v[3]
   v[1],v[0],v[3],v[2]=v[0],q,v[2],value
   samples.append(round(value*gain))
name='Under the vault.wav'
with wave.open(str(dest/name),'wb')as f:
 f.setparams((2,2,24000,0,'NONE','NONE'))
 f.writeframes(samples.tobytes())
shutil.copyfile(dest/name,p/name)
print(len(samples)/48000,'seconds',max(map(abs,samples))/32768)
for a,b in [(1,4),(7,10),(15,16),(20,21),(24,25)]:
 s=samples[a*48000:b*48000:2]
 rms=math.sqrt(sum(v*v for v in s)/len(s))
 print(a,round(20*math.log10(rms/32768),2),'dBFS',round(env[a*100][-1]),'Hz')
shutil.copyfile(p/'Envelope.tsv',dest/'Envelope.tsv')
(dest/'Notes.txt').write_text("""Under the vault

A 26 second listening preview of the local water, chamber air and exposed wind in Keelhouse. The track follows the mixer's sampled levels. The filter is approximated offline. Spatialization, location sounds, music and voice are absent.

0 to 4 seconds     On the quay
4 to 6             Enter the water
6 to 11            Dive, then hold
11 to 14           Rise through the surface
14 to 16           Back at the quay
16 to 20           Up into the chamber
20 to 26           Out above the roof

Envelope.tsv lists time in seconds, head height in metres, water volume, chamber volume, wind volume and filter cutoff in Hz at 100 samples per second. The fast ascent is for listening only.
""")
with zipfile.ZipFile(dest/'Wash.zip','w',zipfile.ZIP_DEFLATED)as z:
 for fn in [name,'Envelope.tsv','Notes.txt']:z.write(dest/fn,fn)
with zipfile.ZipFile(dest/'Wash.zip')as z:assert z.testzip()is None
