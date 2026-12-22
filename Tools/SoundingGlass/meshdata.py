"""Unity mesh reader from the Keelhouse Spool survey."""
from pathlib import Path
import re
proj=Path(__file__).resolve().parents[2]
def bodies(path):
 b=(proj/path).read_bytes()
 headers=list(re.finditer(rb'(?m)^--- !u!(\d+) &(-?\d+)',b))
 for j,m in enumerate(headers):
  if m[1]!=b'43':continue
  yield int(m[2]),b[m.start():headers[j+1].start() if j+1<len(headers) else len(b)]
def number(d,k):
 i=d.index(k+b': ')+len(k)+2
 return int(d[i:d.index(b'\n',i)])
def get(d,k):
 i=d.index(k+b': ')+len(k)+2
 return bytes.fromhex(d[i:d.index(b'\n',i)].decode('ascii'))
def parse(d):
 desc=d[:d.index(b'm_IndexBuffer:')]
 md=d[d.index(b'm_VertexData:'):d.index(b'_typelessdata:')]
 n=number(md,b'm_VertexCount');size=number(md,b'm_DataSize');stride=size//n
 fmt=number(desc,b'm_IndexFormat')
 indices=get(d,b'm_IndexBuffer')
 raw=get(d,b'_typelessdata')
 assert size==len(raw) and fmt in [0,1]
 ch=re.findall(rb'stream: (\d+)\s+offset: (\d+)\s+format: (\d+)\s+dimension: (\d+)',md)
 fields=','.join(f'{i}-{int(o)}-{int(f)}-{int(c)}' for i,(s,o,f,c)in enumerate(ch) if int(c))
 simple=desc.count(b'indexCount:')==1 and not any(number(desc,k) for k in [b'firstByte',b'baseVertex',b'firstVertex',b'topology',b'm_MeshCompression']) and b'm_BindPose: []'in desc and b'shapes: []'in desc and b'channels: []'in desc and n*stride==size and b'stream: 1' not in md and fields.startswith('0-0-0-3')
 return n,stride,fmt,indices,raw,fields,simple
