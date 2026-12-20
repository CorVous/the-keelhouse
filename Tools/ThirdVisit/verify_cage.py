from pathlib import Path
import csv, gzip, re, collections, hashlib
T=Path('Tools/ThirdVisit')
O=T/'Output'
def rows(file):
 with (O/file).open(encoding='utf-8-sig') as stream:
  return list(csv.DictReader(stream,delimiter='\t'))
def peak(records,col):
 return max(float(r[col]) for r in records)
def unique(records,cols,expected):
 assert len(records)==len({tuple(r[c] for c in cols.split()) for r in records})==expected
def bindings():
 p=Path('Assets/Nightjar/Keelhouse/Transit/KeelCounterlift.cs')
 a=p.with_suffix('.asset')
 def guid(x):
  return re.search(r'^guid: ([a-f0-9]+)',Path(str(x)+'.meta').read_text(),re.M)[1]
 program=Path('Assets/SerializedUdonPrograms')/(guid(a)+'.asset')
 for item in [p,program]:
  assert guid(item) in a.read_text()
 for scene,n in [('Keelhouse',13),('Keelhouse Trials',2)]:
  d=Path(f'Assets/Scenes/{scene}.unity').read_bytes()
  assert all(d.count(guid(x).encode())==n for x in (p,a,program))
  print(scene,n,'lift source, asset and compiled program references')
 bytecode=gzip.decompress(bytes.fromhex(re.search('serializedProgramCompressedBytes: ([a-f0-9]+)',program.read_text())[1])).replace(b'\0',b'')
 # UdonSharp does not retain the name of the void helper. Verify emitted references.
 for symbol in [b'IsPlayerGrounded',b'GetTrackingData',b'TeleportTo',b'previousOpen',b'waiting',b'__lcl_inner_UnityEngineBoxCollider',b'__lcl_outer_UnityEngineBoxCollider',b'BoxCollider.__set_center',b'CrossedSill']:
  assert symbol in bytecode,symbol
 print('Saved Udon symbols checked',hashlib.sha256(program.read_bytes()).hexdigest())
def checks():
 for group in ['CageBefore','CageFinalTrial','CageSaved']:
  edges=rows(group+'/Sides.tsv')
  portals=rows(group+'/Entries.tsv')
  unique(edges,'Tower Car Height Side Lane Jump',2080)
  unique(portals,'Tower Car Height Floor Lane Direction',936)
  escaped=sum(int(r['OffDeck']) for r in edges)
  print(group,'escaped',escaped,'of',len(edges),'open',sum(int(r['Pass']) for r in portals),'of',len(portals))
  assert escaped==(2080 if group=='CageBefore' else 0)
  assert all(int(r['Pass']) for r in portals)
 for group in ['CagePilotLateBefore','CagePilotLateTrial','CagePilotContactTrial','CagePilotSoftTrial','CageLateSaved']:
  records=rows(group+'/Entries.tsv')
  print(group,'failed',sum(1-int(r['Pass']) for r in records),'of',len(records))
  for hz in [30,72]:
   print(hz,'Hz max stationary adjustment',peak([r for r in records if int(r['Hz'])==hz and not float(r['Pace'])],'MaxStep'))
 unique(records,'Tower Car Level Lane Height Hz Pace Delay X',29016)
 assert all(int(r['Pass']) and not int(r['Air']) for r in records)
 for file in ['EarlyContact','GroundedTrial','GroundedSplit','Trips']:
  data=rows('LiftRide/'+file+'.tsv')
  print(file,len(data),'trips',sum(int(r['Frames']) for r in data),'samples','max spatial error',peak(data,'MaxError'),'max vertical',peak(data,'Vertical') if 'Vertical' in data[0] else 'not split','rejected',sum(int(r['Fail']) for r in data))
 unique(data,'Tower Car Rate VR',156)
 print('Horizontal pose displacement',peak(data,'HorizontalWrite'))
 print('Jump frames',sum(int(r['JumpFrames']) for r in data),'max yaw error',peak(data,'MaxYaw'),'join error',peak(data,'MidJoinError'),'misses',sum(int(r['Miss']) for r in data))
 assert all(not int(r['Fail']) for r in data)
if __name__=='__main__':
 checks()
 bindings()

