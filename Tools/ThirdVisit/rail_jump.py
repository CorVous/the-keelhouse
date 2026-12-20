"""Make a Unity replay of actual railway sampling, replacing only player, seat-state,
clock, audio and pointer/gate outputs. Work from Nightjar. No changes to the scene."""
from pathlib import Path
import re,sys
T=Path('Tools/ThirdVisit')
src=Path('Assets/Nightjar/Keelhouse/Transit/KeelRailway.cs').read_text(encoding='utf-8-sig')
def part(a,b):return src[src.index(a):src.index(b,src.index(a))]
fields=part('private int[] leg;','private Vector3 Chord').replace('private ','')
fields=fields.replace('KeelPassenger[] benches;', 'bool[] benches;')
fields=re.sub(r'(\w+)(\[\])? (\w+);',r'\1\2 \3=default;',fields)
functions=part('private Vector3 Chord','void Start()').replace('private ','')
init=part('segment=new','walkOn=cars[0]')+'walkOn=validSeats;benches=new bool[count*4];\n'+part('leg=new','Sample();')
body=part('private bool ProtectRider()', '\n }\n}').replace('private ','')
body=body.replace('Networking.GetServerTimeInSeconds()', 'now').replace('Time.deltaTime','dt')
body=body.replace('var player=Networking.LocalPlayer;', '').replace('Utilities.IsValid(player)','true').replace('player.GetPosition()', 'probe').replace('].riding',']')
body=body.replace('player.IsUserInVR()', 'vr').replace('player.GetRotation()', 'head').replace('player.GetTrackingData(VRCPlayerApi.TrackingDataType.Origin)','room')
body=body.replace('player.TeleportTo(','Send(').replace('VRC_SceneDescriptor.SpawnOrientation.AlignRoomWithSpawnPoint','true').replace('VRC_SceneDescriptor.SpawnOrientation.Default','false')
body=re.sub(r'\s*passengers\[.*?;', ' throw new Exception("Seat setup");',body)
body=body.replace('motor[i].volume=', 'volume[i]=').replace('motor[i].pitch=', 'pitch[i]=')
body=body.replace('gates[i].localPosition=new Vector3(0,0,2.26f*open);','doors[i]=2.26f*open;').replace('pointers[j].localRotation=','pointers[j]=')
assert 'Networking.' not in body and 'TeleportTo' not in body and body.count("Send(")==2
kind=sys.argv[1]
assert kind in ['Pilot','Family']
script=(T/'RailJump.cs.txt').read_text().replace('$FIELDS',fields).replace('$MATH',functions).replace('$INIT',init).replace('$SAMPLE',body).replace('$RUN',kind)
(T/'Output'/('RailJump'+kind+'.cs.txt')).write_text(script)

