from pathlib import Path
d=Path(__file__).resolve().parent/'Output'
def tab(name):return [r.split('\t')for r in (d/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
survey={r[0]:r for r in tab('Survey')}
gs=tab('Groups')
groups={i:(g,j) for g in gs for j,l in enumerate(g[6:]) for i in l.split(':')[1].split(',')}
def wanted(k,name):
 attr=survey[k]
 if attr[3]!='True' or attr[8]!='False' or attr[15]!='False' or 'TexCoord3' in attr[2]:return False
 if k in groups:
  g,j=groups[k]
  if len(g)!=8 or j!=1 or g[7]!='0:'+k or g[3]!='None' or g[4]!='False':return False
 return name.startswith(('Root profile','Reef profile','Bank s','Horizon detail'))or name.endswith(' stockade')
a=[r for r in tab('Input') if wanted(r[0],r[1])]
(d/'Targets.tsv').write_text(''.join('\t'.join(r)+'\n'for r in a))
print(len(a),sum(int(r[2])for r in a))
