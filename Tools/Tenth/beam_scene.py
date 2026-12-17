"""Verify the sole shadow resolution edit and construct the scene version for Git."""
from pathlib import Path
import hashlib
import re
import subprocess
import sys

scene="Assets/Scenes/Keelhouse.unity"
out=Path("Tools/Tenth/Output")
key=b"--- !u!108 &1787983410\n"
previous=b"    m_Resolution: -1\n"
applied=b"    m_Resolution: 1\n"

def modify(data,old,new):
    assert data.count(key)==1
    start=data.index(key)
    end=data.index(b"\n--- !u!",start)
    light=data[start:end]
    assert light.count(old)==1 and b"\n  m_Type: 1\n" in light
    assert b"\n  m_Shadows:\n    m_Type: 2\n" in light
    assert b"\n    m_Strength: 0.82\n" in light
    return data[:start]+light.replace(old,new)+data[end:]

def git(*args):
    return subprocess.check_output(["git",*args])

source=git("show","47af1280:"+scene)
target=modify(source,previous,applied)
before=out/"BeamBefore.unity"
after=Path(scene).read_bytes()
if before.exists():
    local=before.read_bytes()
    assert hashlib.sha256(local).hexdigest()=="c1eead1ab08111df3b1cffcc3af6eab7352218f3dfeabe4a9f70ed53bcc158a2"
    assert modify(local,previous,applied)==after
else:
    assert after==target
assert modify(target,applied,previous)==source
print("Verified one soft shadow resolution change. Local scene SHA-256",hashlib.sha256(after).hexdigest())
if "--stage-scene" in sys.argv:
    assert git("show","HEAD:"+scene)==git("show",":"+scene)==source
    blob=subprocess.check_output(["git","hash-object","-w","--stdin"],input=target).decode().strip()
    subprocess.run(["git","update-index","--cacheinfo",f"100644,{blob},{scene}"],check=True)
    assert git("show",":"+scene)==target
    print("Staged only the resolution in the Git scene.")
if "--committed" in sys.argv:
    assert git("show","HEAD:"+scene)==target
