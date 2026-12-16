"""Package the nine saved-scene views for an offline ferry test."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

src = Path('Tools/BasinRun/Output/Saved')
dest = Path('Concepts/Keelhouse/Ferry Trials')
dest.mkdir(exist_ok=True, parents=True)
shots = [
    ('Spawn', 'From spawn', 'Look for the two tall lifts beside the small pool.'),
    ('Start', 'Between the lifts', 'Go through the gap and out along the wooden pier.'),
    ('Pier', 'Board on foot', 'Wait for the gate to clear. Walk onto the boat and stay standing for the first run.'),
    ('West', 'Leaving the quay', 'During acceleration, look sideways and behind you. Check for a forced turn or a sudden slide. Stop if you feel uncomfortable.'),
    ('Cabin', 'Try a seat', 'Click a seat on the way back. Each ferry has six places. Try standing up again after docking.'),
    ('Return', 'Across the basin', 'Walk off at the far landing. Check both seams underfoot and watch the other ferry arrive.'),
    ('Relief', 'Water exit', 'Swim down beside the dock and come back up the submerged ramp between the handrails. Check whether you can walk out without jumping.'),
    ('Course', 'With a friend', 'Have a second person join mid-crossing. Compare the boat position and gates, then ride together and check for drift.'),
    ('Plan', 'The whole route', 'The original trials are at left. The new crossing runs right from the lifts to the small return pier.'),
]
page = """<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Keelhouse Needle · Ferry trials</title>
<style>
body{background:#092e36;color:#fff6dc;font:17px/1.5 system-ui;margin:5vw auto;width:min(92%,1120px)}
h1{font:normal clamp(36px,6vw,82px)/1 Georgia;margin:.3em 0}
p{max-width:64ch;margin:.4em 0 1em}a,small{color:#f7bc74}small{letter-spacing:.15em}
main{display:grid;gap:28px 20px;grid-template-columns:repeat(auto-fit,minmax(min(100%,310px),1fr));margin-top:38px}
figure{margin:0;border-top:1px solid #568583;padding-top:12px}img{display:block;width:100%;margin-bottom:14px}
h2{font:normal 24px Georgia;margin:.2em 0}figcaption{color:#c3dbd9;font-size:16px}
</style><small>KEELHOUSE NEEDLE &nbsp; / &nbsp; WINDOWS</small><h1>Ferry trials</h1>
<p>Two boats cross 190 metres of water. Each waits 12 seconds at the dock and crosses in 30 seconds. If you miss one, the next departure is 42 seconds later.</p>
<p><a href="https://vrchat.com/home/world/wrld_00000000-0000-0000-0000-000000000000">Open in VRChat</a> &nbsp; · &nbsp; Private world</p>
<main>"""
for i, (key, label, note) in enumerate(shots, 1):
    file = key + '.jpg'
    (dest / file).write_bytes((src / file).read_bytes())
    page += f'<figure><a href="{file}"><img alt="{label}" src="{file}"></a><small>{i:02d}</small><h2>{label}</h2><figcaption>{note}</figcaption></figure>'
page += '</main><hr><p>Unity editor views. Open any image for a closer look. If something goes wrong, note which end you left from, whether you were walking or seated, and what you saw.</p></html>'
(dest / 'Index.html').write_text(page, encoding='utf8')
archive = dest / 'Ferry Trials.zip'
files = ['Index.html'] + [key + '.jpg' for key, _, _ in shots]
with ZipFile(archive, 'w', ZIP_DEFLATED) as z:
    for name in files:
        z.write(dest / name, name)
with ZipFile(archive) as z:
    assert z.namelist() == files and z.testzip() is None
print(archive, archive.stat().st_size)
