from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
def read(path):return path.read_text(encoding='utf-8-sig')
tag=sys.argv[1]
assert tag in ['FootPreview','FootSave','FootSaved','FootReview']
fit=read(t/'FootFit.cs.txt')
if tag=='FootSave':out=fit.replace('string tag="FootTrial"','string tag="FootSave"')
else:
    raw=read(o/('Roots.cs.txt' if tag=='FootReview' else 'FootView.cs.txt'))
    raw=raw.replace('Output/FootView','Output/'+tag).replace('Output/Roots','Output/'+tag)
    a=raw.index(' var feetScenes')
    raw=raw[:a]+read(t/'Grove.cs.txt').split('var pics=')[0]+raw[a:]
    if tag=='FootPreview':
        raw=raw[:raw.index('var report="')]+fit.replace('string tag="FootTrial"','string tag="FootPreview"').replace('// preview','foreach(var kv in copies){kv.Value.name=src[kv.Key].name;kv.Key.sharedMesh=kv.Value;}\n var run=RunCourse();System.IO.File.WriteAllText(directory+tag+".txt",run.ToString());return run;')
    out=raw
(o/(tag+'.cs.txt')).write_text(out,encoding='utf-8')

