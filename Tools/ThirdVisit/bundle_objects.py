"""Read public Unity scene references and geometry counts from our own SDK output, with bounded-memory streaming."""
from bundle_inspect import *
from collections import Counter
class Cursor:
 def __init__(self,source):
  self.block=iter(source)
  self.i=0
  self.buf=b''
 def take(self,pos,length):
  out=bytearray()
  assert pos>=self.i
  while pos+length>self.i:
   if not self.buf:
    n,self.buf=next(self.block)
    assert n==self.i
   stop=min(pos+length-self.i,len(self.buf))
   if stop>pos-self.i:out.extend(self.buf[max(pos-self.i,0):stop])
   self.i+=stop
   self.buf=memoryview(self.buf)[stop:]
  assert len(out)==length
  return out
def objects(s,start,total):
 prefix=s.take(start,48)
 version,meta,length,data=struct.unpack_from('>I8xIQQ',prefix,8)
 print('serialized file',start,version,meta,length,data,flush=True)
 assert version==22 and length==total and 0<meta<32*1024**2 and data>=meta+48
 f=io.BytesIO(s.take(start+48,meta))
 assert name(f)=='2022.3.22f1'
 platform,tree,n=packet(f,'<iBi')
 assert tree and platform==19 and n<2048
 types=[]
 for i in range(n):
  cls,strip,idx=packet(f,'<iBh')
  if cls==114:f.read(16)
  f.read(16)
  nodes,size=packet(f,'<ii')
  assert 0<nodes<100000 and 0<size<1000000
  f.seek(nodes*32+size,1)
  deps,=packet(f,'<i')
  assert 0<=deps<20000
  f.seek(4*deps,1)
  types.append(cls)
 count,=packet(f,'<i')
 assert 0<count<1000000
 print('objects',count,flush=True)
 batches=[]
 for i in range(count):
  f.seek((f.tell()+3)&-4)
  ref,offset,length,ty=packet(f,'<QQIi')
  cls=types[ty]
  assert offset+data+length<=total
  if cls in (1,33,43) or cls==114 and length>100000:
   batches.append((start+data+offset,ref,length,cls))
 print(Counter(t[-1] for t in batches),flush=True)
 return sorted(batches)
def scan(rev):
 out=O/('Local'+rev)
 token='skylineDistricts'.encode('utf-16-le')
 keys=[base64.b64encode(b' '*k+token)[(4*k+2)//3:-3] for k in range(3)]
 with path(rev).open('rb') as f:
  h=header(f)
  assert h[3]==path(rev).stat().st_size
  files=h[-1]
  with (T/'Evidence/Camber/BendSaved/Fit.tsv').open(encoding='utf-8-sig') as roster:
   bends={q['name']:int(q['id']) for q in csv.DictReader(roster,delimiter='\t')}
  captured=set()
  c=Cursor(blocks(f,files[1][0]+files[1][1]))
  found=[]
  for index,(start,total,_,title) in enumerate(files[:2]):
   print(title)
   meshes=[];filters=[];objectsByName={}
   for offset,ref,length,cls in objects(c,start,total):
    if cls==114 and length>16<<20:continue
    data=c.take(offset,length if cls==114 else min(length,360))
    if cls==114:
     if any(key in data for key in keys):
      print('controller',offset,length,ref,'field size', [m.span() for m in re.finditer(rb'[a-zA-Z0-9+/]{50000,}',data)])
      found.append((index,ref))
      (out/'Profile.bin').write_bytes(data)
    if cls==1:
     count,=struct.unpack_from('<I',data)
     pos=8+count*12
     if pos+4>len(data):continue
     n,=struct.unpack_from('<I',data,pos)
     if n>len(data)-pos-4:continue
     value=data[pos+4:pos+4+n].decode('utf8','replace')
     if any(w in value.lower() for w in ('mending','quarter ','slings ','long view','district','horizon','keelhouse','distance','across -','gossamer','skyline')):
      objectsByName[ref]=value
    if cls==33:
     assert length==24
     filters.append((ref,*struct.unpack_from('<iQiQ',data)))
    if cls==43:
     n,=struct.unpack_from('<I',data)
     if n>210:continue
     value=data[4:4+n].decode('utf8','replace')
     pos=4+((n+3)&-4)
     subs,=struct.unpack_from('<I',data,pos)
     if subs!=1:continue
     first,count,topology,base,minindex,verts=struct.unpack_from('<6I',data,pos+4)
     if topology!=0 or count%3:continue
     bounds=struct.unpack_from('<6f',data,pos+28)
     if value in bends:
      key=bends[value]
      assert key not in captured and length<8*1024**2
      captured.add(key)
      tail=c.take(offset+len(data),length-len(data))
      (out/f'Bend{key}.bin').write_bytes(data+tail)
      print('walk',key,count//3,verts,length,flush=True)
     meshes.append((ref,value,count//3,verts,*bounds))
   for tag,rows in [('Mesh',meshes),('Filter',filters),('GameObject',objectsByName.items())]:
    with (out/(tag+str(index)+'.tsv')).open('w',encoding='utf8',newline='') as w:
     csv.writer(w,delimiter='\t',lineterminator='\n').writerows(rows)
  print('matched',found,flush=True)
  assert len(found)==1 and found[0][0]==1
  assert captured==set(range(6)),captured
if __name__=='__main__':scan(sys.argv[1])
