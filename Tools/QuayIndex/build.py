"""The runners' tables. Local right, height and depth are in metres."""
import sys,math,struct,json
from pathlib import Path
from math import pi,sin,cos,sqrt,hypot
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Emblems'))
from model import palette,profile,trades,paths,rect,ellipse,strip,strokes
out=here/'Output'
out.mkdir(exist_ok=True)
deck=2
blue='15373C';iron='203038';black='211E20';cream='FFF2C2';gold='F4BC61';old='B47732'
oak='92502C';pine='C78950';foam='8FDED1';rust='A13925';teal='226B68';deep='0D2A33'
def add(a,b):return tuple(x+y for x,y in zip(a,b))
def sub(a,b):return tuple(x-y for x,y in zip(a,b))
def mul(a,t):return tuple(x*t for x in a)
def cross(a,b):return a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0]
def unit(a):return mul(a,1/hypot(*a))
def poly(points,col,kind=12):
    for a,b in zip(points[1:],points[2:]):tris.append((points[0],a,b,col,kind))
def join(p,q,col,kind=12,caps=True):
    if caps:
        poly(p[::-1],col,kind);poly(q,col,kind)
    for i in range(len(p)):poly([p[i-1],p[i],q[i],q[i-1]],col,kind)
def box(x,y,z,sx,sy,sz,col,kind=12):
    loop=rect(x,y,sx,sy)
    join([(*p,z-.5*sz)for p in loop],[(*p,z+.5*sz)for p in loop],col,kind)
def rod(a,b,r,col,k=1,count=8,end=None):
    u=unit(sub(b,a));v=unit(cross(u,(1,0,0)if abs(u[1])>.95 else (0,1,0)));w=cross(u,v)
    def ring(p,s):
        return [add(p,add(mul(v,s*cos(2*pi*j/count)),mul(w,s*sin(2*pi*j/count)))) for j in range(count)]
    join(ring(a,r),ring(b,r if end==None else end),col,k)
def stamp(proj,shape,d,col,k=12):
    poly([proj(x,y,d) for x,y in shape],col,k)
def raised(proj,shape,lo,hi,col,k=12):
    join([proj(x,y,lo)for x,y in shape],[proj(x,y,hi)for x,y in shape],col,k)
def graphic(proj,i,x,y,r,d):
    def edge(scale):
        return [(x+(a-.91)*r*scale/.67,y+(b-4.98)*r*scale/.59)for a,b in profile(i,1)]
    shade=palette[(i*3+i//8)%8]
    raised(proj,edge(1),d,d+.007,old)
    stamp(proj,edge(.98),d+.008,gold)
    stamp(proj,edge(.891),d+.009,shade)
    for letter,col,height in [(trades[i][2],cream,.0105),(trades[i][3],gold,.0115)]:
        for path in paths(letter):
            pts=[(x+a*r*.141,y+b*r*.147)for a,b in path]
            for (a,b),(c,e) in zip(pts,pts[1:]):
                ribbon=strip(a,b,c,e,r*.088)
                if ribbon:stamp(proj,ribbon,d+height,col)
            for a,b in sorted(set(pts)):
                stamp(proj,ellipse(a,b,r*.044,r*.044,5),d+height,col)
def board(u,v,w):
    # A tilted face reads from the side of the aisle. Raised parts point towards the visitor.
    return (u,1.035+v*.8+w*.6,v*.6-w*.8)
def front(x,y,z):return lambda u,v,d:(x+u,y+v,z-d)
def arch(proj,u):
    # The crown bridges the blue trough. Piano-wire rails touch both banks.
    for j in range(6):
        v=-.232+j*.464/6;t=v+.464/6
        h=.012+.043*(1-(v/.232)**2);g=.012+.043*(1-(t/.232)**2)
        poly([proj(u-.049,v,h),proj(u+.049,v,h),proj(u+.049,t,g),proj(u-.049,t,g)],pine if j%2 else gold)
        for side in (-1,1):
            xx=u+.049*side
            poly([proj(xx,v,.006),proj(xx,v,h),proj(xx,t,g),proj(xx,t,.006)],old)
            rod(proj(xx,v,h+.012),proj(xx,t,g+.012),.0036,cream,12,5)
            if j in [0,2,4]:rod(proj(xx,v,h),proj(xx,v,h+.014),.0037,teal,12,5)
            if j==5:rod(proj(xx,t,g),proj(xx,t,g+.014),.0037,teal,12,5)
def tile_location(i,f):
    # f=1 at the west desk. Looking east, north is on the reader's left.
    bay=i//2%8
    bank=1 if i>=16 else -1
    return -f*((bay-3.5)*.246+(.062 if bay>3 else -.062)),bank*f*(.48 if i%2 else .185)
def chart(f):
    raised(board,rect(0,0,2.80,1.326),-.106,0,blue,1)
    raised(board,rect(0,0,2.757,1.276),-.003,.01,old)
    raised(board,rect(0,0,2.712,1.226),.009,.015,deep)
    if low:
        stamp(board,rect(0,0,2.60,.12),.018,foam)
        for y in [-.485,-.18,.18,.485]:
            stamp(board,rect(0,y,1.98,.16),.02,rust if y>0 else teal)
        return
    def p(x,y,d):return board(x,y,d+.015)
    # Leave the split between bays four and five open for the middle bridge.
    stamp(p,rect(0,0,2.67,.122),.001,'237F93',7)
    for h in (-1,1):
        stamp(p,rect(0,h*.072,2.69,.011),.002,foam)
        stamp(p,rect(0,h*.333,2.61,.092),.002,'A6432C' if h*f>0 else '12685F')
        stamp(p,rect(0,h*.333,2.64,.016),.003,cream)
        for u in [-1.134,0,1.134]:
            stamp(p,rect(u,h*.29,.076,.32),.004,old)
            stamp(p,rect(u,h*.29,.017,.32),.005,cream)
        for u in (-1.302,1.302):
            for y in (-.556,.556):raised(p,ellipse(u,y,.014,.014,8),.001,.009,gold)
    for j in range(36):
        x=-1.26+.072*j
        for sign in (-1,1):
            a=sign*.026
            stamp(p,strip(x,a,x+.028,a-.011,.0045),.002,foam)
            stamp(p,strip(x+.028,a-.011,x+.055,a,.0045),.002,foam)
    for i in range(32):
        x,y=tile_location(i,f)
        graphic(p,i,x,y,.099,.001)
        if f==1:manifest.append([i,trades[i][0],*tile_location(i,1),*tile_location(i,-1)])
    for u in [-1.134,0,1.134]:arch(p,u)
    # Red enamel teardrop on the near bank at the reader's actual end of the court.
    for r,col,d in ((.07,gold,.012),(.056,'DD3728',.019)):
        raised(p,ellipse(1.135,-.389,r,r,16),d-.01,d,col)
    stamp(p,[(1.095,-.356),(1.175,-.356),(1.135,-.28)],.021,'F74826')
    stamp(p,ellipse(1.135,-.389,.023,.023,10),.022,cream)
    # An eight-ray compass is aligned with north in the world.
    for side in [-1,1]:
        u=1.196*side
        for j in range(8):
            ang=pi*j/4;axis=cos(ang),sin(ang)
            r=.124 if axis[0]==-f else .075 if j%2==0 else .045
            stamp(p,[(u-.019*axis[1],.488+.019*axis[0]),(u+.019*axis[1],.488-.019*axis[0]),
                     (u+r*axis[0],.488+r*axis[1])],.007+j*.0004,gold if j%2==0 else cream)
        stamp(p,ellipse(u,.488,.023,.023,10),.013,teal)

def parcel(x,y,z,w,h,l,shade,i):
    box(x,y+h/2,z,w,h,l,shade,4)
    if low:return
    box(x,y+h/2,z,.031,h+.008,l+.007,cream)
    box(x,y+h/2,z,w+.007,h+.012,.025,cream)
    box(x,y+h*.49,z+.001,w+.011,.022,l+.009,old)
    graphic(front(x,y+h*.54,z-l*.5-.009),i,0,0,min(w*.28,h*.378),0)
def lantern(u,y,w):
    rod((u,y-.36,w),(u,y-.09,w),.108,'FFCE70',6,8,.142)
    rod((u,y-.09,w),(u,y,w),.187,green,1,8,.048)
    rod((u,y-.398,w),(u,y-.36,w),.081,old,1,8,.126)
    if low:return
    for h in range(4):
        a=h*pi/2+pi/4
        rod((u+.111*cos(a),y-.368,w+.111*sin(a)),(u+.146*cos(a),y-.08,w+.146*sin(a)),.01,iron,1,5)
def cabinet(f):
    global green
    green=teal if f==1 else rust
    chart(f)
    # The rear doors open towards the canal edge. The inclined back is borne by two cheeks.
    box(0,.279,.114,2.714,.388,.89,oak,0)
    box(0,.142,.11,2.808,.156,.936,green,1)
    box(0,.041,.11,2.866,.082,.994,iron)
    box(0,.226,.11,2.797,.028,.93,old)
    box(0,1.015,.502,2.712,1.098,.112,green,1)
    box(0,1.565,.49,2.764,.053,.17,old)
    box(0,.480,-.376,2.855,.086,.211,green,1)
    for h in (-1,1):
        rod((h*1.313,.665,-.235),(h*1.313,1.49,.489),.06,green,1,8)
        loop=[(.461,-.30),(.461,.52),(1.501,.52)]
        join([(h*1.24,y,w)for y,w in loop],[(h*1.338,y,w)for y,w in loop],pine,0)
        box(h*1.345,.336,.099,.06,.296,.942,green,1)
        if not low:
            for w in (-.262,.47):
                rod((h*1.373,.392,w),(h*1.401,.392,w),.036,gold)
            for y in (.347,1.435):
                box(h*.664,y,.572,1.236,.145,.027,oak,0)
                box(h*.664,y,.595,.179,.041,.038,old)
            for j in range(4):
                box(h*(.192+.309*j),.353,-.344,.272,.173,.036,pine,0)
                box(h*(.192+.309*j),.365,-.377,.097,.038,.037,old)
    # Order cubbies, a dispatch lamp and the hanging letter of the market.
    box(0,.926,.592,2.516,.36,.139,darkwood,0)
    for j in range(9):box((j-4)*.312,.937,.692,.033,.399,.24,old)
    for y in (.741,.946,1.148):box(0,y,.690,2.542,.024,.256,oak,0)
    if not low:
        for j in range(8):
            for tier in [0,1]:
                if (j*3+tier+f)%5<2:continue
                x=(j-3.5)*.312
                box(x,.812+tier*.205,.737,.221,.109,.059,cream)
                box(x,.82+tier*.205,.769,.019,.111,.017,rust)
    for h in (-1,1):
        u=h*1.433
        rod((u,.022,.1),(u,1.87,.1),.061,green,1)
        rod((u,.006,.1),(u,.222,.1),.127,iron,1,8,.074)
        rod((u,1.85,.1),(u,1.913,.1),.104,gold,12,8,.055)
        if h==1:
            rod((u,1.89,.1),(u,2.67,.1),.041,green)
            rod((u,2.622,.1),(u,2.622,-.57),.033,green)
            rod((u,2.28,.1),(u,2.618,-.272),.021,old)
            rod((u,2.625,-.476),(u,2.478,-.476),.012,iron)
            lantern(u,2.478,-.476)
        else:
            rod((u,1.889,.1),(u,2.06,.1),.047,green)
            rod((u,1.965,.1),(u,2.10,.1),.124,cream,10,10,.028)
    # A cast rosette, a pair of Lettersea glyphs and rolled edges on the header.
    box(0,1.693,.396,1.369,.308,.09,green,1)
    for h in (-1,1):
        rod((-.746,1.693+h*.15,.397),(.746,1.693+h*.15,.397),.019,gold)
        if not low:
            graphic(front(h*.51,1.692,.345),23,0,0,.108,0)
    if not low:
        for a,b,c,d in strokes('poku'):
            stamp(front(0,1.689,.346),strip(.169*a,.169*b,.169*c,.169*d,.016),.004,cream)
def wheel(x,y,z,r):
    for lift,rad in ((0,r),(.024,r-.043)):
        if low and lift:continue
        for i in range(16):
            def p(j,t,w):return (x+t*cos(j*pi/8),y+t*sin(j*pi/8),z+w)
            g=rad-.046
            shade=iron if not lift else pine
            join([p(i,g,w)for w in (-.046-lift,.046+lift)]+[p(i,rad,w)for w in (.046+lift,-.046-lift)],
                 [p(i+1,g,w)for w in (-.046-lift,.046+lift)]+[p(i+1,rad,w)for w in (.046+lift,-.046-lift)],shade,12,False)
    rod((x,y,z-.093),(x,y,z+.093),.082,old,1)
    for i in range(0,16,2):rod((x,y,z),(x+(r-.034)*cos(i*pi/8),y+(r-.034)*sin(i*pi/8),z),.018,teal,1,5)
def cart(f):
    # Front faces the aisle. The south barrow carries dry goods, the high rack takes the fragile orders.
    tall=f>0
    varnish=teal if tall else rust
    radius=.24 if tall else .335
    rail=.577 if tall else .653
    axles=[-.77,.77] if tall else [-.14]
    for x in axles:
        rod((x,radius,-.533),(x,radius,.533),.047,iron)
        for h in (-1,1):
            wheel(x,radius,h*.496,radius)
            box(x,(rail+radius)/2,h*.321,.116,rail-radius,.104,iron)
    for side in (-1,1):
        box(0,rail-.052,side*.306,2.078,.105,.124,darkwood,0)
        box(.013,rail+.086,side*.431,2.092,.102,.054,varnish,1)
        if not tall:
            rod((-.85,.041,side*.29),(-.66,rail,side*.29),.046,iron)
            box(-.85,.032,side*.29,.19,.064,.13,old)
            rod((.732,rail-.052,side*.33),(1.76,rail+.287,side*.33),.052,pine,0)
            rod((1.55,rail+.218,side*.33),(1.788,rail+.296,side*.33),.058,teal,4)
    box(0,rail+.023,0,2.05,.046,.84,pine,0)
    # Stops at opposite sides of one wheel.
    for h in (-1,1):
        p=axles[0]+h*(sqrt(.178*radius-.089**2)+.05)
        box(p,.047,-.497,.114,.094,.19,oak,0)
    if tall:
        for x in (-.986,-.32,.32,.986):
            for h in (-1,1):box(x,rail+.732,h*.388,.056,1.432,.054,varnish,1)
        for k in range(3):
            h=rail+.047+.455*k
            box(0,h+.431,0,2.066,.049,.883,oak,0)
            box(0,h+.228,.392,2,.068,.036,old)
            for j in range(3):
                if (k,j) in {(1,0),(2,2)}:continue
                parcel((j-1)*.65,h+.008,-.09,.47,.31,.522,palette[(k+j*2)%8],[31,23,20,0,10,27,8,19,29][3*k+j])
        for h in (-1,1):
            rod((.986,rail+1.07,h*.378),(1.22,rail+1.19,h*.378),.032,old)
        rod((1.22,rail+1.19,-.38),(1.22,rail+1.19,.38),.037,varnish)
    else:
        for j,i in enumerate((0,1,16)):
            parcel(-.649+.65*j,rail+.055,0,.607,.401,.708,[teal,oak,rust][j],i)
        parcel(-.64,rail+.463,-.038,.578,.285,.52,pine,6)
        for j in range(4):
            x=.092+.254*j
            for z in [-.12,.118]:
                rod((x,rail+.459,z),(x,rail+.743,z),.086,palette[j],4,10)
                rod((x,rail+.74,z),(x,rail+.767,z),.098,old)
                rod((x,rail+.74,z),(x,rail+.795,z),.035,darkwood)
        for h in (-1,1):box(-.985,rail+.348,h*.309,.057,.66,.054,teal)
        for j in range(3):box(-.976,rail+.23+.185*j,0,.032,.086,.81,oak,0)

darkwood='4F3327'
manifest=[]
sites=[(-6.15,202.1,1,'South desk'),(24.15,321.9,-1,'North desk'),(-17.57,202.1,-1,'Thread barrow'),(35.57,321.9,1,'Glaze rack')]
def encode(x,z,f):
    nodes=[];ix=[];indices={}
    for a,b,c,col,k in tris:
        raw=cross(sub(b,a),sub(c,a))
        if hypot(*raw)<1e-10:continue
        u,v,w=unit(raw)
        for p,q,r in (a,b,c):
            row=struct.pack('<6f4Bf',x+f*r,deck+q,z-f*p,f*w,v,-f*u,*bytes.fromhex(col),255,k)
            if row not in indices:indices[row]=len(nodes);nodes.append(row)
            ix.append(indices[row])
    print(len(nodes),len(ix)//3)
    assert len(nodes)<65535
    return struct.pack('<ii',len(nodes),len(ix))+b''.join(nodes)+struct.pack('<%dH'%len(ix),*ix)
if __name__=='__main__':
    with (out/'Dispatch.bin').open('wb')as file:
        for j,(x,z,f,name) in enumerate(sites):
            for low in [False,True]:
                tris=[]
                (cabinet if j<2 else cart)(f)
                file.write(encode(x,z,f))
    (out/'Places.tsv').write_text(''.join('\t'.join(map(str,r))+'\n'for r in manifest))
