"""Check just four fields changed. Reproduce the contribution without session-only SDK serialization."""
import hashlib,subprocess,difflib
from pathlib import Path
root=Path(__file__).resolve().parents[2]
out=Path(__file__).parent/'Output'
path='Assets/Scenes/Keelhouse.unity'
before=(out/'BeforeLip.unity').read_bytes()
after=(root/path).read_bytes()
sha=lambda x:hashlib.sha256(x).hexdigest()
assert sha(before)=='8b8b2273d23a436fa0fe1fd557b10bce2a6955178fb13a1379b57dfea3e816b9'
base=subprocess.check_output(['git','cat-file','blob','0b532491:'+path],cwd=root)
def stage(data):
    start=data.index(b'--- !u!82 &577759145\n')
    end=data.index(b'--- !u!',start+1)
    original=data[start:end]
    assert sha(original)=='98b194767947cd9007b3018779f35ed3ef9a34f031e503f9ce295caf4d07846d'
    result=original
    for a,b in [('m_Volume: 0.125','m_Volume: 0.064'),('m_Pitch: 1.21','m_Pitch: 0.74916'),('DopplerLevel: 1','DopplerLevel: 0'),('MinDistance: 7','MinDistance: 2.25')]:
        assert result.count((a+'\n').encode())==1
        result=result.replace((a+'\n').encode(),(b+'\n').encode())
    return data[:start]+result+data[end:],list(difflib.unified_diff(original.decode().splitlines(),result.decode().splitlines(),lineterm=''))
expected,diff=stage(before)
print(sha(expected),sha(after))
assert expected==after
isolated,_=stage(base)
(out/'LipScoped.unity').write_bytes(isolated)
(Path(__file__).parent/'Evidence/LipChange.txt').write_text('High lip 577759145\nOnly these four fields changed in the editor scene.\n'+'\n'.join(diff)+'\n',encoding='utf8')
