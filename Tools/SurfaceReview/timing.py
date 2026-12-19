"""Prepare Fifth's original desktop audit with independent run directories."""
from pathlib import Path
out = Path("Tools/SurfaceReview/Output")
(out/"bench/Output").mkdir(exist_ok=True,parents=True)
for course in ("East","West","South"):
    path=Path("Tools/Fifth/Output")/(course+".cs.txt")
    if not path.exists(): continue
    data=path.read_text(encoding="utf-8-sig")
    assert data.count('Tools/Fifth/Output/')==2
    assert data.count('splits.Count!=198')==1
    assert data.count('if(parts.Count==0)continue;')==1
    data=data.replace('Tools/Fifth/Output/', 'Tools/SurfaceReview/Output/bench/Output/').replace('splits.Count!=198','splits.Count!=199')
    data=data.replace('if(parts.Count==0)continue;', '''if(parts.Count==0)continue;
  if(parts.Sum(p=>(int)p.GetIndexCount(0))!=m.GetIndexCount(0))throw new Exception("Missing faces in "+m.name);''')
    (out/(course+".cs.txt")).write_text(data,encoding="utf8")
audit=Path("Tools/Fifth/audit.py").read_text(encoding='utf-8-sig')
assert audit.count('base=Path("Tools/Fifth")')==1
(out/"audit.py").write_text(audit.replace('base=Path("Tools/Fifth")','base=Path("Tools/SurfaceReview/Output/bench")'),encoding="utf8")
