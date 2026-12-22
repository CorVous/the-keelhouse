"""Read-only offline checks. Run from Nightjar. No synthesis or asset changes."""
from pathlib import Path
import math, wave, csv
root=Path('Assets/Nightjar/Keelhouse')
site=[
('Apron Strings',(-98.9421,3.19,282.249),12),
('The Leeward Branch',(461.33,144.15,-1664.76),17),
('Plum Stones',(625.70,106.45,-961.43),15)]
survey=Path('Tools/Earshot/Output/Sounds.tsv')
live=[]
for row in csv.reader(survey.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'):
    point=tuple(map(float,row[2:5]))
    # The two pool returns and one song moved after the initial export.
    if row[1]=='Under the Silk':point=(-202.8387,4.5718,-301.2857)
    if row[1]=='First return':point=(-208.2136,-.572,-292.0066)
    if row[1]=='Late return':point=(-177.1367,-.572,-291.9916)
    far={'First return':30,'Late return':34}.get(row[1],float(row[7]))
    live.append((row[1],point,far))
heard=[name for name,p,r in live if math.dist((0,1.65,-7),p)<r]
print('Spawn survey fields:',heard)
assert set(heard)=={'Quay wash','Weather side','Vault draft'}
for title,p,r in site:
    a=root/'Refrain'/(title+'.wav')
    assert a.read_bytes()==(Path('Music/Across the Keel')/a.name).read_bytes()
    with wave.open(str(a)) as w:
        assert (w.getframerate(),w.getnchannels())==(32000,1)
        print(title,round(w.getnframes()/32000,2),'s, matches FL master')
    gaps=[]
    for label,q,reach in live+site:
        if p==q:continue
        if label in ['Cable strain','Lower air','High wind','Weather side','Quay wash','Vault draft','Runoff','Reed beds','Immersion','Reed coals','Electric bogie','Hide','Echo','Rain cups','Late return','First return']:continue
        gaps.append((math.dist(p,q)-r-reach,label))
    print('Closest other music/instrument field gap in metres:',min(gaps))
    assert min(gaps)[0]>8
    print('Tow song field gap:',round(min(gap for gap,name in gaps if name=='Tow song'),2))
def ease(a,b,x):
    k=max(0,min(1,(x-a)/(b-a)))
    return k*k*(3-2*k)
def surface(x,y,z,wet=0,outside=0):
    w=(1-ease(144,900,x*x+(z+7)**2))*(1-ease(4,12,abs(y)))*(1-wet)
    return ((x*(1-w)-4.7*w,z*(1-w)+3.26*w),
        (1-.16*(1-outside)*(1-wet))*(1-.55*w),1-.49*w,1-.33*w)
for x,y,z in [(0,1.65,-7),(0,.78,-7),(-4,1,1.8),(5,1.3,-11)]:
    assert surface(x,y,z)[0]==(-4.7,3.26)
assert surface(45,2,-7,0,1)[1:]==(1,1,1)
assert surface(0,-3,-7,1,0)[1:]==(1,1,1)
print('Settled spawn volume changes in dB:',[round(20*math.log10(v),2) for v in surface(0,1.65,-7)[1:]])
