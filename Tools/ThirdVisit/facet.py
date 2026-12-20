from pathlib import Path
t=Path(__file__).resolve().parent
file=t/'Output'/'FacetD.cs.txt'
src=file.read_text(encoding='utf-8-sig')
assert src.count('splits.Count!=199')==1 and src.count('!=985177')==2
start=src.index(' {\n  results.Clear();')
end=src.index(' }finally{scope?.Dispose()')
body=(t/'Costs/FacetCost.cs.txt').read_text()
top=(t/'Costs/Turn.cs.txt').read_text().splitlines()[0]+'\n'+body[:body.index('  var labels=')]
bottom=body[body.index(' }finally{\n  foreach(var pair in folded)'):]
setup="""  if(folded.Count!=61||folded.Values.Sum(x=>x.changed.vertexCount)!=218634)throw new Exception("Facet selection");
  Fold("Facet");
"""
file.write_text(src[:start]+top+setup+src[start:end]+bottom+src[end:],encoding='utf8')
