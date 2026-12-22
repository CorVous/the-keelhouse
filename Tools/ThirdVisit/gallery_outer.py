from gallery_fit import *
out=[];coords=[]
for line in (o/'Roster.tsv').read_text(encoding='utf-8-sig').splitlines():
    key=line.split('\t')[0]
    v=read(key)
    d,count,edits=fit(v)
    x=v['pos'].astype(float)
    common=pairs(x,x,True)
    diff=[(i,j) for i,j in common if not np.array_equal(v['rgba'][i,0],v['rgba'][j,0])]
    for i,j in diff:coords.append([key,i,j,*x[[i,j]].flatten().tolist()])
    out.append([key,len(v),len(edits),len(common),len(diff)])
assert len(out)==38
print('combined',np.sum([r[1:] for r in out],0))
print(sorted(out,key=lambda z:-z[-1])[:6])
(o/'Outer.tsv').write_text('mesh\tfaces\tmatchingVerts\tcoincident\tcontrast\n'+''.join('\t'.join(map(str,r))+'\n' for r in out),encoding='utf8')
(o/'Planes.tsv').write_text(''.join('\t'.join(map(str,r))+'\n' for r in coords),encoding='utf8')
