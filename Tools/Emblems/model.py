"""Build 32 carved trade signs for the north court. All dimensions in metres."""
from pathlib import Path
from math import pi,cos,sin,hypot
import json,struct,sys
here=Path(__file__).resolve().parent
out=here/'Output'
out.mkdir(exist_ok=True)
trades=[s.split('\t') for s in (here/'Trades.tsv').read_text().splitlines()]
assert len(trades)==len({s[1] for s in trades})==32
glyphs=here/'Lettersea.json'
if '--lettersea' in sys.argv:
    sys.path.insert(0,str(here.parents[1]/'Concepts/Keelhouse/Lettersea'))
    import lettersea
    chars=sorted({w[i:i+2] for _,w,*_ in trades for i in range(0,len(w),2)})
    glyphs.write_text(json.dumps({ch:lettersea.strokes(ch)for ch in chars},indent=1))
chars=json.loads(glyphs.read_text())
def strokes(word):
    for j in range(0,len(word),2):
        shift=(j/2-(len(word)/2-1)*.5)*1.17
        for a,b,c,d in chars[word[j:j+2]]:yield a+shift,b,c+shift,d
def paths(text):
    for segment in text.split('/'):
        yield [(int(s[0])-4.5,int(s[1])-4)for s in segment.split()]
# Each enamel sign is symmetric across its thickness. Each face has its own lettering.
navy='123446';cream='FFF2BE';gold='F4BA5E';dark='352628';brass='C48A42';green='196264'
palette=['116061','763033','1E4062','964029','234943','55304A','285273','893623']
umbrellas={4,8,15,21,22,26,30}
def centre(i):
    half=-1 if i<16 else 1
    hand=half*(1 if i%2==0 else -1)
    x=9+half*(14.75 if i%2==0 else 26.85)
    z=211+14*((i//2)%8)
    return x+2.68*hand,z+(-1 if i%2==0 else 1)*(3.52+.23*(i%4)),hand
def face(vertices,color,k=12):
    if len(vertices)==3:
        triangles.append((*vertices,color,k))
    else:
        for a,b in zip(vertices[1:],vertices[2:]):triangles.append((vertices[0],a,b,color,k))
def plate(loop,lo,hi,color,k=12):
    l=[(*q,lo) for q in loop];h=[(*q,hi)for q in loop]
    face(l[::-1],color,k);face(h,color,k)
    for i in range(len(l)):face([l[i-1],l[i],h[i],h[i-1]],color,k)
def ellipse(x,y,rx,ry,n=16):
    return [(x+rx*cos(2*pi*j/n),y+ry*sin(2*pi*j/n))for j in range(n)]
def rect(x,y,w,h):
    return [(x+w*a*.5,y+h*b*.5)for a,b in ((-1,-1),(1,-1),(1,1),(-1,1))]
def strip(x,y,X,Y,w):
    size=hypot(X-x,Y-y)
    if size<1e-5:return []
    a,b=(Y-y)*w/(2*size),(x-X)*w/(2*size)
    return [(x+a,y+b),(X+a,Y+b),(X-a,Y-b),(x-a,y-b)]
def profile(i,r):
    # Alternating cut corners, scallop shoulders, round tablets and lozenges.
    kind=(i//2+i//8)%4
    if kind==0: base=[(-.6,-.82),(0,-1),(.6,-.82),(1,-.42),(1,.48),(.57,.91),(0,1),(-.57,.91),(-1,.48),(-1,-.42)]
    if kind==1: base=[(-.82,-.78),(0,-1),(.82,-.78),(1,-.54),(1,.65),(.6,.82),(.31,1),(-.31,1),(-.6,.82),(-1,.65),(-1,-.54)]
    if kind==2: base=ellipse(0,0,1,1,24)
    if kind==3: base=[(-.65,-.77),(0,-1),(.65,-.77),(1,0),(.65,.77),(0,1),(-.65,.77),(-1,0)]
    return [(.91+.67*r*u,4.98+.59*r*v)for u,v in base]
def build(i,low):
    name,word,pict,accent=trades[i]
    paint=palette[(i*3+i//8)%8]
    # A bolted shoe stands at the open corner of the seven radial canopies.
    if i in umbrellas:
        plate(rect(0,3.39,.132,2.78),-.066,.066,dark,0)
        plate(rect(0,2.135,.212,.27),-.106,.106,green,1)
        if not low:
            plate(rect(0,2.034,.292,.068),-.146,.146,brass,1)
            plate(rect(0,2.28,.176,.052),-.088,.088,gold)
    # A bronze cheek wraps the canopy upright. Keep the bracket outside the valance.
    plate(rect(.117,5.14,.112,1.30),-.061,.061,green,1)
    plate(rect(.886,5.743,1.644,.081),-.056,.056,green,1)
    plate(strip(.14,5.25,.56,5.74,.056),-.034,.034,green,1)
    for u in [.616,1.204]:
        plate(rect(u,5.555,.031,.39),-.021,.021,brass,1)
    if not low:
        for y in (4.55,4.738):
            plate(rect(.045,y,.268,.062),-.091,.091,brass,1)
            plate(ellipse(.123,y,.022,.022,8),-.103,.103,gold)
        plate(rect(.922,5.795,1.67,.025),-.064,.064,gold)
        plate(ellipse(1.711,5.744,.078,.078,12),-.064,.064,brass,1)
        plate(ellipse(1.711,5.744,.041,.041,10),-.073,.073,cream)
        for u in (.616,1.204):
            plate(rect(u,5.705,.071,.092),-.063,.063,gold)
            plate(ellipse(u,5.56,.041,.041,8),-.042,.042,paint)
    outer=profile(i,1)
    if low:
        plate(outer,-.052,.052,paint)
        return
    # The edge is solid. A deep reveal separates the two enamelled faces.
    plate(outer,-.049,.049,brass,1)
    for side in (-1,1):
        flip=-side*centre(i)[2]
        def stamp(loop,depth,color):
            if loop:face([(.91+x*flip,y+4.98,depth*side)for x,y in loop],color)
        def flat(loop,depth,color):
            face([(x,y,depth*side) for x,y in loop],color)
        prev=outer;depth=.049
        for r,d,shade in ((.956,.063,gold),(.89,.063,paint),(.866,.064,cream),(.84,.064,paint)):
            curr=profile(i,r)
            for j in range(len(curr)):
                face([(*prev[j-1],side*depth),(*prev[j],side*depth),(*curr[j],side*d),(*curr[j-1],side*d)],shade)
            prev,depth=curr,d
        flat(curr,depth,paint)
        # Thick strokes and dots in warm bone, with a separate foil colour.
        for outline,color,relief in [(pict,cream,.074),(accent,gold,.077)]:
            for p in paths(outline):
                for (a,b),(c,d) in zip(p,p[1:]):
                    stamp(strip(a*.061,.132+b*.054,c*.061,.132+d*.054,.034),relief,color)
                for x,y in set(p):stamp(ellipse(x*.061,.132+y*.054,.017,.017,6),relief,color)
        for a,b,c,d in strokes(word):
            stamp(strip(a*.165,b*.162-.245,c*.165,d*.162-.245,.018),.074,cream)
        for hand in (-1,1):
            x=hand*(.32 if len(word)==6 else .26)
            stamp(ellipse(x,-.245,.034,.038,4),.076,gold)
        stamp(rect(0,-.145,.412,.011),.075,gold)
def save(group,low):
    global triangles
    nodes=[];indices=[];lookup={}
    for i in group:
        x,z,f=centre(i)
        triangles=[]
        build(i,low)
        for a,b,c,col,k in triangles:
            ux,uy,uz=[b[j]-a[j]for j in range(3)]
            vx,vy,vz=[c[j]-a[j]for j in range(3)]
            nx,ny,nz=uy*vz-uz*vy,uz*vx-ux*vz,ux*vy-uy*vx
            length=hypot(nx,ny,nz)
            if length<1e-8:continue
            for u,y,w in (a,b,c):
                node=struct.pack('<6f4Bf',x+u*f,y,z+w,nx*f/length,ny/length,nz/length,*bytes.fromhex(col),255,k)
                if node not in lookup:
                    lookup[node]=len(nodes);nodes.append(node)
                indices.append(lookup[node])
    assert len(nodes)<65535
    return struct.pack('<ii',len(nodes),len(indices))+b''.join(nodes)+struct.pack('<%dH'%len(indices),*indices)
if __name__=='__main__':
    with (out/'Counters.bin').open('wb') as stream:
        for start in range(0,32,4):
            for low in [False,True]:stream.write(save(range(start,start+4),low))
        for i in sorted(umbrellas):stream.write(struct.pack('<2f',*centre(i)[:2]))
    print((out/'Counters.bin').stat().st_size)
