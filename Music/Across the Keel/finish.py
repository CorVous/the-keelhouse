"""Master FL Studio bounces to the exact Unity programme windows. Run with --install after QC."""
import subprocess as sp, wave, shutil, re, sys
from pathlib import Path
root=Path(__file__).resolve().parent
renders=root/'Renders'
backup=renders/'before'
backup.mkdir(exist_ok=True)
dest=root.parent.parent/'Assets/Nightjar/Keelhouse/Refrain'
targets={'Apron Strings':-13.3,'Five Pans':-13.8,'Letters Aloft':-12.9,'Plum Stones':-14.5,'The Leeward Branch':-13.5,'Under the Silk':-13.8}
def process(path,filters,out=None):
    cmd=['ffmpeg','-nostats','-hide_banner','-y','-i',str(path),'-af',filters+',ebur128=peak=true:framelog=verbose']
    r=sp.run(cmd+(['-c:a','pcm_s16le',str(out)] if out else ['-f','null','-']),capture_output=True,text=True)
    if r.returncode: raise RuntimeError(r.stderr[-900:])
    return [float(re.findall(q,r.stderr)[-1]) for q in (r'\bI:\s*(-?\d+\.\d+) LUFS',r'Peak:\s*(-?\d+\.\d+) dBFS')]
for title,target in targets.items():
    name=title+'.wav'
    old=backup/name
    if not old.exists(): shutil.copyfile(dest/name,old)
    with wave.open(str(old)) as f:
        n=f.getnframes()
        assert (f.getnchannels(),f.getsampwidth(),f.getframerate())==(1,2,32000)
    out=root/name
    if '--install' not in sys.argv:
        src=renders/('School.wav' if title=='Apron Strings' else name)
        trim=f'apad=whole_len={n},atrim=end_sample={n}'
        base=f'pan=mono|c0=0.5*c0+0.5*c1,highpass=f=32,adelay=180:all=1,aresample=32000,{trim},afade=t=out:st={n/32000-1.4}:d=1.3'
        i,p=process(src,base)
        gain=target-i+.35
        for j in range(4):
            l,tp=process(src,base+f',aresample=128000,volume={gain}dB,alimiter=limit=0.79:attack=5:release=95:level=false:latency=true,aresample=32000,{trim}',out)
            if abs(l-target)<.55: break
            gain+=target-l
        print(title,'raw',i,p,'gain',round(gain,2),'master',l,tp,flush=True)
    else: l,tp=process(out,'anull')
    assert abs(l-target)<1.3 and tp<-.4,(l,tp)
    with wave.open(str(out)) as f:
        assert (f.getnchannels(),f.getsampwidth(),f.getframerate(),f.getnframes())==(1,2,32000,n)
if '--install' in sys.argv:
    for title in targets:
        name=title+'.wav'
        shutil.copyfile(root/name,dest/name)
        assert (root/name).read_bytes()==(dest/name).read_bytes()
        print('Verified',name)

