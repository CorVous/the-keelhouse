"""Restore the control shader text for Steady.cs.txt, keeping all Unity assets intact."""
import hashlib
from pathlib import Path
import subprocess

out = Path("Tools/Tenth/Output")
out.mkdir(parents=True, exist_ok=True)
for source, name, digest in (
    ("Works.shader", "StillWBefore", "95ace12cb46aa964e1037970c1c63c2e0be2b984cd4cd47a9460d6e455af15f4"),
    ("KeelSurface.cginc", "StillSBefore", "ca2340c7fa6e99752a6447af34ae7b193e7d61cd8d209768f5c0cf1645648a76"),
):
    data = subprocess.check_output(["git", "show", f"eb1ce2b1:Assets/Nightjar/{source}"])
    assert hashlib.sha256(data).hexdigest() == digest
    path = out / (name + ".txt")
    if path.exists():
        assert path.read_bytes() == data
    else:
        path.write_bytes(data)
    print(path)
