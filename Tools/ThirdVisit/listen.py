"""Attribute the whistle using the original visit, with previously unused windows. No VOD sound is exported."""
from pathlib import Path
import numpy as np, wave, csv, subprocess,re
here=Path(__file__).resolve().parent
base=here.parents[1]
audio=base.parent/'_incoming/Keelhouse VOD 2962663559/audio.wav'
clips=base/'Assets/Nightjar/Keelhouse/Passage'
def sound(p,start=0,length=100):
    with wave.open(str(p)) as w:
        r=w.getframerate()
        w.setpos(int(start*r))
        assert w.getsampwidth()==2
        x=np.frombuffer(w.readframes(int(length*r)),dtype='<i2').astype(float).reshape(-1,w.getnchannels()).mean(axis=1)
        return x,r
def readSources(raw):
    result={}
    for clip in ('High wind','Lower air','Cable strain','Runoff'):
        guid=re.search(b'guid: (\\w+)',(clips/(clip+'.wav.meta')).read_bytes())[1]
        for m in re.finditer(guid,raw):
            a=raw[m.start()-380:m.start()+550]
            if b'm_Pitch:' not in a: continue
            go=re.findall(rb'm_GameObject: {fileID: (\d+)',a)[-1]
            name=re.search(b'--- !u!1 &'+go+rb'\r?\n[\s\S]{0,800}?m_Name: (.*)',raw)
            if not name:continue
            name=name[1].decode('utf8').strip()
            if name not in ('Hollow note','Storm light','Harp','High lip','Tension stay','Beneath the beds','Root water','Quiet work','Wind'):continue
            params=[float(re.search(key+b': (.+)',a)[1]) for key in (b'm_Volume',b'm_Pitch',b'MaxDistance')]
            result[name]=(clip,*params)
    return result
def fft(x,r):
    return abs(np.fft.rfft(np.hanning(len(x))*x,n=2*r))
def peak(x,r,t,d=.50):
    i=round((t-d/2)*r)
    return fft(x[i:i+round(d*r)],r)
def reference(clip):
    x,r=sound(clips/(clip+'.wav'))
    freqs=np.fft.rfftfreq(len(x),1/r)
    spectrum=abs(np.fft.rfft(x*np.hanning(len(x))))
    ix=np.flatnonzero((freqs>=35)&(freqs<1800))
    cand=ix[np.argsort(-spectrum[ix])[:8000]]
    tones=[]
    for i in cand:
        f=freqs[i]
        if all(abs(f-j)>10 for j in tones):tones.append(f)
        if len(tones)==7:break
    return np.asarray(tones)
def prominence(a,f):
    # compare with the two flanking regions at 10 to 22 Hz from the local peak
    ii=np.rint(f*2).astype(int)
    mx=a[ii[...,None]+np.arange(-5,6)].max(axis=-1)
    side=np.median(a[ii[...,None]+np.r_[-44:-20,21:45]],axis=-1)
    return np.clip(20*np.log10((mx+1)/(side+1)),0,42)
t0=3*3600+20*60
x,r=sound(audio,t0-15,120)
original=readSources(subprocess.check_output(['git','cat-file','blob','e302ec60:Assets/Scenes/Keelhouse.unity'],cwd=base))
now=readSources(subprocess.check_output(['git','cat-file','blob','61aa36d3:Assets/Scenes/Keelhouse.unity'],cwd=base))
assert len(original)==len(now)==9
windows={'approach':(-5,2),'dialogue':(2,14),'later':(60,70),'exit':(82,92),'away':(94,103)}
profiles={clip:reference(clip) for clip in ['High wind','Lower air','Cable strain','Runoff']}
fs=np.arange(.978,1.0221,.001)
data=[]
for name,(clip,vol,pitch,radius) in original.items():
    tones=profiles[clip]*pitch
    data.append((name,clip,vol,now[name][1],pitch,radius,now[name][3],','.join(f'{f:.1f}' for f in sorted(tones))))
data.sort()
assert now['High lip'][2]==1.21
def save(filename,rows):
    with (here/'Evidence'/filename).open('w',encoding='utf-8',newline='') as fp:csv.writer(fp,delimiter='\t',lineterminator='\n').writerows(rows)
save('LoftSources.tsv',[['source','clip','visitGain','v6Gain','pitch','visitRadius','v6Radius','predictedHz']]+data)
result=[['window','secondsFrom032000','source','meanPeakDb','peaksAtLeast12dB','rate']]
for key,(start,end) in windows.items():
    block=[]
    for i in np.arange(start+.25,end,.5):
        a=peak(x,r,15+i)
        for name,(clip,vol,pitch,radius) in original.items():
            scores=prominence(a,profiles[clip][None,:]*pitch*fs[:,None])
            j=np.argmax(scores.mean(axis=1))
            block.append([key,i,name,round(float(scores[j].mean()),3),int((scores[j]>=12).sum()),round(float(fs[j]),4)])
    result+=block
    print(key,sorted([(round(float(np.median([v[3] for v in block if v[2]==k])),2),k) for k in original],reverse=True)[:3])
print(next(v for v in data if v[0]=='High lip'))
save('LoftSpectrum.tsv',result)
