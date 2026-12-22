"""Build the 48 kHz stereo walkthrough score from the world masters."""
import pathlib as p, wave, numpy as np, math
base=p.Path(__file__).resolve().parent
out=base/'Output'
files={f.stem:f for f in (base.parents[1]/'Assets/Nightjar/Keelhouse').glob('*/*.wav')}
files['Both Banks II']=base.parents[1]/'Music/Lockwater/Second take/Tow Song - Both Banks II.wav'
S=48000
length=144
bus=np.zeros((S*length,2),np.float32)
def cue(name,at,dur,db,offset=0,fade=.22,tail=1.25,pan=0,room=0):
 n=int(S*dur)
 with wave.open(str(files[name])) as a:
  rate=a.getframerate()
  raw=a.readframes(min(a.getnframes(),math.ceil((offset+dur)*rate)+2))
  if a.getsampwidth()==3:
   b=np.frombuffer(raw,dtype=np.uint8).reshape(-1,3).astype(np.int32)
   x=((b[:,0]<<8)|(b[:,1]<<16)|(b[:,2]<<24)).astype('f')/2147483648.
   del b
  else:
   assert a.getsampwidth()==2
   x=np.frombuffer(raw,dtype='<i2').astype('f')/32768
  x=x.reshape(-1,a.getnchannels())
  idx=(np.arange(n)/S+offset)*a.getframerate()
  y=np.stack([np.interp(idx,np.arange(len(x)),x[:,c],period=len(x) if idx[-1]>=len(x) else None) for c in range(x.shape[1])],axis=1).astype('f')
 y-=y.mean(axis=0)
 y*=10**(db/20)/max(.00001,np.sqrt(np.mean(y*y)))
 t=np.arange(n)/S
 env=np.sin(np.minimum(np.minimum(t/fade,(dur-t)/tail),1)*np.pi*.5)
 y*=env[:,None]
 start=round(at*S)
 for c in range(2):
  v=y[:,c%y.shape[1]]
  for ms,gain in [(0,math.sqrt(1+pan*(2*c-1))),(29+14*c,.17*room),(81-23*c,.12*room),(131+33*c,.09*room),(262-61*c,.066*room),(383+50*c,.036*room)]:
   pos=start+int(ms*S/1000)
   m=min(n,len(bus)-pos)
   if m>0:bus[pos:pos+m,c]+=v[:m]*gain
cue('Weather side',0,16,-30,5,1.6,3.7)
cue('Quay wash',6.5,35,-32,1,3,3.5,-.25)
# Two eight-bar phrases put the bells at the canal and the handoff on the crossing.
cue('Both Banks II',.85,28.8,-21,0,.055,.55,0,.38)
cue('Apron Strings',29.65,14.55,-20.5,0,.08,1.1,.08,.85)
cue('Vault draft',25,31,-34,2,4,3)
cue('Conductor bell',42.82,1.88,-23,0,.012,.58,-.38,1)
cue('Electric bogie',43.7,12.7,-30,0,1.5,2,.27,.56)
cue('Letters Aloft',44.85,11.95,-21,.0,.15,1.85,-.05,1.24)
cue('The Leeward Branch',56.6,17.95,-20.7,0,.12,2.1,.04,1)
cue('Reed beds',54,22,-31,0,3,3,.24)
cue('First return',56.5,16,-35,1,1,2,-.32)
cue('Five Pans',73.8,18.48,-21.2,0,.28,1.4,.02,.94)
cue('Rain cups',72,12.75,-32,8,2,2,-.22)
cue('Runoff',76.5,10.5,-30,1,1.7,2.8,.36)
cue('High wind',82,12,-35,4,2.5,2.5,-.18)
cue('Plum Stones',92.18,17.76,-21,0,.12,1.6,-.12,.79)
cue('Late return',90,20,-34,5,3,2,.25)
cue('Reed beds',91,21,-32,1,3,3,-.14)
cue('Lower air',106,25,-31,3,3,3,.06)
cue('Shell chimes',108.7,17.8,-31,3,2,2,-.33,1)
cue('Under the Silk',108.6,21.5,-22,16.5,1.7,2.3,.08,1.45)
cue('Letters Aloft',128.25,15.62,-20.8,52.74,.075,2.7,-.07,1.25)
cue('Weather side',125.8,18.2,-30,23,3.5,2.2)
bus[-2*S:]*=np.linspace(1,0,2*S)[:,None]
print('Unscaled peak',abs(bus).max(),'rms',np.sqrt(np.mean(bus**2)))
bus=.945*np.tanh(bus*1.4)
with wave.open(str(out/'Wake.wav'),'wb') as f:
 f.setnchannels(2);f.setsampwidth(2);f.setframerate(S)
 f.writeframes((bus*32767).round().astype('<i2').tobytes())
