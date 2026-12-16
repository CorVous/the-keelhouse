from math import sin, cos, exp, pi, tau, sqrt, log10
from pathlib import Path
from array import array
import wave,random
base=Path(__file__).resolve().parent
out=base/'Output'
out.mkdir(exist_ok=True)
rate=24000
rng=random.Random(7328)
notes=[69,71,74,76,79,76,73,74]
# One revolution. Then rock back and forth between the unison pairs.
# At the end the lower bell leads the longer answer from across the wheel.
phrases=[
(0,[(1,0,.88),(2.37,1,.61),(3.15,2,.84),(5.23,3,.52),(6.13,4,.74),(8.44,5,.49),(9.73,6,.53),(10.57,7,.84)]),
(12,[(.55,2,.33),(2.9,0,.6),(3.02,5,.41),(4.66,3,.55),(5.35,6,.38),(6.77,1,.56),(7.75,4,.49),(9.62,7,.63),(10,2,.39),(11.12,5,.31)]),
(24,[(1.27,0,.84),(1.29,7,.34),(2.4,1,.65),(3.14,2,.83),(4.79,3,.52),(5.36,6,.29),(6.14,4,.79),(8.55,5,.6),(9.72,6,.68),(10.55,7,.8),(10.59,0,.39)]),
(36,[(1.34,4,.35),(1.92,3,.29),(2.62,2,.5),(4.29,1,.52),(5.58,0,.76),(5.66,5,.41),(7.86,3,.27),(9.87,6,.49),(11.09,7,.64),(12.11,2,.39),(13.95,0,.57),(14.01,7,.44),(16.47,2,.24)])]
score=[(round((t+dt)*rate),b,a)for t,part in phrases for dt,b,a in part]
assert score==sorted(score) and all(min(y-x for (x,c,_),(y,d,_) in zip(p,p[1:]))>1.6*rate for p in [[row for row in score if row[1]==i]for i in range(8)])
(out/'Strikes.tsv').write_text(''.join(f'{s}\t{b}\t{v}\t{notes[b]}\n'for s,b,v in score))
n=56*rate
wet=array('d',[0])*n
def tone(start,hz,gain,fall,attack=.009):
 # Decaying, slightly inharmonic modes. Complex rotation avoids per-sample trig.
 x,y=gain,0.
 c=cos(tau*hz/rate)*exp(-1/(fall*rate));d=sin(tau*hz/rate)*exp(-1/(fall*rate))
 u=1.;k=exp(-1/(rate*attack))
 for i in range(start,min(n,start+int(6*rate*fall))):
  wet[i]+=(1-u)*y
  x,y=c*x-d*y,d*x+c*y
  u*=k
for frame,b,force in score:
 f=220*2**((notes[b]-69)/12)*[1.0002,.9997,.9992,.9996,1.,1.0003,1.0002,1.0006][b]
 g=force*(220/f)**.25
 decay=(220/f)**.46
 # Hum, prime, tierce, quint, nominal, and a quieter split doublet.
 for ratio,a,sec in [(.5,.305,.93),(1.,.72,1.01),(1.0038,.22,.63),(1.196,.108,.41),(1.51,.053,.21),(2.002,.276,.42),(2.71,.095,.136),(3.084,.087,.077),(4.226,.054,.046)]:
  tone(frame,ratio*f,g*a,sec*decay,.004+.012/ratio)
 # A pump check-valve ticks before the strike. The head makes a dull impact.
 tone(frame-3900,171+b*5,.036*force,.027,.002)
 tone(frame,59+f*.17,.36*force,.069,.002)
 tone(frame,1000+b*65,.076*force,.014,.0009)
 for j in range(4):
  tone(frame+int(rng.uniform(.042,.49)*rate),rng.uniform(320,970),rng.uniform(.009,.038)*force,.026,.004)
# Reflections from the inside of the shell and the three root vaults.
dry=wet
wet=array('d',dry)
for delay,g in [(.022,.133),(.047,-.097),(.081,.078),(.154,.061),(.249,-.067),(.327,.041),(.478,.025)]:
 offset=round(delay*rate);q=0.
 for i in range(n-offset):
  q+=.15*(dry[i]-q)
  wet[i+offset]+=q*g
peak=max(map(abs,wet))
samples=array('h',(round(q*28800/peak*min(1.,(n-i)/18000)) for i,q in enumerate(wet)))
with wave.open(str(out/'The bronze tide.wav'),'wb') as f:
 f.setparams((1,2,rate,n,'NONE','NONE'))
 f.writeframes(samples.tobytes())
print(len(score),'notes',n/rate,'sec',round(20*log10(sqrt(sum(q*q for q in samples)/len(samples))/32768),2),'dBFS')
