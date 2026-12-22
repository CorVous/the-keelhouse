"""Rebuild the 144 second Red Sail cut from original JPEGs and Unity inserts."""
import subprocess as sp,sys,re
from inserts import base,foot,out,shots,source,plan
plan()
master=base.parents[1]/'Walkthrough'
previous=master/'The Keelhouse - FL Studio.mp4'
dest=master/'The Keelhouse - Red Sail.mp4'
names={r[0] for r in shots}
paths=[((out/'frames' if name in names else foot)/name/f'{k:04}.jpg') for name,k in source]
ass=(foot/'Titles.ass').read_text(encoding='utf-8-sig')
# Let the match cut land before the school caption.
ass=ass.replace('0:00:31.05,0:00:33.55','0:00:32.08,0:00:34.30').replace('0:00:33.95,0:00:38.18','0:00:34.55,0:00:38.18')
(out/'Titles.ass').write_text(ass,encoding='utf-8-sig')
grade=re.search(r'grade="([^"]+)"',(base/'cut.py').read_text(encoding='utf8')).group(1)
if 'check' in sys.argv:
 print('missing files',sum(not f.exists() for f in paths))
 sys.exit()
if dest.exists():raise FileExistsError(dest)
assert len(paths)==3456 and all(f.stat().st_size>14000 for f in paths)
cmd=['ffmpeg','-n','-hide_banner','-loglevel','warning','-stats_period','3','-progress','progress.txt','-filter_threads','4','-f','image2pipe','-framerate','24','-c:v','mjpeg','-i','pipe:0','-i',str(previous),'-map','0:v','-map','1:a:0','-vf',grade,'-c:v','libx264','-preset','fast','-crf','16','-threads','6','-pix_fmt','yuv420p','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-movflags','+faststart','-metadata','title=The Keelhouse · Red Sail','-c:a','copy',str(dest)]
with (out/'ffmpeg.log').open('wb') as log:
 with sp.Popen(cmd,cwd=out,stdin=sp.PIPE,stderr=log) as proc:
  for path in paths:proc.stdin.write(path.read_bytes())
  proc.stdin.close()
  assert proc.wait()==0
print(dest,dest.stat().st_size)

