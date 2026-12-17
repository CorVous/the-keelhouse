"""Replay the water portion of Daywatch against the original slot-by-slot updates."""
import subprocess
from pathlib import Path

base = Path("Tools/Tenth")
source = "Assets/Nightjar/Keelhouse/Landfall/KeelDaywatch.cs"
previous = subprocess.check_output(["git", "show", "d0a6e12f:" + source]).decode().replace("\r", "")
current = Path(source).read_text()
test = (base / "WaterPalette.cs.txt").read_text()
for version, text in (("Prior", previous), ("Shared", current)):
    update = text[text.index("float brightness="):text.index("\n        }\n\n        private void OnDisable")]
    init = text[text.index("adjusted = new MaterialPropertyBlock();"):text.index("            ready = true;")]
    test = test.replace("$" + version + "Update", update.replace("SkyGlobals.", "Shader."))
    test = test.replace("$" + version + "Init", init)
assert "$" not in test
(base / "Output/DayPalette.cs.txt").write_text(test, newline="\n")
