from pathlib import Path
from collections import Counter,defaultdict
import statistics, csv, json, shutil, zipfile
here=Path('Tools/Horizon')
out=here/'Output'
def read(name,phase='Fine'):
    return list(csv.reader((out/phase/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def measure(phase):
    stock=read("Stock",phase)
    cost={k:(int(v),int(t)) for k,v,t in read("Cost",phase)}
    same={}
    for key,ids in read("Visible",phase):
        render=[stock[int(i)] for i in ids.split(',')]
        assert (len(render),sum(int(row[4]) for row in render))==cost[key]
        same[key]=Counter(tuple(r[1:]) for r in render if not(r[1]=='The Salt Harp' and (r[2].startswith('Harp colony ') or r[6].startswith('Assets/Nightjar/Keelhouse/HarpBanks/'))))
    return cost,same
a,x=measure('Before')
b,y=measure('After')
assert len(x)==len(y)==36 and x==y
dif=[(k,a[k][0],b[k][0],a[k][0]-b[k][0],a[k][1],b[k][1],b[k][1]-a[k][1]) for k in a]
print([(k,d,t)for k,_,_,d,_,_,t in dif if d or t])
print([sum(p)/len(p)for p in list(zip(*dif))[1:]])
times=defaultdict(list)
for k,j,p,t in read('Times')+read('SavedTimes'):
    if int(j)>=3:times[k,p].append(float(t))
med=[(k,*[round(statistics.median(times[k,p]),2) for p in ('Original','Trial','Saved')])for k in dict.fromkeys(k for k,p in times)]
print(med)
dest=Path('Concepts/Keelhouse/Horizon')
dest.mkdir(parents=True,exist_ok=True)
data=sorted([(k,int(u),int(v)) for k,u,v,_ in read('Differences')],key=lambda r:-r[1])
assert len(data)==25 and sum(t[1] for t in data)==774
files=[]
for phase in ('Original','Trial','Saved'):
    (dest/phase).mkdir(exist_ok=True)
    for k,_,_ in data:
        file=Path(phase)/(k+'.jpg')
        src=out/'Fine'/file
        assert src.read_bytes()[:2]==b'\xff\xd8'
        shutil.copyfile(src,dest/file)
        files.append(file)
def write(name,s):
    (dest/name).write_text(s,encoding='utf-8')
    files.append(name)
def table(rows):return '\n'.join('\t'.join(map(str,row))for row in rows)+'\n'
write('Index.html',(here/'Gallery.html').read_text(encoding='utf-8-sig').replace('@rows@',json.dumps(data)))
write('Views.tsv','view\told meshes\tsaved meshes\tremoved\told triangles\tsaved triangles\tadded triangles\n'+table(dif))
write('Routes.tsv','setting\tpaths\tposes\tvertical FOV\tbias\tcomparisons\tchanged\tpeak changed per pose\told detailed\tnew detailed\tnearest transition margin m\tgroup flips\n'+table(row for n in ('Fine','Tight','Wide') for row in read('PathCheck',n)))
write('Notes.txt',"""THE SALT HARP   /   Local Unity review
Unzip the whole folder. Open Index.html in a browser.

The detailed plants stay where they grew. Only the far meshes are combined.
The chosen 15 m grouping matches neighbours with at most 14% variation in
their original switch distances. No extra material or texture. The extra
132,078 vertices and indices cost about 3.78 MiB of raw mesh data before
packaging. Size in VRChat has not been measured here.

25 matching 1280 x 720 camera pairs, before JPEG compression
View    Pixels over 12    Pixels over 48    Mean max RGB channel difference
"""+table(read('Differences'))+"""
Alternating camera tests in milliseconds. Each median uses 15 samples
after 3 warm-ups. The saved column was measured separately after the edit.
Includes GPU readback. Editor work, shadows and reflections can vary.
This does not measure stereo frame rate.
View    Original    Trial    Saved
"""+table(med)+"""
Views.tsv compares 36 separate camera positions. The recorder identifies
which mesh renderers Unity selected. It cannot count draws, overdraw,
instancing savings or GPU time. Selections outside the Salt Harp plants
matched in all 36. The saved scene averaged 340 fewer selected renderers
and 101 extra triangles. The biggest triangle increase was 3,197 at Harp.

Routes.tsv models level of detail along 29 walking paths with three camera
settings, using bounds and distance. Fine is the 15 m layout, Tight is 22 m
and Wide is 34 m. Changed means a plant would use a different detail level
at the same camera position. The last column counts group switches between
consecutive samples on each route. Check actual transitions in a headset.
""")
z=dest/'Salt Harp comparison.zip'
with zipfile.ZipFile(z,'w',zipfile.ZIP_DEFLATED)as archive:
    for f in files:archive.write(dest/f,str(f))
with zipfile.ZipFile(z)as archive:
    assert len(archive.namelist())==79 and archive.testzip() is None
print(z,z.stat().st_size)
