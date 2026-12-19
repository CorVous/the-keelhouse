"""Check the time alignment of the three environmental recordings against the spawn segment. No stream export."""
from pathlib import Path
import numpy as np
import wave,csv
here=Path(__file__).parent.resolve()
root=here.parents[1]
def get(path,start=0,length=75):
    with wave.open(str(path)) as w:
        assert w.getsampwidth()==2
        rate=w.getframerate()
        w.setpos(int(rate*start))
        x=np.frombuffer(w.readframes(int(rate*length)),dtype='<i2').reshape(-1,w.getnchannels()).mean(axis=1)
        return np.interp(np.arange(0,len(x),rate/8000),np.arange(len(x)),x)
vod=get(root.parent/'_incoming/Keelhouse VOD 2962663559/audio.wav',5400,36)
result=[['loop','secondFrom013000','peakShift','offsetFromStart','peakToRMS','nextBest']]
for clip in ['Vault draft','Weather side','Quay wash']:
    x=get(root/('Assets/Nightjar/Keelhouse/Tide/'+clip+'.wav'))
    a=np.fft.rfft(x)
    hz=np.fft.rfftfreq(len(x),1/8000)
    starts=[]
    for start in range(0,36,2):
        # Phase correlation relative to a two second window. Reject bass and speech fundamentals.
        y=vod[8000*start:8000*(start+2)]*np.hanning(16000)
        b=np.fft.rfft(y,n=len(x))
        prod=a*np.conj(b)
        phat=prod/(abs(prod)+np.mean(abs(prod))*.0005)
        phat[(hz<320)|(hz>3300)]=0
        c=np.abs(np.fft.irfft(phat))
        sd=np.sqrt(np.mean(c**2))
        j=c.argmax()
        t=(j-start*8000)%len(x)
        score=c[j]/sd
        c[(np.arange(j-100,j+101))%len(c)]=0
        result.append([clip,start,j,t,round(float(score),2),round(float(max(c)/sd),2)])
        starts.append((int(t),round(float(score),1)))
    print(clip,len(x),starts)
with (here/'Evidence/Wash.tsv').open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(result)
