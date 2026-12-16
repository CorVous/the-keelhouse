from pathlib import Path
import shutil,html
root=Path(__file__).parent
dst=Path("Concepts/Keelhouse")/"Nursery crossing"
dst.mkdir(parents=True,exist_ok=True)
body="""<!doctype html><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1">
<title>Nursery crossing / Keelhouse</title><style>body{background:#11202a;color:#f2e6cd;font:18px system-ui;margin:4%}main{display:grid;grid-template-columns:1fr 1fr;gap:1rem}h2{margin:2em 0 .5em}figure{margin:0}img{width:100%}figcaption{margin:.4rem 0;color:#cbb591}@media(max-width:820px){main{display:block}}</style>
<h1>Nursery crossing</h1><p>The south arch now faces the boardwalk. The bench sits beside it and the two shells curve around their stair galleries.</p>"""
for line in (root/"Views.tsv").read_text(encoding="utf-8-sig").splitlines():
 name=html.escape(line.split("\t")[0])
 if name.startswith("Pool"):continue
 body+="<h2>"+name+"</h2><main>"
 for f,caption in [("Before","Before"),("Saved","Saved in Unity")]:
  img=f+name+".jpg"
  shutil.copyfile(root/"Output"/f/(name+".jpg"),dst/img)
  body+=f'<figure><a href="{img}"><img loading="lazy" src="{img}" alt="{caption}"></a><figcaption>{caption}</figcaption></figure>'
 body+="</main>"
(dst/"Index.html").write_text(body,encoding="utf8")
