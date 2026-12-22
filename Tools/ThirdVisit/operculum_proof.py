import sys
def fit(s,preview):
 mark='  undoShore=(Action)type.GetMethod("DivideShore",methods)'
 assert s.count(mark)==1
 if preview:
  src=read(t/'Costs/OperculumFit.cs.txt').replace('internal static void PrepareMending(KeelDistance driver','void PrepareMending(Nightjar.KeelDistance driver131').replace('driver.','driver131.')
  call=src+'\n  PrepareMending(previewSky,batches);'
 else:
  call='  skyType.GetMethod("PrepareMending",methods).Invoke(null,new object[]{previewSky,batches});'
 s=s.replace(mark,call+'\n'+mark)
 old='nSky!=beforeBanks99+14||previewSky.skylineDistricts.Skip(beforeBanks99).Any(x=>x!=242)'
 assert s.count(old)==1
 s=s.replace(old,'nSky!=beforeBanks99+15||previewSky.skylineDistricts.Skip(beforeBanks99).Take(14).Any(x=>x!=242)||previewSky.skylineDistricts[nSky-1]!=1')
 restore='   if(previewSky.skylineDistricts[j]==242){'
 assert s.count(restore)==1
 return s.replace(restore,'   if(previewSky.skylineDistricts[j]==1){previewSky.skylineFilters[j].sharedMesh=previewSky.skylineReduced[j];continue;}\n'+restore)
if __name__=='__main__':
 from caliper import *
 preview='installed' not in sys.argv
 body=read(t/'Costs/Operculum.cs.txt')
 body=body[:body.index(' void Inspect127')]+read(t/'Costs/OperculumProof.cs.txt')
 name='OperculumProof' if preview else 'OperculumInstalled'
 emit(name,body)
 path=o/(name+'.cs.txt')
 s=fit(read(path),preview).replace('1920,1080','960,540')
 path.write_text(s,encoding='utf8')
