"""Check camera selections including object multiplicities, then build a small local report."""
from pathlib import Path
from collections import Counter
from zipfile import ZipFile, ZIP_DEFLATED
from shutil import copyfile
p=Path('Tools/SaltReach/Output')
dest=Path('Concepts/Keelhouse/The Long Splice')
dest.mkdir(parents=True,exist_ok=True)
def read(path):
    return [l.split('\t') for l in (p/path).read_text(encoding='utf-8-sig').splitlines()]
def inventory(phase):
    stock=read(phase+'/Stock.tsv')
    visible={view:[stock[int(i)] for i in indices.split(',')] for view,indices in read(phase+'/Visible.tsv')}
    for view,n,cost in read(phase+'/Cost.tsv'):
        assert len(visible[view])==int(n) and sum(int(r[4]) for r in visible[view])==int(cost)
    return visible
a=inventory('Before')
b=inventory('After')
assert a.keys()==b.keys()
near='Splice The long splice'
far='Splice - distant strands'
def identity(rows):
    return Counter((r[1],near if r[2]==far else r[2],r[16]) for r in rows)
def tally(rows):
    return sum(int(r[4]) for r in rows)
data=['Location\tBefore\tAfter\tSaved']
for k in a:
    assert identity(a[k])==identity(b[k]),k
    saved=tally(a[k])-tally(b[k])
    assert saved==65916*sum(r[2]==far for r in b[k])
    data.append(f'{k}\t{tally(a[k])}\t{tally(b[k])}\t{saved}')
print(*data,sep='\n')
assert tally(a['Harp'])-tally(b['Harp'])==65916
assert all(int(pixels)==0 for _,pixels,*_ in read('Pixels.tsv'))
(dest/'Counts.tsv').write_text('\n'.join(data)+'\n',encoding='utf8')
files=['Counts.tsv']
for key,path in [('Braid','Trial/FarThread'),('Harp','After/Harp'),('Gallery','Trial/FarGallery')]:
    copyfile(p/(path+'.jpg'),dest/(key+'.jpg'))
    files.append(key+'.jpg')
page="""<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>The Long Splice</title><style>
body{margin:4vw auto;width:min(94%,980px);background:#14262b;color:#f1e5d1;font:17px/1.55 system-ui}
h1{font:normal clamp(42px,6vw,68px) Georgia;margin:.25em 0}img{width:100%}
p{max-width:67ch}small,a{color:#e7b479}table{border-collapse:collapse;width:100%;font-variant-numeric:tabular-nums}
td,th{padding:4px;text-align:right;border-bottom:1px solid #496064}td:first-child,th:first-child{text-align:left}
@media(max-width:650px){table{font-size:12px}}
</style><small>KEELHOUSE &nbsp; / &nbsp; UNITY EDITOR STUDY</small>
<h1>The Long Splice</h1>
<p>Three strands of flax cross the upper walk. At arm’s length you can follow each twist. From across the ship, a lighter model carries the same three colours from end to end.</p>
<img src="Braid.jpg" alt="Original blue, cream and rust braid over a timber support">
<img src="Gallery.jpg" alt="The cable along the gallery">
<h2>Looking back from Salt Harp</h2>
<img src="Harp.jpg" alt="Salt Harp approach facing the dial">
<p>Unity selected 65,916 fewer triangles in this view. The full braid stays on the near route. Both versions use the same material and the original collision stays in place.</p>
<p>The counts include obscured surfaces on selected meshes. They exclude extra rendering passes and do not measure headset frame time. The ten paired colour checks used 1280 × 720 images in a single frame. Geometry counts below come from a separate set of sixteen cameras at a detail bias of two.</p>
<table><tr><th>Camera</th><th>Before</th><th>After</th><th>Saved</th></tr>"""
for row in data[1:]:
    name,*numbers=row.split('\t')
    page+='<tr><td>'+name+'</td>'+''.join(f'<td>{int(n):,}</td>' for n in numbers)+'</tr>'
page+='</table><p><a href="Counts.tsv">Camera data</a></p></html>'
(dest/'Index.html').write_text(page,encoding='utf8')
files.append('Index.html')
archive=dest/'The Long Splice.zip'
with ZipFile(archive,'w',ZIP_DEFLATED) as z:
    for name in files:
        z.write(dest/name,name)
with ZipFile(archive) as z:
    assert z.testzip() is None and z.namelist()==files
