from pathlib import Path
import numpy as np, subprocess as sp, os, json
os.chdir(Path(__file__).resolve().parent/'Output')
def check(t):
 n=t['frames']
 root=Path(t['name'])
 if not (root/f'{n-1:04}.jpg').exists():return
 if (root/'changes.txt').exists():return
 a=sp.check_output(['ffmpeg','-v','error','-threads','2','-filter_threads','1','-lowres','3','-i',str(root/'%04d.jpg'),'-frames:v',str(n),'-vf','scale=128:72,format=gray','-f','rawvideo','pipe:1'])
 x=np.frombuffer(a,dtype='u1').reshape(n,72,128).astype('f')
 y=abs(np.diff(x,axis=0)).mean(axis=(1,2))
 flags=np.where(y>max(np.median(y)*2.6,5))[0].tolist()
 print(str(root),n,round(float(np.median(y)),1),round(float(y.max()),1),y.argmax(),len(flags),flush=True)
 (root/'changes.txt').write_text('\n'.join(str(i)+'\t'+str(v) for i,v in enumerate(y)))
for line in Path('edit.jsonl').read_text().splitlines(): check(json.loads(line))
