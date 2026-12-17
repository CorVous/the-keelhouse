"""Generate a Unity replay for ferry movement and station checks on private test objects."""
from pathlib import Path
import re
import subprocess
import sys

root = Path("Tools/Tenth")
target = Path("Assets/Nightjar/Keelhouse/Transit/KeelCrossing.cs")
stage = sys.argv[1]
assert stage in ("Base", "Shared")
if stage == "Base":
    text = subprocess.check_output(["git", "show", "2b08c123:" + target.as_posix()]).decode().replace("\r", "")
else:
    text = target.read_text()

body = text[text.index("private float clock;"):text.index("// Translate the tracking")]
body = body.replace("private ", "")
body = re.sub(r"(float|bool) (\w+);", r"\1 \2=default;", body)
body = body.replace("VRCPlayerApi p=Networking.LocalPlayer;", "").replace("if(!Utilities.IsValid(p))return;", "")
body = body.replace("Networking.GetServerTimeInSeconds()", "now").replace("Time.deltaTime", "elapsed")
body = body.replace("p.GetPosition()", "probe").replace("seats.Length", "seatCount")
body = body.replace("seats[i].riding", "CheckSeat(i)")
body = body.replace("launches[i].position=", "moves++;launches[i].position=")
body = body.replace("Vector3 a=gate.localPosition;", "reads++;Vector3 a=gate.localPosition;")
body = body.replace("winches[i].volume=", "soundWrites++;volume[i]=").replace("winches[i].pitch=", "pitch[i]=")
assert "Networking." not in body and "TeleportTo" not in body and "seats[" not in body
replay = (root / "CrossingReplay.cs.txt").read_text().replace("$SAMPLE", body).replace("$RUN", stage)
(root / "Output/CrossingTest.cs.txt").write_text(replay, newline="\n")
