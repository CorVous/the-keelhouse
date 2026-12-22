import sys
from pathlib import Path
sys.path.insert(0,'Tools/Visit')
"""Pair stalls by actual goods and maker marks. Use only public geometry helpers from Visit."""
import freight as g
from freight import box,rod,disk,red,green,cream,paper,brass,ink,wood,blue,yellow,light,dark,iron,pal,Y,pi,sin,cos,np,A
from pathlib import Path
import csv,struct,re,json
base=Path('Tools/FoundVisit')
orders=[
 ('reef','Folded sailcloth and one brass eyelet'),
 ('wax','Waxed sail thread and a beeswax cake'),
 ('blue','A clean end and a faded end'),
 ('dye','Test dip beside the indigo jar'),
 ('brew','First tea served to the cook'),
 ('loaf','One broken breakfast roll for the tea seller'),
 ('blanket','A blanket with an open hem'),
 ('shuttle','The matching shuttle for the repair'),
 ('fruit','Three oranges ready to preserve'),
 ('preserve','The fruit returned in two sealed jars'),
 ('lantern','A storm lamp with its old shade removed'),
 ('shade','The replacement shade on a wooden former'),
 ('line','Two strands left to splice'),
 ('fid','A brass fid and a sample with the splice complete'),
 ('lunch','Late meal in a lidded pot'),
 ('tiles','Three game tiles waiting after the late shift'),
 ('silk','The pale silk shows one torn seam'),
 ('repair','A pair of needles and a new silk patch'),
 ('buttons','One missing button on a card of six'),
 ('pattern','A paper pattern and chalk for aligning the row'),
 ('pot','A blue glazed starter pot'),
 ('leaf','A fresh plant in its first fired pot'),
 ('lesson','A school exercise with counters still in place'),
 ('parcel','A packet ready for a pupil'),
 ('mesh','Crossed net cords awaiting a float'),
 ('buoy','Two spare floats for the open net'),
 ('herbs','Fresh sprigs for the brewing pot'),
 ('kettle','Copper pot of steeped leaves'),
 ('tick','The striped ticking has a loose warp'),
 ('bobbin','The replacement warp on its bobbin'),
 ('tally','Tally of the last three orders'),
 ('tea','The last cup with one leaf left in it')]
trades=list(csv.reader(open('Tools/Emblems/Trades.tsv',encoding='utf-8-sig'),delimiter='\t'))
def token(i):
    # The crest on each delivery belongs to the maker on the opposite side.
    for j,script in enumerate(trades[i][2:]):
        col=yellow if j else paper
        for stroke in script.split('/'):
            path=[((int(n[0])-4.5)*.019,-.132+(int(n[1])-4)*.016,.116+j*.006) for n in stroke.split()]
            for a,b in zip(path,path[1:]):
                if a==b:continue
                l=np.linalg.norm(A(a)-A(b));dx=(a[1]-b[1])*.006/l;dy=(b[0]-a[0])*.006/l
                # Flat enamel. Keep crossing strokes in a single colour on a layer.
                e=g.X*dx+Y*dy
                x=g.p(*a);y=g.p(*b)
                g.face([x-e,y-e,y+e,x+e],col)
            for a in set(path):
                pts=[g.p(*a)+g.X*(.006*cos(j*pi/3))+Y*(.006*sin(j*pi/3)) for j in range(6)]
                g.face(pts,col)
def cloth(c,n,seam=False):
    for i in range(n):
        box(.008*sin(i),.021+i*.042,0,.214,.041,.148,c if i%2==0 else cream)
    y=n*.042
    for s in (-1,1):
        box(s*.077,y+.001,0,.019,.005,.144,brass)
        box(s*.077,y*.5,.075,.019,y,.005,brass)
    if seam:
        for j in range(7):
            if j in (3,4):continue
            rod((-.019,y+.002,j*.019-.06),(.017,y+.004,j*.019-.05),.004,ink,5)
def kettle(c):
    disk(0,0,0,.048,.077,c,.078);disk(0,.074,0,.079,.047,c,.051)
    disk(0,.119,0,.057,.015,brass);disk(0,.132,0,.019,.023,ink)
    rod((.045,.06,0),(.121,.135,0),.025,c,7,.015)
    for i in range(8):
        def h(j):return (.079*cos(j*pi/8),.091+.135*sin(j*pi/8),-.007)
        rod(h(i),h(i+1),.009,wood if i in (3,4) else iron)
def piece(i):
    k=orders[i][0];c=pal[i%10]
    if k in ('reef','blue','blanket','silk','repair','tick'):
        cloth({'reef':red,'blue':blue,'silk':paper,'repair':green}.get(k,c),2+i%3,k in ('silk','repair'))
        h=(2+i%3)*.042
        if k=='reef':disk(.042,h,0,.026,.009,brass);disk(.042,h+.007,0,.015,.005,ink)
        if k=='repair':
            for a in (-1,1):rod((a*.048,h+.005,-.042),(a*.047,h+.005,.051),.004,brass,5)
        if k=='tick':
            for a in (-1,0,1):box(a*.041,h+.003,0,.012,.006,.15,red)
            rod((0,h+.003,.073),(.041,.019,.111),.004,red)
    elif k in ('wax','line','bobbin'):
        g.spool(-.06,0,.166,cream if k!='bobbin' else red)
        if k=='wax':disk(.055,0,0,.051,.039,yellow, n=7)
        else:
            g.spool(.056,0,.135,blue if k=='line' else ink)
            rod((-.049,.119,.041),(.061,.078,.041),.005,cream)
    elif k=='dye':g.vial(-.071,0,.151,blue);disk(.048,0,0,.047,.05,brass,.064);disk(.048,.049,0,.058,.006,blue)
    elif k=='brew':g.cup(-.061,0,blue,0);g.cup(.054,.026,cream,1)
    elif k=='loaf':
        box(0,.014,0,.239,.028,.157,wood)
        for s in (-1,1):
            rod((s*.018,.073,0),(s*.102,.073,0),.052,yellow,9,.029)
            rod((s*.019,.073,0),(s*.016,.073,0),.047,cream,9)
    elif k=='shuttle':
        rod((-.069,.038,0),(.069,.038,0),.039,red)
        for s in (-1,1):rod((s*.068,.038,0),(s*.128,.038,0),.039,wood,8,.006)
        for x in (-.046,0,.046):rod((x,.038,0),(x+.011,.038,0),.041,cream,7)
    elif k=='fruit':
        disk(0,0,0,.061,.052,green,.108)
        for j in range(3):
            x,z=.057*sin(2*pi*j/3),.057*cos(2*pi*j/3)
            disk(x,.051,z,.026,.041,'EC772D',.048);disk(x,.09,z,.048,.044,'F29133',.022);disk(x,.132,z,.006,.021,green)
    elif k=='preserve':
        for s in (-1,1):
            disk(s*.062,0,0,.044,.109,'D55021',.054)
            disk(s*.062,.104,0,.058,.026,cream);disk(s*.062,.071,0,.054,.01,brass)
    elif k in ('kettle','lunch'):kettle(brass if k=='kettle' else blue)
    elif k=='tea':
        g.cup(0,0,red,0);rod((-.014,.097,0),(.013,.094,.009),.008,green,5,.003)
    elif k=='lantern':
        disk(0,0,0,.078,.043,ink,.056);disk(0,.041,0,.04,.092,cream,.019)
        for s in (-1,1):disk(.056*s,.029,0,.007,.13,brass)
        rod((-.056,.156,0),(.056,.156,0),.009,brass)
    elif k=='shade':
        disk(0,0,0,.045,.048,wood)
        disk(0,.046,0,.104,.126,red,.041)
        disk(0,.045,0,.107,.011,brass);disk(0,.17,0,.045,.012,brass)
    elif k=='fid':
        rod((-.106,.024,.044),(.117,.024,.044),.026,brass,8,.003)
        for j in range(10):
            for s in (-1,1):
                def strand(a):return ((a-5)*.022,.028+s*.013*sin(a*1.2),-.044+s*.013*cos(a*1.2))
                rod(strand(j),strand(j+1),.014,red if s==1 else cream,5)
    elif k in ('tiles','tally','lesson','buttons'):
        box(0,.011,0,.233,.022,.152,ink)
        for j in range(6):
            if (k=='buttons' and j==2) or (k in ('tiles','tally') and j<3):continue
            x=(j%3-1)*.072;z=(j//3-.5)*.068
            if k=='tiles':
                box(x,.038,z,.061,.034,.06,cream)
                disk(x,.054,z,.014,.006,red if j==5 else blue)
            else:
                disk(x,.02,z,.026,.019+i%3*.007,cream if j%2 else red)
                if k=='buttons':
                    for s in (-1,1):disk(x+s*.008,.039,z,.004,.004,ink,n=5)
                if k=='tally':disk(x,.04,z,.021,(j-2)*.032,brass)
    elif k=='pot':
        disk(0,0,0,.061,.129,blue,.093);disk(0,.119,0,.098,.023,light)
        disk(0,.139,0,.081,.006,ink)
    elif k=='mesh':
        for j in range(6):
            x=.036*(j-2.5)
            rod((x,.007,-.094),(x,.007,.094),.006,cream,5)
            rod((-.111,.017,x),(.111,.017,x),.006,brass,5)
    elif k=='buoy':
        for s in (-1,1):
            x=.064*s
            disk(x,0,0,.023,.066,red,.053);disk(x,.065,0,.053,.058,cream,.02)
            disk(x,.122,0,.01,.036,ink)
    elif k=='herbs':
        g.vial(0,0,.084,green)
        for j in range(6):
            rod((0,.095,0),(.084*sin(j*2.4),.146+j*.02,.054*cos(j*2.4)),.012,green if j%2 else light,6,.002)
    else:g.bundle({'leaf':'cuttings','parcel':'shuttle','pattern':'chart'}[k],i)
def market(posts):
    assert len(trades)==len(orders)==32
    for i,row in enumerate(trades):
        half=-1 if i<16 else 1
        hand=half*(-1)**i
        inward=(-1)**i
        x=9+half*(14.75 if i%2==0 else 26.85)+2.68*hand
        z=211+14*((i//2)%8)-inward*(3.52+.23*(i%4))
        # A side cleat on the same timber as the enamel sign. Keep the main walk clear.
        h=3.103+.053*(i%4)
        post=A([x,h,z]);front=A([hand,0.,0])
        pos=post+[0,0,.278*inward]
        s=inward*hand
        stem='The trading marks/Marks '+str(i//4+1) if i in (4,8,15,21,22,26,30) else 'Lace Exchange '+row[0]
        mesh=next(v for name,v in posts.items() if name.endswith(stem))
        vertices=mesh[np.all(np.abs(np.abs(mesh[:,[0,2]]-post[[0,2]])-.066)<.001,axis=1)]
        assert len(vertices)>=8 and np.min(vertices[:,1])<h-.25<h<np.max(vertices[:,1]),(i,row,stem)
        g.begin('Counter %02d'%i,pos)
        g.coord(pos,front)
        box(s*.278,-.066,0,.155,.093,.155,iron)
        box(s*.278,-.045,0,.161,.018,.161,brass)
        box(s*.088,-.056,0,.342,.05,.078,wood)
        rod((s*.278,-.293,.001),(-s*.092,-.044,.001),.016,brass)
        box(0,-.019,0,.351,.038,.232,wood)
        for t in (-1,1):
            box(t*.158,-.039,0,.014,.046,.235,brass)
            rod((t*.148,-.019,.121),(t*.148,-.083,.099),.01,iron)
        # The order tag shows the receiving trade. The goods are from this stall.
        box(0,-.132,.097,.316,.192,.026,ink)
        for t in (-1,1):
            box(0,-.132+.088*t,.111,.312,.009,.006,brass)
            disk(t*.152,-.227,.097,.005,.184,brass,n=6)
        token(i^1);piece(i)
        g.mark(row[0],pos+front*1.14+[0,3.52-h,.172*inward],pos+[0,.023,0],orders[i][1]+' for '+trades[i^1][0]+' ('+trades[i^1][1]+')')


# The lamp reflectors hang from the same post collars. The folded backs face the shell wall.
def lamps():
    rooms=list(csv.reader(open('Tools/Drawleaf/Rooms.tsv',encoding='utf-8-sig'),delimiter='\t'))
    homes=[A(list(map(float,row.strip('()').split(',')))) for row in Path('Concepts/Keelhouse/Lace/Houses.txt').read_text().splitlines()]
    designs=[('Measure',blue,4),('Offcuts',red,2),('Organ pipes',green,5),('Blue hands',blue,3),('Overtones',dark,5),('Welcome',red,2),('Night glass',blue,2),('Mast',green,4),('Leaves',green,3),('Needles',red,4),('Family',yellow,5),('Binding',dark,3)]
    for index,(name,col,n) in enumerate(designs):
        i=1+3*index;side=(-1)**i
        foot=homes[i]+[-3.68*side,4.28,-1.76]
        front=A([.8*side,0,.6])
        g.begin('Loft '+str(i),foot)
        g.coord(foot,front)
        # Long brass finger from the original turned collar to the lantern hood.
        rod((0,.937,0),(0,.937,.37),.016,brass)
        rod((0,.925,.354),(0,1.433,.354),.012,iron)
        rod((-.186,1.429,.354),(.186,1.429,.354),.014,brass)
        for a in range(n):
            x=(a-(n-1)/2)*.305/n
            w=.128/n;h=.122+.09*(.5+.5*cos(index*.97+a*2.27));z=.382+.009*sin(a*2.61)
            rod((x,1.43,.354),(x,1.381,z),.006,cream,5)
            q=(x,1.392,z);b=(x,1.39-h,z)
            l=(x-w,1.347,z);r=(x+w,1.347,z);mid=(x,1.32,z+.024)
            for v,t,c in [(q,l,col),(l,b,light if a%2 else brass),(b,r,col),(r,q,cream)]:
                g.face([g.p(*v),g.p(*t),g.p(*mid)],c);g.face([g.p(*mid),g.p(*t),g.p(*v)],c)
            rod((x,b[1]-.025,z),b,.009,brass,6,.004)
        g.mark('Loft / '+rooms[i][1],foot+front*1.48+Y*1.51+g.X*.19,foot+front*.349+Y*1.23,name+' / '+str(n)+' folded pendants above the turned collar')
def remote(rmap):
    jobs={
       49369:('Draft','Compass on the chart bench', 'compass'),
       6061:('Moth House','A packet of red bindings and a bodkin','binding'),
       29969:('Bell Foundry','Pigment and mordant on the cloth','pigment'),
       50931:('Wash west','Fresh net cord and soap on the rim','wash'),
       50933:('Wash east','A rag folded around the drying pin','rag'),
       62101:('Rain 1','Ochre watch laid out a fresh sleeve','sleeve'),
       62105:('Rain 2','Indigo watch folded a letter into the cuff','paper'),
       62109:('Rain 3','Red watch left the needle in the repair','needle'),
       62113:('Rain 4','Green watch has both buttons sewn back','button'),
       62132:('Rain net room','Three spares for the float line','fishing'),
       85119:('Counting house','Bird counts on three wires','counter'),
       86143:('Bath west','A glazed soap dish with a cake of soap','soap'),
       86147:('Bath east','The other soap dish has worn down to a sliver','sliver'),
       92884:('Root bed one','Seed tray awaiting the first rain','seeds'),
       92887:('Root bed two','A rooted cutting in a paper pot','cuttings'),
       92892:('Root bed three','Stored seed and a corked jar','jar'),
       92895:('Root bed four','Young paper shoots and the first leaf','shoot')}
    for i,(name,note,model) in jobs.items():
        path,pos,f,eye=rmap[i]
        g.begin(name,pos);g.coord(pos,f)
        if model=='compass':
            disk(0,0,0,.106,.048,brass,n=18);disk(0,.047,0,.092,.006,ink,n=18)
            for a in range(12):disk(.076*sin(a*pi/6),.052,.076*cos(a*pi/6),.007,.005,cream,n=5)
            rod((0,.064,0),(.043,.064,.059),.014,red,6,.003)
            rod((0,.064,0),(-.043,.064,-.059),.014,cream,6,.003)
            disk(0,.05,0,.01,.034,brass)
        elif model=='counter':
            box(0,.019,0,.22,.038,.138,wood)
            for s in (-1,1):box(s*.102,.125,0,.017,.217,.022,brass)
            for j in range(3):
                y=.077+.059*j
                rod((-.1,y,0),(.1,y,0),.005,brass,5)
                for a in range(5):
                    x=-.079+.029*a+(.041 if a>j else 0)
                    rod((x-.012,y,0),(x+.012,y,0),.022,red if j==1 else cream,7)
        elif model in ('sleeve','paper','needle','button'):
            c=[yellow,blue,red,green][(i-62101)//4]
            cloth(c,2,model=='needle')
            if model=='paper':box(.012,.042,.034,.128,.004,.124,paper)
            if model=='button':
                for t in (-1,1):disk(.029*t,.085,.034,.016,.01,brass,n=8)
            if model=='needle':rod((-.066,.087,-.042),(.057,.096,.026),.004,iron,5)
        elif model in ('binding','rag'):
            cloth(red if model=='binding' else light,3)
            rod((-.089,.139,-.033),(.091,.126,.029),.008,brass,6)
        elif model in ('soap','sliver'):
            disk(0,0,0,.066,.034,blue,.099);disk(0,.033,0,.084,.006,light)
            box(0,.043 if model=='sliver' else .068,0,.102,.009 if model=='sliver' else .059,.074,paper)
        elif model=='wash':g.spool(-.059,0,.126,cream);box(.044,.018,0,.099,.036,.071,light)
        elif model=='jar':g.vial(.026,0,.14,green);g.seed(-.064,0,0,brass,.062)
        elif model=='shoot':piece(26)
        else:g.bundle(model,i)
        if np.linalg.norm(eye-pos)>2.2:eye=pos+f*1.112+Y*.716
        g.mark(name,eye,pos+Y*.072,note)
def write():
    with open(base/'Found.bin','wb') as stream:
        stream.write(struct.pack('<i',len(g.groups)))
        for name,org,verts,cols,tris in g.groups:
            assert len(verts)==len(cols)<65535 and len(name)<127 and max(tris)<len(verts)
            v=A(verts,dtype='<f4');a,b,c=v[A(tris).reshape(-1,3)].transpose(1,0,2)
            assert np.isfinite(v).all() and np.linalg.norm(np.cross(b-a,c-a),axis=1).min()>1e-9,name
            stream.write(bytes([len(name)])+name.encode('ascii')+struct.pack('<3fii',*org,len(v),len(tris)))
            stream.write(v.tobytes()+bytes.fromhex(''.join(cols))+A(tris,dtype='<u2').tobytes())
    with open(base/'Views.tsv','w',encoding='utf8',newline='') as fp:
        w=csv.writer(fp,delimiter='\t',lineterminator='\n');w.writerow('site eyeX eyeY eyeZ aimX aimY aimZ fov what'.split());w.writerows(g.notes)
    print(len(g.groups),'groups',sum(len(g[4])//3 for g in g.groups),'triangles')
def readposts():
    posts={}
    root=Path('Assets/Nightjar/Keelhouse')
    for i,row in enumerate(trades):
        if i in (4,8,15,21,22,26,30):
            name='The trading marks/Marks '+str(i//4+1)
            path=root/'Emblems'/('Pitch %02d.asset'%(1+i//4*2))
        else:
            name='Lace Exchange '+row[0]
            path=next(f for d in ('Outer Works','Spool','Winnow') if (f:=root/d/(name+'.asset')).exists())
        text=path.read_text()
        count=int(re.search(r'm_VertexCount: ([0-9]+)',text)[1])
        b=bytes.fromhex(re.search(r'_typelessdata: ([0-9a-f]+)',text)[1])
        posts[name]=np.ndarray((count,3),'<f4',buffer=b,strides=(len(b)//count,4))
    return posts
if __name__=='__main__':
    posts=readposts();rmap={int(i):(r[0],*map(A,r[1:])) for i,r in json.loads((base/'Worktops.json').read_text()).items()}
    market(posts);lamps();remote(rmap);write()
