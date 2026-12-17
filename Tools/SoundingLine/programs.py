from pathlib import Path
import re,gzip,subprocess,hashlib,struct
root=Path("Assets/Nightjar/Keelhouse/Tide")
D=Path("Tools/SoundingLine/Output")
def guid(path):return re.search(rb'guid: (\w+)',Path(str(path)+".meta").read_bytes())[1].decode()
def prog(name):return Path("Assets/SerializedUdonPrograms")/(guid(root/(name+".asset"))+".asset")
def unpack(raw):return gzip.decompress(bytes.fromhex(re.search(rb'serializedProgramCompressedBytes: ([a-f0-9]+)',raw)[1].decode()))
def get(path):return subprocess.check_output(['git','show','HEAD:'+path.as_posix()])
names=['KeelTide','KeelWash']

def verify():
 files=[]
 for name in names:
  p=prog(name)
  old=unpack((D/p.name).read_bytes())
  raw=unpack(p.read_bytes())
  assert (root/(name+'.cs')).read_bytes()!=(D/(name+'.cs')).read_bytes()
  assert raw!=old and b'WaterLevel'in raw.replace(b'\0',b''),name
  assert b'SetGravityStrength'not in raw.replace(b'\0',b'')
  if name=='KeelTide':
   for value in [96.,-105.9,3220.,6.]:
    assert struct.pack('<f',value)in raw,(name,value)
  for path in [root/(name+'.cs'),root/(name+'.asset'),p]:
   files.append(path.as_posix()+' '+hashlib.sha256(path.read_bytes()).hexdigest())
  print(name,len(old),len(raw))
 return '\n'.join(files)
if __name__=='__main__':(D/'Programs.ok').write_text(verify())
