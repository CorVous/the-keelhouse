"""Run from Nightjar after UdonSharp compilation. No scene or SDK writes."""
from pathlib import Path
import gzip
import math
import re

root = Path('Assets')
transit = root / 'Nightjar/Keelhouse/Transit'
source = transit / 'KeelRailway.cs'


def guid(path):
    return re.search(r'^guid: ([a-f0-9]+)', Path(str(path)+'.meta').read_text(), re.M)[1]


def check_bindings(source, expected, required):
    asset = source.with_suffix('.asset')
    program = root / 'SerializedUdonPrograms' / (guid(asset)+'.asset')
    for path, field in ((source, 'sourceCsScript'), (program, 'serializedUdonProgramAsset')):
        assert re.search(field+r': \{[^}]*guid: '+guid(path), asset.read_text()), path
    for title in ('Keelhouse', 'Keelhouse Trials'):
        raw = (root / 'Scenes' / (title+'.unity')).read_bytes()
        counts = [raw.count(guid(p).encode()) for p in (source, asset, program)]
        assert counts == [expected]*3, (title, counts)
        print(title, counts[0], source.stem, 'script, asset and compiled program references')
    compressed = re.search(r'serializedProgramCompressedBytes: ([a-f0-9]+)', program.read_text())[1]
    bytecode = gzip.decompress(bytes.fromhex(compressed)).replace(b'\0', b'')
    for method in (b'GetTrackingData', b'IsUserInVR', b'TeleportTo', *required):
        assert method in bytecode, (method, 'missing from saved Udon program')
    print('Compiled tracking and transport symbols found for', source.stem)


def check_motion():
    # Catch accidental return to avatar-relative yaw or a second unconditional pose write.
    code = re.sub(r'//[^\n]*|\s+', '', source.read_text())
    vr = code.split('if(player.IsUserInVR()){', 1)[1].split('}else{', 1)[0]
    assert 'player.GetTrackingData(VRCPlayerApi.TrackingDataType.Origin)' in vr
    assert 'player.TeleportTo(origin.position+(dest-feet),origin.rotation,VRC_SceneDescriptor.SpawnOrientation.AlignRoomWithSpawnPoint,true)' in vr
    assert 'GetRotation' not in vr and code.count('player.TeleportTo(') == 2
    assert 'if(!seated&&overDeck&&(atFloor||jumping))' in code
    # Model a walk around a turnaround with room-scale offsets.
    # World XZ is represented by a complex number. Player feet are never the room centre.
    for room in (0j, .72-.5j, -1.5+1.8j):
        origin = 3000-1100j
        feet = origin+room
        deck = feet
        prev = 1+0j
        last = feet
        local = 0j
        for frame in range(1, 721):
            yaw = math.pi*frame/720
            rot = complex(math.cos(yaw), math.sin(yaw))
            walk = .001*prev
            room += walk
            feet += walk
            local += (feet-last)/prev
            dest = deck + 38*(rot-1) + rot*local
            origin += dest-feet
            feet = origin+room
            assert abs(feet-dest) < 1e-8
            assert abs(local-.001*frame) < 1e-8
            last, prev = dest, rot
    print('Standing VR branch and 2,160 modelled steps passed. Headset testing still required.')


if __name__ == '__main__':
    check_motion()
    check_bindings(source, 3, (b'ProtectRider',))
    check_bindings(transit/'KeelCrossing.cs', 1, (b'Contact', b'Travel'))
