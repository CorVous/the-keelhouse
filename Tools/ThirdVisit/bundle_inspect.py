"""Read only the Keelhouse SDK-produced local UnityFS scene. Never calls the SDK or writes to its output."""
from pathlib import Path
import lzma,struct,io,sys,csv,base64,re
T=Path(__file__).resolve().parent
O=T/'Output'
def packet(f,fmt):
 return struct.unpack(fmt,f.read(struct.calcsize(fmt)))
def name(f):
 a=bytearray()
 for _ in range(256):
  x=f.read(1)
  if x==b'\0':return a.decode('ascii')
  assert x
  a.extend(x)
 raise ValueError('long name')
def align(f):
 f.seek((f.tell()+15)&-16)
def directory(raw,limit):
 out=bytearray()
 f=io.BytesIO(raw)
 def run(n):
  if n==15:
   while True:
    v,=packet(f,'B')
    n+=v
    if v!=255:break
  return n
 while f.tell()<len(raw):
  c,=packet(f,'B')
  n=run(c>>4)
  out.extend(f.read(n))
  if f.tell()==len(raw):break
  off,=packet(f,'<H')
  assert 0<off<=len(out)
  for _ in range(4+run(c&15)):
   out.append(out[-off])
   assert len(out)<=limit
 assert len(out)==limit
 return io.BytesIO(out)
def header(f):
 assert name(f)=='UnityFS'
 version,=packet(f,'>I')
 assert version==8
 game=name(f)
 editor=name(f)
 total,size,limit,flags=packet(f,'>QIII')
 assert flags==0x243 and 0<size<65536 and 0<limit<65536
 align(f)
 index=directory(f.read(size),limit)
 index.read(16)
 count,=packet(index,'>I')
 assert count==1
 unpacked,packed,codec=packet(index,'>IIH')
 assert codec&63==1
 n,=packet(index,'>I')
 assert n==3
 files=[]
 for _ in range(n):
  begin,size,kind=packet(index,'>QQI')
  leaf=name(index)
  assert begin+size<=unpacked
  files.append((begin,size,kind,leaf))
 assert sum(row[1] for row in files)==unpacked
 align(f)
 assert packed+f.tell()==total
 return version,game,editor,total,files
def path(rev):
 report=(O/f'Local{rev}/LocalBundle.txt').read_text(encoding='utf-8-sig').splitlines()
 assert report[0].startswith('Revision '+rev) and report[-1]=='Complete'
 p=Path(next(x for x in report if x.startswith('Bundle '))[7:])
 assert p.suffix=='.vrcw' and p.name.lower().startswith("scene-standalonewindows64-keelhouse-")
 assert p.stat().st_size==int(next(x[7:] for x in report if x.startswith('Length ')))
 return p
def blocks(f,stop):
 props=f.read(5)
 assert len(props)==5
 k=props[0]
 assert k<225
 dic=int.from_bytes(props[1:],'little')
 assert 0<dic<=1<<28
 decoder=lzma.LZMADecompressor(format=lzma.FORMAT_RAW,filters=[dict(id=lzma.FILTER_LZMA1,lc=k%9,lp=k//9%5,pb=k//45,dict_size=dic)])
 target=0
 while target<stop:
  data=f.read(131072) if decoder.needs_input else b''
  assert data or not decoder.needs_input
  part=decoder.decompress(data,max_length=min(1048576,stop-target))
  if not part:continue
  yield target,part
  target+=len(part)
