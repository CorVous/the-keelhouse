from pathlib import Path
t=Path('Tools/Tenth')
v=(t/'Views.tsv').read_text(encoding='utf8').strip().splitlines()
out=[l for l in v]
for line in v:
 n,*arr=line.split()
 a,b,c,d,e,f,fov=map(float,arr)
 out.append('\t'.join(map(str,['Reverse'+n,a,b,c,2*a-d,2*b-e,2*c-f,fov])))
out.extend((t/'Output/Rail.tsv').read_text(encoding='utf8').strip().splitlines())
out.extend('\t'.join(l.split())for l in(t/'Shore.tsv').read_text(encoding='utf8').strip().splitlines())
out.extend((t.parent/'Railspan/Views.tsv').read_text(encoding='utf8').strip().splitlines())
assert len(out)==len({l.split()[0]for l in out})and all(len(l.split('\t'))>=8 for l in out)
(t/'Traverse.tsv').write_text('\n'.join(out)+'\n',encoding='utf8',newline='\n')
print(len(out))
