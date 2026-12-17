from pathlib import Path
import sys,subprocess,re
target=Path('Assets/Nightjar/Keelhouse/Transit/KeelRailway.cs')
root=Path('Tools/Tenth')
kind=sys.argv[1]
assert kind in ('Before','After','Base','Shared')
revision = {'Before': 'ae92ad54', 'After': '8bddeebf', 'Base': '2b08c123'}.get(kind)
src = subprocess.check_output(['git','show',revision+':'+target.as_posix()]).decode().replace('\r','') if revision else target.read_text()
def block(a,b):return src[src.index(a):src.index(b,src.index(a))]
fields=block('private int[] leg;','private Vector3 Chord').replace('private ','')
fields=re.sub(r'^\s*KeelPassenger\[\].*;','',fields,flags=re.M)
fields=re.sub(r'(\w+)(\[\])? (\w+);',r'\1\2 \3=default;',fields)
functions=block('private Vector3 Chord','void Start()').replace('private ','')
init=block('segment=new','walkOn=cars[0]')+'walkOn=true;\n'+block('leg=new','Sample();')
body=block('private void Sample()', '\n }\n}').replace('private ','')
body=body.replace('Networking.GetServerTimeInSeconds()', 'now').replace('Time.deltaTime','dt').replace('ProtectRider()', 'protect')
body=body.replace('var player=Networking.LocalPlayer;', '').replace('Utilities.IsValid(player)','true').replace('player.GetPosition()', 'probe')
body=re.sub(r'for\(int b=0;b<4;b\+\+\).*?seated=true;', 'seated=occupied;',body)
body=body[:body.index('if(moved){')]+'''if(moved){moves++;probe=dest;}
                }
            }
            '''+body[body.index('if(nextCar!=i)'):]
body=re.sub(r'\s*passengers\[.*?;', '',body)
body=body.replace('motor[i].volume=', 'volumeWrites++;volume[i]=').replace('motor[i].pitch=', 'pitchWrites++;pitch[i]=')
body=body.replace('gates[i].localPosition=new Vector3(0,0,2.26f*open);','{doorWrites++;doors[i]=2.26f*open;}').replace('gates[i].localPosition.z','doors[i]')
body=body.replace('pointers[j].localRotation=','pointers[j]=')
body=body.replace('car.SetPositionAndRotation(position,rotation);','{writes++;car.SetPositionAndRotation(position,rotation);}')
assert 'Networking.' not in body and 'TeleportTo' not in body
functions=functions.replace('int span=Mathf.Min','chords++;int span=Mathf.Min')
script=(root/'RailReplay.cs.txt').read_text().replace('$FIELDS',fields).replace('$MATH',functions).replace('$INIT',init).replace('$SAMPLE',body).replace('$RUN',kind)
if kind in ('Base', 'Shared'):
    # Only disposable transforms and local arrays are modified in the replay.
    script = script.replace('||scene.isDirty', '')
(root/'Output/Replay.cs.txt').write_text(script,newline='\n')
