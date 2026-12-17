from views import base,out,frames,nearest,track
import shutil,zipfile,json
dest=base.parents[1]/'Concepts/Keelhouse/The sounding line'
dest.mkdir(exist_ok=True)
files=[]
stops=[]
def depth(r):return max(0,-.608-float(r[4])-float(r[2]))
for key,t,*_,title,note in frames:
 r=nearest(t)
 stops.append([key,t,round(depth(r),3),title,note])
 for mode in ('High','Sunset','Night'):
  path=mode+'/'+key+'.jpg'
  f=out/'Saved'/path
  assert f.stat().st_size>3000
  (dest/mode).mkdir(exist_ok=True)
  shutil.copyfile(f,dest/path);files.append(path)
plot='M'+' L'.join(f'{42+956*float(r[1])/90/122.2:.2f} {10+1.4*depth(r):.2f}'for r in track[::3])
lines=''
for d in (0,30,60,90):
 y=10+1.4*d
 lines+=f'<path d="M42 {y}H998" stroke="#24535d" /><text x="0" y="{y+5}" fill="#a1caca">{d}m</text>'
h=(base/'Guide.html').read_text(encoding='utf-8').replace('@lines@',lines).replace('@plot@',plot).replace('@stops@',json.dumps(stops))
(dest/'Index.html').write_text(h,encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
shutil.copyfile(out/'Times.tsv',dest/'Times.tsv')
files+=['Index.html','Notes.txt','Times.tsv']
archive=dest/'The sounding line.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:
 assert len(z.namelist())==39 and z.testzip()is None
print(len(stops),'stops',archive.stat().st_size,'bytes')
