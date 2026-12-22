"""Replay the production lift source with an injected server clock and tracking samples.
The clock, player, motor and audible outputs are substitutes. Unity executes the actual
travel, ride selection and door math on disposable transforms. Run from Nightjar.
"""
from pathlib import Path
import re
T=Path("Tools/ThirdVisit")
src=Path("Assets/Nightjar/Keelhouse/Transit/KeelCounterlift.cs").read_text(encoding="utf-8-sig")
body=src[src.index("private int last"):src.rindex("\n }")].replace('private ','').replace('public ','')
body=re.sub(r'^    (?:float|int) \w+;',lambda m:m[0][:-1]+'=0;',body,flags=re.M)
body=body.replace('p.IsPlayerGrounded()','grounded')
body=body.replace('Networking.LocalPlayer','true').replace('Networking.GetServerTimeInSeconds()','server').replace('Time.time','now').replace('Time.deltaTime','interval')
body=body.replace('Utilities.IsValid(p)','p').replace('Utilities.IsValid(inner)','inner!=null').replace('Utilities.IsValid(outer)','outer!=null').replace('!inner!=null','inner==null').replace('!outer!=null','outer==null')
body=body.replace('p.GetPosition()','pos').replace('p.GetVelocity().y','vy').replace('p.IsUserInVR()','vr').replace('p.GetRotation()','head')
body=body.replace('p.GetTrackingData(VRCPlayerApi.TrackingDataType.Origin)','room')
body=body.replace('p.TeleportTo(', 'Send(').replace('VRC_SceneDescriptor.SpawnOrientation.AlignRoomWithSpawnPoint','true').replace('VRC_SceneDescriptor.SpawnOrientation.Default','false')
body=body.replace('motors[i].volume=', 'volume[i]=').replace('motors[i].pitch=', 'pitch[i]=')
body=re.sub(r'riders\[(.*?)\].LiftLanding\((true|false)\);', r'Bell(\1,\2);', body)
assert 'Networking.' not in body and 'p.Get' not in body and 'Utilities.' not in body and body.count('Send(')==2
script=(T/'LiftRide.cs.txt').read_text().replace('$BODY',body)
(T/'Output/LiftRide.cs.txt').write_text(script)

