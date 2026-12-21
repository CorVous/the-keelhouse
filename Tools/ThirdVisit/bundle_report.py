"""Record size and scene checks independently of the SDK's callback for this local revision."""
from pathlib import Path
import datetime as dt, hashlib, re, shutil, sys
from bundle_inspect import header,path,O,T
from bundle_skyline import check,read
from bundle_course import compare
from bundle_walk import check as walk

def package(rev):
 loc=O/('Local'+rev)
 report=(loc/'LocalBundle.txt').read_text(encoding='utf-8-sig').splitlines()
 def value(key):
  v,=[line[len(key)+1:] for line in report if line.startswith(key+' ')]
  return v
 def utc(v):return dt.datetime.fromisoformat(v.rstrip('Z')+'+00:00')
 start=value('Local build')
 done=value('Finish')
 p=path(rev)
 stamp=int(value('Timestamp'))
 stat=p.stat()
 assert abs(stat.st_mtime_ns//100+621355968000000000-stamp)<=1
 when=dt.datetime.fromtimestamp(stat.st_mtime,dt.timezone.utc)
 assert utc(start)<=when<=utc(done)
 assert value('Clean')=='True'
 with p.open('rb') as f:
  v,g,ed,size,files=header(f)
  assert size==stat.st_size and ed=='2022.3.22f1'
  f.seek(0)
  sha=hashlib.sha256()
  while block:=f.read(1048576):sha.update(block)
 assert p.stat().st_mtime_ns==stat.st_mtime_ns
 if rev=='c4e6611e':
  original=(T/'Evidence/Bundlec4e6611e/Windows.txt').read_text(encoding='utf-8-sig')
  assert 'SHA256 '+sha.hexdigest().upper() in original and size==630862805
  print('Old package agrees with the archived date, length and hash.',size)
  return
 offset=int((loc/'Offset.txt').read_text(encoding='utf-8-sig').strip())
 log=Path('Music/Lockwater/Studio/HopEditor.log')
 with log.open('rb') as f:
  f.seek(offset)
  text=f.read().decode('utf-8',errors='ignore')
 assert 'Keelhouse arrival prepared' in text
 results=re.findall(r'Build Finished, Result: ([\w ]+)',text)
 warnings=sorted(set(re.findall(r"Shader Unsupported: '(Nightjar/[^'\r\n]+)' - All subshaders removed",text)))
 print('Build log',results,warnings)
 lines=['B14 / Local Windows SDK build. No upload.',value('Revision'),'Assets/Scenes/Keelhouse.unity, StandaloneWindows64',
        'Start UTC '+start,'Modified UTC '+when.isoformat(),'Completed UTC '+done,
        'SHA256 '+sha.hexdigest().upper(),f'UnityFS {v}, {g}, {ed}',
        f'Windows v6 599956850 bytes. Previous local package 630862805 bytes.',
        f'SDK, on disk and container size {size} bytes. Delta from v6 {size-599956850:+d}, delta from previous {size-630862805:+d}.',
        f'Remaining under 1000000000 bytes {1000000000-size}. SDK callback Complete. Clean True.',
        'Unity log Build Finished results '+str(results),
        'Nightjar stripped subshader warnings '+str(warnings),
        'This is a size and serialization check. In-client loading and shader variants are unverified.']
 print('\n'.join(lines[6:10]))
 (loc/'Windows.txt').write_text('\n'.join(lines)+'\n',encoding='utf8')
 assert size<10**9 and value('UnderDecimalGB')=='True'
def archive(rev):
 base='c4e6611e'
 a,da=check(base,34)
 b,db=check(rev,35,a)
 assert da==db
 for token in (base,rev):
  walk(token,token==base)
  compare(token)
  loc=O/('Local'+token)
  dest=T/'Evidence'/('Bundle'+rev)/('Control' if token==base else 'Candidate')
  dest.mkdir(parents=True,exist_ok=True)
  for file in ('Serialized.tsv','PreviewDifference.tsv','Walk.tsv','Route.tsv'):
   shutil.copyfile(loc/file,dest/file)
  if token==rev:shutil.copyfile(loc/'Windows.txt',dest.parent/'Windows.txt')
if __name__=='__main__':
 if not __debug__:raise RuntimeError('Requires assertions')
 if sys.argv[1]=='package':package(sys.argv[2])
 elif sys.argv[1]=='archive':archive(sys.argv[2])
 else:raise ValueError('package or archive')
