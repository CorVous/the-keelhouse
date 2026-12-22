from pathlib import Path
import subprocess as sp, math,array
p=Path(__file__).resolve().parent/'Output'/'Purpose'
dest=p.parents[3]/'Walkthrough'/'The Keelhouse - Purpose.mp4'
def ff(*args):
 return sp.check_output(['ffmpeg','-loglevel','error','-y',*args],cwd=p)
# In seconds. Leave space for the melodic returns, especially Rain Comb.
groups=[
 (2.65,[(23.028,26.23),(27.43,32.12),(33.59,35.46)]),
 (15.18,[(36.02,39.13)]),
 (23.28,[(44.71,50.325)]),
 (33.35,[(50.62,56.45)]),
 (45.35,[(57.57,62.11)]),
 (60.78,[(39.46,43.49)]),
 (94.75,[(71.92,78.36)]),
 (120.72,[(63.33,65.02)]),
 (128.19,[(65.62,71.39)])]
S=48000
def raw(*args):
 return array.array('f',ff(*args,'-ar',str(S),'-f','f32le','-'))
src=raw('-i','Keelhouse purpose.wav','-ac','1','-af','highpass=f=80,afftdn=nr=8:nf=-49:gs=6,equalizer=f=290:t=q:w=1:g=-1.5,equalizer=f=3100:t=q:w=1:g=1.6')
voice=array.array('f',[0])*(144*S)
env=[]
for t,parts in groups:
 start=round(t*S)
 for a,b in parts:
  x=src[round(a*S):round(b*S)]
  for k in range(1800):
   x[k]*=min(1,k/500)
   x[-1-k]*=k/1800
  voice[start:start+len(x)]=x
  start+=len(x)
 end=start/S
 env.append((t,end))
with open(p/'edit.f32','wb') as f:voice.tofile(f)
# Match line levels after light compression, using the loudest third of 50ms windows.
voice=raw('-f','f32le','-ar','48000','-ac','1','-i','edit.f32','-af','acompressor=threshold=0.042:ratio=3:attack=8:release=120:knee=3')
for a,b in env:
 x=voice[round(a*S):round(b*S)]
 levels=sorted(sum(v*v for v in x[i:i+2400])/2400 for i in range(0,len(x),2400))
 gain=min(10,.128/math.sqrt(sum(levels[len(levels)*2//3:])/len(levels[len(levels)*2//3:])))
 print(round(a,2),round(b,2),round(gain,2))
 for i in range(round(a*S),round(b*S)):voice[i]*=gain
with open(p/'voice.f32','wb') as f:voice.tofile(f)
# Raised cosine music rides with room for the end of each phrase.
duck=array.array('f')
for k in range(144*100):
 t=k/100
 weight=max(min(1, max(0,1+(t-a)/.95), max(0,1+(b-t)/1.65)) for a,b in env)
 duck.append(10**((-1.8-10.7*(.5-.5*math.cos(math.pi*weight)))/20))
with open(p/'ride.f32','wb') as f:duck.tofile(f)
ff('-i','../Wake.wav','-f','f32le','-ar','48000','-ac','1','-i','voice.f32','-f','f32le','-ar','100','-ac','1','-i','ride.f32','-filter_complex','[2:a]aresample=48000,pan=stereo|c0=c0|c1=c0[r];[0:a]aresample=48000[m];[m][r]amultiply[bed];[1:a]pan=stereo|c0=c0|c1=c0[v];[bed][v]amix=inputs=2:normalize=0,alimiter=limit=0.82:level=false:latency=1,apad,atrim=end=144','-c:a','pcm_s24le','mix.wav')
ff('-i','picture.mp4','-i','mix.wav','-map','0:v','-map','1:a','-c:v','copy','-c:a','aac','-b:a','320k','-movflags','+faststart','-metadata','title=The Keelhouse · Purpose',str(dest))
print(dest,dest.stat().st_size)

