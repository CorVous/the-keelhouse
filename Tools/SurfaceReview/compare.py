"""Local orthographic topology comparisons, in the same frame for all three versions."""
from pathlib import Path
import json,struct,gzip,array,math
out=Path('Tools/SurfaceReview/Output')
refs={i:s for s in map(json.loads,open(out/'source.jsonl')) for i in s['ids']}
def table(path):
    out={}
    with gzip.open(path,'rb') as f:
        assert f.read(4)==b'NJD1'
        for _ in range(struct.unpack('<I',f.read(4))[0]):
            n,m,k=struct.unpack('<III',f.read(12))
            sha=f.read(32).hex()
            ids=array.array('H' if n<=65535 else 'I')
            ids.frombytes(f.read(k*ids.itemsize))
            out[sha]=ids
    return out
old=table('Tools/Seventh/Distant.indices.gz')
new=table('Tools/SurfaceReview/Connected.indices.gz')
html=['''<!doctype html><meta charset="utf-8"><title>Keelhouse · Distant geometry</title>
<style>body{margin:0;background:#10252d;color:#e8e4d3;font:17px Segoe UI;padding:36px;width:1200px}
h1{font:37px Georgia;margin:2px 0 12px}p{color:#acd0cc}h2{font:24px Georgia;margin:17px 0 10px}
header,section{display:grid;grid-template-columns:repeat(3,1fr);gap:12px}
header{font-weight:600;padding-top:12px;border-top:1px solid #355663;color:#8cdbcc}
article{background:#18343c;display:flex;flex-flow:column;align-items:center;font:14px Consolas;padding-bottom:10px}
svg{background:linear-gradient(#ffffff08,transparent);width:100%}</style>
<h1>The Keelhouse &nbsp; / &nbsp; Distant geometry</h1>
<p>Orthographic mesh checks, equal framing within each row. Amber marks restored triangles. No materials or occlusion.</p>
<header><span>Authored distant mesh</span><span>Playtest reduction</span><span>Revised reduction</span></header>''']
for key,label in [(1650926974,'East Lock · Meridian walk 4'),(450663637,'Windward · Horn frames'),(1962003351,'Quarter 036 · Foundry bronze'),(617627872,'Quarter 103 · Amber oak')]:
    ref=refs[key];h=ref['sha']
    with open(out/'source.bin','rb') as f:
        f.seek(ref['offset'])
        i,n,m=struct.unpack('<iii',f.read(12))
        points=list(struct.iter_unpack('<fff',f.read(n*12)))
        ix=array.array('I');ix.frombytes(f.read(m*4))
    def project(x,y,z):
        return (z,-x) if key==1650926974 else (x+.4*z,-y+.35*z)
    uv=[project(*p) for p in points]
    xs,ys=zip(*uv)
    scale=min(358/(max(xs)-min(xs)),154/(max(ys)-min(ys)))
    p=['%.2f,%.2f'%(196+scale*(x-(max(xs)+min(xs))/2),91+scale*(y-(max(ys)+min(ys))/2)) for x,y in uv]
    html.append(f'<h2>{label}</h2><section>')
    for panel,t in enumerate([ix,old[h],new[h]]):
        html.append('<article><svg viewBox="0 0 392 182">')
        for k in range(0,len(t),3):
            col='#ffb65a' if panel==2 and k>=len(old[h]) else '#aadbd2'
            html.append(f'<polygon fill="{col}" stroke="{col}" stroke-width=".85" points="{p[t[k]]} {p[t[k+1]]} {p[t[k+2]]}"/>')
        html.append(f'</svg>{len(t)//3:,} triangles</article>')
    html.append('</section>')
(out/'comparison.html').write_text(''.join(html),encoding='utf8')

