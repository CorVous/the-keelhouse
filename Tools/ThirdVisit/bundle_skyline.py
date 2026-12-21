"""Read only the six known Udon public arrays from the local build. Reject stale, short or misaligned data."""
import re,base64,struct,sys,csv
from pathlib import Path
T=Path(__file__).resolve().parent
O=T/'Output'
def read(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def arrays(d):
 def field(key,typ,fmt):
  name=('skyline'+key).encode('utf-16-le')
  assert d.count(name)==1
  i=d.index(name)+len(name)
  t=d.index('Value'.encode('utf-16-le'),i,i+180)
  assert (typ+'[]').encode('utf-16-le') in d[i:t]
  if fmt:
   match=re.search(rb'\x08(.)\x00\x00\x00\x04\x00\x00\x00',d[t:t+170],re.S)
  else:
   match=re.search(rb'\x06(.)\x00{7}(?=\x0c)',d[t:t+170],re.S)
  assert match,key
  count=match.group(1)[0]
  assert 1<=count<=128
  j=t+match.end()
  if fmt:
   assert d[j+4*count:j+4*count+3]==b'\x05\x07\x05'
   return struct.unpack_from('<'+str(count)+fmt,d,j)
  assert d[j+5*count:j+5*count+4]==b'\x07\x05\x07\x05'
  refs=list(struct.iter_unpack('<BI',d[j:j+5*count]))
  assert all(k==12 for k,v in refs)
  return tuple(v for k,v in refs)
 return [field('Districts','System.Int32','i'),field('Entry','System.Single','f'),field('Exit','System.Single','f'),field('Reduced','UnityEngine.Mesh',None),field('Detailed','UnityEngine.Mesh',None),field('Filters','UnityEngine.MeshFilter',None)]
def decode(folder):
 b=(folder/'Profile.bin').read_bytes()
 match,=re.finditer(rb'[a-zA-Z0-9+/]{50000,}={0,2}',b)
 def integer(pos):return struct.unpack_from('<I',b,pos)[0]
 assert match.start()==104 and integer(100)==len(match.group())
 pos=(match.end()+3)&-4
 count=integer(pos)
 assert len(b)==pos+4+12*count+4
 refs=list(struct.iter_unpack('<iQ',b[pos+4:-4]))
 return arrays(base64.b64decode(match.group(),validate=True)),refs
def table(folder,tag):
 with (folder/(tag+'.tsv')).open(encoding='utf8') as f:
  return {int(q[0]):q[1:] for q in csv.reader(f,delimiter='\t') if q}
def resolve(data,refs,meshes,filters,n):
 from math import isqrt
 assert len(data)==6 and all(len(q)==n for q in data)
 handles=sum(data[3:],())
 assert len(set(handles))==3*n and min(handles)>=0 and max(handles)<len(refs)
 assert len({refs[h] for h in handles})==3*n
 rows=[]
 for i,(district,a,b,r,h,f) in enumerate(zip(*data)):
  near,far=isqrt(int(a)),isqrt(int(b))
  assert 0<near<far and near**2==a and far**2==b
  def mesh(handle):
   layer,num=refs[handle]
   assert layer in (0,1) and num in meshes[layer]
   return meshes[layer][num]
  lo=mesh(r)
  hi=mesh(h)
  assert refs[f][0]==0 and refs[f][1] in filters
  go,obj,layer,num=map(int,filters[refs[f][1]])
  assert go==0 and obj>0 and (layer,num)==refs[h if i<20 else r],i
  rows.append(dict(index=i,district=district,near=near,far=far,full=int(hi[1]),reduced=int(lo[1]),initial='full' if i<20 else 'reduced',detailName=hi[0],reducedName=lo[0]))
 return rows
def write(file,rows):
 with file.open('w',newline='',encoding='utf8') as f:
  out=csv.DictWriter(f,fieldnames=rows[0].keys(),delimiter='\t',lineterminator='\n')
  out.writeheader()
  out.writerows(rows)
def compare(rows,ref):
 assert len(ref)==len(rows)
 return [dict(index=i,district=row['district'],field=k,preview=int(ref[i][k]),package=row[k]) for i,row in enumerate(rows) for k in ('index','district','near','far','full','reduced') if int(ref[i][k])!=row[k]]
def check(rev,n,prior=None):
 loc=O/('Local'+rev)
 data,refs=decode(loc)
 meshes=[table(loc,'Mesh1'),table(loc,'Mesh0')]
 filters=table(loc,'Filter1')
 def test(d):
  rows=resolve(d,refs,meshes,filters,n)
  if prior is not None:
   assert rows[:34]==prior,[(i,a,b) for i,(a,b) in enumerate(zip(rows,prior)) if a!=b]
   last=rows[-1]
   assert [last[k] for k in ('district','near','far','full','reduced','initial')]==[1,1300,1324,52800,8950,'reduced'],last
   assert last['detailName']=='Slings Mending shell' and last['reducedName']=='Reachline 3537',last
  return rows
 rows=test(data)
 for i,sub in enumerate(data):
  bad=list(data)
  bad[i]=sub[:-1]+((sub[-1]+1) if i<3 else sub[0],)
  try:
   assert test(bad)==rows
  except AssertionError:continue
  raise RuntimeError('missed changed field '+str(i))
 ref=read(T/('Evidence/BendWalk/BendWalkDSkyline.tsv' if prior else 'Evidence/AbutRepeat/AbutRepeatDSkyline.tsv'))
 diffs=compare(rows,ref)
 write(loc/'Serialized.tsv',rows)
 if diffs:write(loc/'PreviewDifference.tsv',diffs)
 print(rev,n,'resolved mesh pairs and filters, six negative controls rejected.')
 for q in diffs:print(*q.values())
 return rows,diffs
if __name__=='__main__':
 if not __debug__:raise RuntimeError('Requires Python assertions')
 a,da=check('c4e6611e',34)
 if len(sys.argv)>1:
  b,db=check(sys.argv[1],35,a)
  assert da==db
  print('Original 34 preserved. Mending verified. Same preview differences.')
