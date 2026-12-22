"""Approximate level and pitch audition, mono. Unity filters, client gain and spatialization are outside this check."""
from pathlib import Path
import numpy as np,wave,csv
here=Path(__file__).parent
assets=here.parents[1]/'Assets/Nightjar/Keelhouse'
def load(p):
    with wave.open(str(assets/p),'rb') as w:
        assert w.getsampwidth()==2
        x=np.frombuffer(w.readframes(w.getnframes()),'<i2').reshape(-1,w.getnchannels()).mean(axis=1)/32768
        return x,w.getframerate()
wind=load('Passage/High wind.wav')
song=load('Refrain/The Leeward Branch.wav')
def level(clip):
    return np.std(clip[0])
def db(x):return round(20*np.log10(max(1e-6,x)),2)
def gain(d,vol,near,far):
    return vol*np.clip((far-d)/(far-near),0,1)
def g(eye,ref):return np.linalg.norm(np.subtract(eye,ref))
lip=(456,141,-1662)
chest=(461.33,144.15,-1664.76)
old=(.125,7,28)
new=(.064,2.25,28)
mus=(.138,2.3,17)
columns=['ear','windRange','musicRange','windBeforeDb','windAfterDb','musicDb']
positions=[('landing',(456,142.5,-1662)),('near chest',(460,144,-1664)),('chest',chest),('lip',lip),('past rim',(453,142,-1652)),('bridge',(450,142,-1630))]
with (here/'Evidence/LoftMix.tsv').open('w',encoding='utf8',newline='') as f:
    writer=csv.writer(f,delimiter='\t',lineterminator='\n')
    writer.writerow(columns)
    for name,pos in positions:
        a,b=g(pos,lip),g(pos,chest)
        writer.writerow([name,round(a,2),round(b,2),db(level(wind)*gain(a,*old)),db(level(wind)*gain(a,*new)),db(level(song)*gain(b,*mus))])
def play(clip,t):
    x,r=clip
    return np.interp((t*r)%len(x),np.arange(len(x)),x)
def emit(name,values):
    x=np.hstack([np.r_[v,np.zeros(4000)] for v in values])*2
    assert np.max(np.abs(x))<1
    with wave.open(str(here/('Output/'+name+'.wav')),'wb') as f:
        f.setparams((1,2,16000,0,'NONE','NONE'))
        f.writeframes((x*32767).astype('<i2').tobytes())
t=np.arange(8*16000)/16000
first=np.argmax(np.convolve(np.mean(wind[0][:19*24000].reshape(190,2400)**2,axis=1),np.ones(12),mode='valid'))/10
at=positions[0][1]
tune=play(song,t+11)*gain(g(at,chest),*mus)
def sound(pitch,mix):return play(wind,(t-3)*pitch+first)*gain(g(at,lip),*mix)
emit('LoftAB',[tune+sound(1.21,old),tune+sound(.74916,new)])
emit('LoftSolo',[sound(1.21,old),sound(.74916,new)])
