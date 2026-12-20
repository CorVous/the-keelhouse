from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'SeatWays.cs.txt').read_text(encoding='utf-8-sig').replace('SeatWays','SeatTwin')
s=s.replace('var origBuffers=', 'var seatRestore=new Dictionary<MeshFilter,Mesh>();var origBuffers=')
i=s.index(' foreach(var g in gs){')
s=s[:i]+(t/'SeatTwin.cs.txt').read_text(encoding='utf-8-sig')+s[i:]
s=s.replace('foreach(var kv in origBuffers)kv.Key.sharedMesh=kv.Value;', 'foreach(var kv in origBuffers)kv.Key.sharedMesh=kv.Value;foreach(var kv in seatRestore)kv.Key.sharedMesh=kv.Value;')
assert s.count('seatRestore')==3
(o/'SeatTwin.cs.txt').write_text(s,encoding='utf-8')

