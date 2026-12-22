"""Verify the final decoded frames, transitions, timestamps and audio."""
from inserts import base,foot,out,shots,source,plan
import numpy as np,subprocess as sp,json
plan()
walk=base.parents[1]/'Walkthrough'
old=walk/'The Keelhouse - FL Studio.mp4'
new=walk/'The Keelhouse - Red Sail.mp4'
info=json.loads(sp.check_output(['ffprobe','-v','error','-show_streams','-of','json',str(new)]))['streams']
v,a=info
assert v['width']==1920 and v['height']==1080 and v['r_frame_rate']=='24/1'
assert int(v['nb_frames'])==3456 and float(a['duration'])==float(v['duration'])==144
assert float(a['start_time'])==float(v['start_time'])==0
def sound(path):
 return sp.check_output(['ffmpeg','-v','error','-i',str(path),'-map','0:a:0','-c:a','copy','-f','hash','-']).strip()
assert sound(old)==sound(new)
print('144 s, 1920 x 1080 at 24 fps. Identical AAC packets.')
frames=sp.check_output(['ffmpeg','-xerror','-v','error','-threads','5','-i',str(new),'-map','0:v:0','-vf','scale=128:72,format=gray','-fps_mode','passthrough','-f','rawvideo','-'])
x=np.frombuffer(frames,dtype='u1').reshape(3456,72,128)
for name,key,start,end,*_ in shots:
 s,t=round(start*24),round(end*24)
 sl=x[s:t].astype(float)
 dif=abs(np.diff(sl,axis=0)).mean(axis=(1,2))
 print(name,len(sl),'frames. Median and peak luminance delta',round(np.median(dif),2),round(dif.max(),2),'outliers',np.where(dif>max(5,np.median(dif)*2.6))[0].tolist())
print('Total cuts',sum(a[0]!=b[0] for a,b in zip(source,source[1:])))
samples=[4,11,18,20,23,25,28,29.62,29.67,32.95,35.9,49,65,82,104,106,108.5,115,122,139]
sel='+'.join('eq(n\\,%d)'%round(t*24) for t in samples)
sp.run(['ffmpeg','-v','error','-y','-threads','5','-i',str(new),'-vf','select='+sel+',scale=384:216,tile=4x5:padding=2','-frames:v','1','-q:v','2',str(walk/'Red Sail - preview.jpg')],check=True)

