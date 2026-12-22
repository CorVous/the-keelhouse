from inserts import base,foot,out,shots,source,plan
import re,subprocess as sp
plan()
p=foot/'Purpose'
titles=(out/'Titles.ass').read_text(encoding='utf-8-sig')
(p/'Titles.ass').write_text('\n'.join(line for line in titles.splitlines() if ',Voice,' not in line)+'\n',encoding='utf-8-sig')
grade=re.search(r'grade="([^"]+)"',(base/'cut.py').read_text(encoding='utf8')).group(1)
names={r[0] for r in shots}
cmd='ffmpeg -y -loglevel error -progress progress.txt -filter_threads 4 -f image2pipe -framerate 24 -c:v mjpeg -i pipe:0 -vf'.split()+[grade]+'-c:v libx264 -preset veryfast -crf 16 -threads 6 -pix_fmt yuv420p -colorspace bt709 -color_primaries bt709 -color_trc bt709 picture.mp4'.split()
with sp.Popen(cmd,cwd=p,stdin=sp.PIPE) as proc:
 for name,k in source:proc.stdin.write(((out/'frames' if name in names else foot)/name/f'{k:04}.jpg').read_bytes())
 proc.stdin.close()
 assert proc.wait()==0
