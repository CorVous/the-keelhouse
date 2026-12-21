"""Generate proposed plank coordinates for disposable material tests. Run from Nightjar."""
from pathlib import Path
import sys, csv, hashlib
T=Path(__file__).resolve().parent
O=T/'Output'/'Grain'
census=list(csv.DictReader((O/'Census.tsv').open(),delimiter='\t'))
files=sorted({x['Shader'] for x in census if int(x['Kind']) in (41,43) and float(x['Max'])>=1024})
inc=Path('Assets/Nightjar/DeckGrain.cginc')
assert len(files)==10,files
def convert(s):
    assert s.count('UNITY_VERTEX_OUTPUT_STEREO')==1 and 'TEXCOORD7' not in s
    s=s.replace('UNITY_VERTEX_OUTPUT_STEREO','float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO')
    for a,b,t in [('o.uv=a.uv;','o.acrossBoard=frac(a.uv.y/64)*64;','i.uv'),('o.deck=a.deck;','o.acrossBoard=frac(a.deck.y/64)*64;','i.deck'),('f.deck=v.deck;','f.acrossBoard=frac(v.deck.y/64)*64;','f.deck')]:
        if a in s:
            assert s.count(a)==1 and s.count('DeckGrain(_MainTex,'+t+')')==1
            return s.replace(a,a+b).replace('DeckGrain(_StageOak,f.deck)','DeckGrain(_StageOak,f.deck,f.acrossBoard)').replace('DeckGrain(_MainTex,'+t+')','DeckGrain(_MainTex,'+t+','+t[0]+'.acrossBoard)')
    raise ValueError
def fine(s):
    assert s.count('float footprint=')==1
    return s.replace('sampler2D surface, float4 q)', 'sampler2D surface, float4 q, float acrossBoard=-128.0)').replace('fwidth(q.y)*','acrossWidth*').replace('    float footprint=', '''    float acrossWidth=fwidth(q.y);
    // For high board numbers interpolate a second coordinate modulo 64.
    // Retain the original gradients for continuous strips and at a wrap.
    float origin=round((q.y-acrossBoard)/64)*64;
    float2 fineSlope=float2(ddx(acrossBoard),ddy(acrossBoard));
    if(q.y>=1024 && acrossBoard>=0 && abs(q.w-42)>.45 && abs(q.y-origin-acrossBoard)<.008){
        // Mirrored oak repeats every two tiles. Keep the board hash above.
        across=frac(acrossBoard);
        uv.y=acrossBoard*.186+2*frac(origin*.093)+key.y;
        dx.y=fineSlope.x*.186;
        dy.y=fineSlope.y*.186;
        acrossWidth=abs(fineSlope.x)+abs(fineSlope.y);
    }
    float footprint=''')
def gen():
    manifest=[]
    for p in [inc]+[Path(x) for x in files]:
        data=p.read_bytes()
        assert not (O/(p.name+'.old')).exists() or data==(O/(p.name+'.old')).read_bytes()
        (O/(p.name+'.old')).write_bytes(data)
        src=data.decode('utf-8').replace('\r\n','\n')
        new=(fine if p==inc else convert)(src)
        if '\r\n' in data.decode('utf-8'):new=new.replace('\n','\r\n')
        (O/(p.name+'.new')).write_bytes(new.encode('utf-8'))
        manifest.append(str(p.as_posix())+'\t'+hashlib.sha256(data).hexdigest()+'\t'+hashlib.sha256(new.encode('utf-8')).hexdigest())
    (O/'Files.tsv').write_text('\n'.join(manifest)+'\n')
if __name__=='__main__': gen()
