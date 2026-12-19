from pathlib import Path
import sys, csv
out=Path(__file__).parent/'Output'
def tris(tag):
    s=(out/('Throat'+tag+'.bin')).read_bytes()
    return [s[i:i+36] for i in range(0,len(s),36)]
base=set(tris('Before'))
tag=sys.argv[1]
t=tris(tag)
r=list(csv.reader((out/('Throat'+tag+'.hits')).open(),delimiter='\t'))
new=[row for row in r if t[int(row[0])] not in base or t[int(row[1])] not in base]
print('Contacts',len(r),'involving a modified triangle',len(new),'area',round(sum(float(row[2]) for row in new),5))
for row in new[:6]:print(*row)
(out/('Throat'+tag+'.delta')).write_text(''.join('\t'.join(row)+'\n' for row in new))
