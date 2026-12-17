from verify import tab,choices,d,views,trial
from collections import Counter
import zipfile,json,shutil
newpart={r[3]:r for r in tab('Standard/Parts')}
oldpart={(r[5],r[6]):r for r in tab('Input')if int(r[0].split('_')[0]) in choices and not r[0].endswith('_-1')}
def sample(mode):
 stock=tab(mode+'/Stock')
 costs={r[0]:list(map(int,r[1:])) for r in tab(mode+'/Cost')}
 result={}
 for key,ids in tab(mode+'/Visible'):
  others=Counter()
  sub={};tri=0
  for id in ids.split(','):
   a=stock[int(id)]
   if a[6].endswith('/Trusses.asset'):
    assert mode=='After' and a[1]=='The high and low gates'
    r=newpart[a[3]];index=tuple(r[:2])
    assert int(a[4])==int(r[9])-int(r[8])and index not in sub
    sub[index]=int(r[2])
   elif (a[3],a[6])in oldpart:
    assert mode=='Before'
    r=oldpart[a[3],a[6]]
    i,j=r[0].split('_')
    assert int(a[4])==int(r[8])and i not in sub
    sub[i]=int(j)
   else:
    others[tuple(a[1:])]+=1
    continue
   tri+=int(a[4])
  assert [sum(others.values())+len(sub),sum(int(x[3])*n for x,n in others.items())+tri]==costs[key]
  result[key]=(others,tri,sub,costs[key])
 return result
a=sample('Before');b=sample('After')
assert a.keys()==b.keys() and len(a)==115
stats={}
for k,(other,t,g,all0)in a.items():
 o,h,s,all1=b[k]
 assert other==o,(k,len(other-o),len(o-other))
 stats[k]=[t,h,t-h,len(g),len(s),*all0,*all1]
print('views',len(a),'saved',sum(r[2]for r in stats.values()),'decreased',sum(r[2]>0 for r in stats.values()),'increased',sum(r[2]<0 for r in stats.values()))
print('harp',stats['Harp'],'outside',stats['Offshore'],'largest rise',min((r[2],k)for k,r in stats.items()))
for mode in ('Standard','Wide'):
 for key,delta,added,n,strong in trial(mode):
  if mode=='Standard':
   r=stats['Pier'+key]
   assert r[2]==delta and r[4]-r[3]==added,(key,r,delta,added)
data=tab('Saved/Attributes')
print('attributes',*[sum(int(r[i])for r in data)for i in (2,3,4)])
p=d.parent
dest=p.parents[1]/'Concepts/Keelhouse/Salt walks'
dest.mkdir(exist_ok=True)
files=[]
def save(name,text):
 f=dest/name
 f.write_text(text,encoding='utf-8')
 files.append(f)
def tsv(name,title,arr):
 save(name,title+'\n'+''.join('\t'.join(map(str,line))+'\n'for line in arr))
tsv('Cameras.tsv','View\tOld timber triangles\tNew timber triangles\tSaved triangles\tOld timber renderers\tNew timber renderers\tOriginal renderers\tOriginal triangles\tFinal renderers\tFinal triangles',[(k,*r)for k,r in stats.items()])
from timings import times
tsv('Timings.tsv','Run\tCamera\tBefore median ms\tAfter median ms\tMedian paired change ms\tMedian absolute deviation of changes ms\tFaster pairs',[(mode,*r)for mode in ('Timing','Steady')for r in times(mode)])
all_rows=[]
rows=[]
for mode in ('Standard','Wide'):
 checks={r[0]:r[1:]for r in trial(mode)}
 for name,r in checks.items():all_rows.append([mode,name,*r])
 shots=[('Harp','The way in'),('Last','The outer sluice'),('Dune0','The Dune crossing'),('Gauge1','Up the gauging stairs'),('EastSalt1','East brine walk'),('Slot','Return gauge'),('Near','Red sails at water level'),('Dusk','At the storm shelter'),('Heights','The salt pans'),('Basin','The fan from above')] if mode=='Standard' else [('Road','The fork'),('Salt1','Facing the dome'),('Dike','The western channel'),('Basin','The upper edge')]
 for key,title in shots:
  name=mode+key
  for v in ('Before','After'):
   file=dest/v/(name+'.jpg')
   file.parent.mkdir(exist_ok=True)
   shutil.copyfile(d/mode/v/(key+'.jpg'),file)
   files.append(file)
  saving,extra,n,strong=checks[key]
  suffix=' · 110° wide test' if mode=='Wide' else ''
  desc=f'{title}{suffix} · {saving:,} fewer timber triangles and {extra:+} renderers. {n:,} pixels changed by more than 12 colour levels.'
  rows.append([name,title+suffix,desc])
tsv('Pixels.tsv','Test\tView\tSaved triangles\tExtra renderers\tPixels over 12\tPixels over 48',all_rows)
save('Index.html',(p/'Index.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows,ensure_ascii=False)))
save('Notes.txt',f"""KEELHOUSE   /   THE SALT WALKS
Unity 2022.3.22f1   ·   16 December 2026

Open Index.html in the extracted folder. The original and proposed detail groups were rendered in the same editor frame at 1280 by 720. The images are JPEGs. The pixel test used the original 8-bit frame data. The 110 degree views use a bias of two with doubled timber thresholds to reproduce a bias of one for the affected walks only.

Eleven crossings now use 35 local sections. The upper surface beneath the individual boards, all colliders and the swim exits stay in place. The original and saved meshes have the same triangles, vertex colours, normals and grain coordinates at each of three detail levels. Matching corners share storage. Different levels may meet on neighbouring sections. Look for changes in the rails and the brightness of the deck, particularly from high above.

At Salt Harp, looking inward, the full scene changes from {stats['Harp'][6]:,} to {stats['Harp'][8]:,} selected triangles with {stats['Harp'][4]-stats['Harp'][3]} additional visible timber renderers. Across 115 cameras, {sum(r[2]>0 for r in stats.values())} selected fewer triangles, {sum(r[2]==0 for r in stats.values())} were unchanged and {sum(r[2]<0 for r in stats.values())} selected more.

Timings.tsv reports editor render times including readback. The first run used 18 alternating pairs per camera. A second run used 40 alternating pairs with a full extra settling frame after switching versions. Negative paired changes favour the local sections. Results can vary with rendering order and other activity on the computer.\n\nExtra renderers have a CPU cost. Triangle counts alone cannot predict headset frame time. Actual performance, stereo transitions and upload size remain to be tested.
""")
z=dest/'Salt walks.zip'
with zipfile.ZipFile(z,'w',zipfile.ZIP_DEFLATED)as out:
 for f in files:out.write(f,f.relative_to(dest).as_posix())
with zipfile.ZipFile(z)as check:
 assert len(check.namelist())==33 and check.testzip()is None
print(z,z.stat().st_size)
