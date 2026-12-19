from pathlib import Path
p=Path(__file__).parent
for k in ['Before','Trial','Install','Live']:
    s=(p/'Copper.cs.txt').read_text(encoding='utf-8-sig').replace('tag="Test"',f'tag="{k}"')
    if k in ['Trial','Install']:
        s=s.replace('// GENERATE','''for(int j=0;j<4;j++)Make(local[j],j==3?sources[j]:new[]{sources[j][0],groups[j].GetLODs()[0].renderers.Single().GetComponent<MeshFilter>()},false,j==3);
Make(distant[0],new[]{local[0]},true,false);
Make(distant[1],local.Skip(1).ToArray(),true,false);''')
    if k=='Install':s=s.replace('bool install=false','bool install=true')
    (p/'Output'/('Copper'+k+'.cs.txt')).write_text(s,encoding='utf8')
