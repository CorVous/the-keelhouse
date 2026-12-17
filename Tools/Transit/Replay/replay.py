"""Run with python -B. Only the offline test outputs are written."""
from pathlib import Path
import re, struct, json, sys, subprocess, os
here = Path(__file__).resolve().parent
project = here.parents[2]
sys.path.insert(0, str(project/'Tools/Range'))
from verify import split

def guid(name):
    path = project/f'Assets/Nightjar/Keelhouse/Transit/{name}.cs.meta'
    return re.search(rb'^guid: (\w+)', path.read_bytes(), re.M)[1]

def lines(scene):
    docs = split((project/'Assets/Scenes'/f'{scene}.unity').read_bytes())
    train, seat = guid('KeelRailway'), guid('KeelPassenger')
    def owner(doc):
        return int(re.search(rb'm_GameObject: \{fileID: (\d+)',doc)[1])
    def name(go):
        return re.search(rb'  m_Name: (.*)',docs[1,go])[1].strip().decode()
    def ids(data):
        return list(map(int, re.findall(rb'  - \{fileID: (\d+)',data)))
    def children(tid):
        tr = docs[4,tid]
        go = owner(tr)
        if b'm_IsActive: 1' in docs[1,go]:
            yield go
            for child in ids(tr.split(b'm_Children:')[1].split(b'm_Father')[0]):
                yield from children(child)
    scripts = [v for (cls,_),v in docs.items() if cls == 114]
    seats = {owner(s) for s in scripts if seat in s}
    for s in scripts:
        if train not in s: continue
        def field(key):
            return re.search(rb'(?m)^  '+key+rb': *(.*(?:\r?\n  - .*)*)',s)[1].rstrip()
        cars = ids(field(b'cars'))
        for tid in cars:
            names = sorted(name(g) for g in children(tid) if g in seats)
            assert len(names)==4 and 'Seat A' in names, (scene,tid,names)
        points = re.findall(rb'{x: ([^,]+), y: ([^,]+), z: ([^}]+)}',field(b'route'))
        starts = bytes.fromhex(field(b'starts').decode())
        row = dict(title=scene+' '+name(owner(s)), count=len(cars),
                   route=[list(map(float,p)) for p in points],
                   starts=[v for v, in struct.iter_unpack('<i',starts)],
                   clock=[float(x) for x in re.findall(rb'  - ([0-9.]+)',field(b'clock'))],
                   period=float(field(b'period')), offset=float(field(b'offset')),
                   stopCount=int(field(b'stopCount')))
        assert len(row['clock'])==len(row['starts'])==row['stopCount']*2+1
        assert row['starts'][-1]==len(points)-1 and row['clock'][-1]==row['period']
        assert len(ids(field(b'gates')))==len(ids(field(b'motor')))==len(cars)
        assert len(ids(field(b'pointers')))==row['stopCount']*2
        yield row

def crossing(scene):
    docs = split((project/'Assets/Scenes'/f'{scene}.unity').read_bytes())
    script = guid('KeelCrossing')
    s, = [v for (cls,_),v in docs.items() if cls==114 and script in v]
    def field(name):
        return re.search(rb'(?m)^  '+name+rb': *(.*(?:\r?\n  - .*)*)',s)[1]
    def ids(name):
        return [int(i) for i in re.findall(rb'fileID: (\d+)',field(name))]
    def rotation(t):
        return list(map(float,re.search(rb'm_LocalRotation: \{x: (.*?), y: (.*?), z: (.*?), w: (.*?)\}',t).groups()))
    piers = re.findall(rb'{x: ([^,]+), y: ([^,]+), z: ([^}]+)}',field(b'piers'))
    assert len(piers)==4
    for name,n in [(b'launches',2),(b'bars',4),(b'shores',4),(b'drums',2),(b'winches',2),(b'seats',12)]:
        refs = ids(name)
        assert len(refs)==len(set(refs))==n and all(refs)
    assert all(guid('KeelPassenger') in docs[114,seat] for seat in ids(b'seats'))
    rotations=[]
    for tid in ids(b'launches'):
        while tid:
            t=docs[4,tid]
            assert b'm_LocalScale: {x: 1, y: 1, z: 1}' in t
            x,y,z,w = rotation(t)
            if tid in ids(b'launches'):
                assert x==z==0
                rotations.append([y,w])
            else:
                assert x==y==z==0 and abs(w)==1
            tid=int(re.search(rb'm_Father: \{fileID: (\d+)',t)[1])
    return dict(title=scene, piers=[list(map(float,p)) for p in piers],rotations=rotations)

if __name__=='__main__':
    data = [r for scene in ('Keelhouse','Keelhouse Trials') for r in lines(scene)]
    assert len(data)==6
    out = here/'Output'
    out.mkdir(exist_ok=True)
    (out/'routes.json').write_text(json.dumps(data))
    (out/'ferries.json').write_text(json.dumps([crossing(scene) for scene in ('Keelhouse','Keelhouse Trials')]))
    subprocess.run(['dotnet','run','--configuration','Release'],cwd=here,check=True,
                   env=dict(os.environ,DOTNET_CLI_HOME=str(out),DOTNET_NOLOGO='1',
                            DOTNET_CLI_TELEMETRY_OPTOUT='1'))
