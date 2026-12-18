"""Run from Nightjar. Emit a temporary Unity statement file under Tools/Tenth/Output."""
from pathlib import Path
import sys

base = Path("Tools/Tenth")
out = base / "Output"
out.mkdir(exist_ok=True)
task = sys.argv[1]
assert task in ("Check", "Pace", "Reverse", "Desktop")
source = (base / "DesktopSweep.cs.txt").read_text()
cut = source.index(' mode("Variant");') + len(' mode("Variant");')
end = source.rindex("}finally{")
prefix = source[:cut].replace("var originalBeds=new", """var origBuffers=new Dictionary<MeshFilter,Mesh>();
var buffers=new Dictionary<Mesh,Mesh>();long vertices=0;
var originalBeds=new""")
suffix = source[end:].replace("}finally{", """}finally{
 foreach(var kv in origBuffers)kv.Key.sharedMesh=kv.Value;""").replace("return new{scene.isDirty", "return new{vertices,formats=buffers.Count,same=origBuffers.All(kv=>kv.Key.sharedMesh==kv.Value),scene.isDirty")
setup = (base / "Streams.cs.txt").read_text()
if task == "Check":
    trial = (base / "StreamsCheck.cs.txt").read_text()
elif task == "Desktop":
    trial = ' setStreams("Variant");\n' + source[cut:end].replace('"Desk','"SplitDesk')
else:
    trial = (base / "StreamsPace.cs.txt").read_text()
    if task == "Reverse":
        trial = trial.replace("var times=", "Array.Reverse(seq);Array.Reverse(modes);var times=")
        trial = trial.replace("SplitClocks.tsv","SplitReverseClocks.tsv").replace("SplitPace.tsv","SplitReverse.tsv")
code = "\n".join((prefix, setup, trial, suffix))
(out / ("Streams"+task+".cs.txt")).write_text(code, newline="\n")
