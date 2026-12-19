"""Build from Nightjar. Only the existing survey and primitive library are read."""
import sys,csv
sys.dont_write_bytecode=True
from pathlib import Path
from math import atan2,degrees
root=Path(__file__).resolve().parent
sys.path.insert(0,str(root.parent/'UpperVisit'))
from watch import *
import check
from probe import parts,mesh
teal='146669'; brass='CF873E'; glass='61DFD4'; iron='253039'
def skin(p,profile,n=12):
    # Open turned shells. Walk up exterior then down interior.
    def ring(h,r):
        return [p+y*h+r*(x*cos(i*2*pi/n)+z*sin(i*2*pi/n)) for i in range(n)]
    old=ring(*profile[0][:2])
    for h,r,c in profile[1:]:
        new=ring(h,r)
        for i in range(n):face(c,old[i-1],new[i-1],new[i],old[i])
        old=new
def grip(p,w,c=oak):
    for s in (-1,1):rod(p+x*w*s,p+x*w*s+z*.088,.019,ink)
    rod(p-x*(w+.023)+z*.083,p+x*(w+.023)+z*.083,.027,c,8)

# Staff lamps travel up and down. Set bells on the fixed jamb beside their travel.
survey=list(csv.DictReader(open(root.parent/'Visit/Output/all.tsv',encoding='utf-8-sig'),delimiter='\t'))
for row in survey:
    name=row['path']
    if not name.endswith('bay 0/Staff/Position light') or float(row['cy'])<250: continue
    p=V(*(float(row[k]) for k in ['cx','cy','cz']))
    a=round(degrees(atan2(float(row['fz']),float(row['fx']))))
    high='/Landing 2' in name
    label=(name.split('/')[1]+(' crown' if high else ' crossing'))
    site('Gong '+label,label+' bell',p,(1.22,1.06,1.94),(.49,1.2,-.125),'Open brass bell, hammer and knotted pull beside the travel indicator',a)
    q=V(.541,1.096,-.143)
    box(V(.326,1.551,-.143),.666,.085,.099,teal if high else rust)
    rod(V(.078,1.879,-.143),V(.487,1.567,-.143),.029,ink)
    stem(q+y*.32,.185,.051,brass)
    skin(q,[(0,.224,None),(.037,.226,gold),(.13,.159,brass),(.31,.132,brass),(.378,.076,gold),(.378,.032,brass),(.335,.032,ink),(.293,.108,ink),(.1,.137,dark),(0,.20,ink),(0,.224,gold)],10)
    stem(q-y*.089,.468,.021,ink)
    loft(q-y*.109,q-y*.023,.041,.072,gold)
    rod(q-y*.083,q-y*.281+x*.041,.015,chalk)
    arc(q-y*.34+x*.041,x,y,.062,.014,teal if high else rust,n=8)

    # The Splice has a narrower jamb than the road. Keep the pull on the pillar side.
    if ' lift ' in label:
        key='Gong '+label
        anchor=p+V(0,1.551,.143)
        meshes[key]=[(co,anchor+(v-anchor)*.51) for co,v in meshes[key]]

# Paired working rain gauges in UpperVisit. The existing opening is at h=1.521.
def bed(t):
    a=t*pi/144
    dz=16*470/(470**2+6**2)**.5
    v=V(138*sin(a),0,264*cos(a))
    zz=1242-138*cos(a)
    h=932+61*(zz-1010-dz)/(470-dz)-10*6*61*470/((470-dz)*(470**2+6**2))-4.1-.066*264*sin(a)
    u=min(1,max(0,(abs(t-36)-6)/15))
    return V(414-264*sin(a),927.3+(h-927.3)*u*u*(3-2*u),zz),v/np.linalg.norm(v)
for j,t in enumerate([6,29,53,77,99,119,139]):
    origin,w=bed(t)
    for s in [-1,1]:
        p=origin+w*(-21.911 if s<0 else 26.911)+y*.046
        label=('Sea' if s<0 else 'Lee')+' basin '+str(j+1)
        site(label,label,p,(.84,1.67,.94),(0,1.295,-.3),'Funnel over the graduated tube with a little drain cock underneath',degrees(atan2(w[2],w[0]))+90*s)
        q=V(0,1.50,-.3)
        c=watches[j%4]
        skin(q,[(0,.054,None),(.078,.059,brass),(.206,.211,c),(.238,.218,gold),(.238,.199,gold),(.208,.194,green),(.081,.044,teal),(0,.039,ink)],10)
        u=q-y*.515
        rod(u,u+x*.244,.031,brass)
        stem(u+x*.222-y*.122,.144,.036,brass)
        stem(u+x*.145,.107,.017,ink)
        box(u+x*.145+y*.103,.043,.032,.157,rust)

# Coast archive. Clamp the pair of telescopes to measured rail stanchions.
for k in (6,7,8):
    rail='The coast archive/Soundings Cabinet '+str(k)+' rails'
    rails=sorted((v for v in parts(rail) if v[1][0]>11),key=lambda b:-b[0][1])[:2]
    for p,size in rails:
        s=1 if p[2]>np.mean([u[0][2] for u in rails]) else -1
        label='Cabinet '+str(k)+(' north' if s>0 else ' south')
        site(label,label,p+x*2.96,(1.04,.547,-1.28),(0,.346,0),'Twin scopes swivel on a rail clamp, with eyecups and a shared focus drum',0 if s>0 else 180)
        box(y*.021,.378,.149,.163,ink)
        for sign in [-1,1]:stem(V(sign*.134,.089,0),.03,.035,gold,6)
        stem(y*.087,.209,.069,brass)
        stem(y*.224,.065,.102,teal)
        box(y*.298,.483,.068,.109,ink)
        rod(y*.386-z*.194,y*.386+z*.09,.046,brass)
        rod(y*.386-z*.224,y*.386-z*.115,.061,ink,10)
        for sign in [-1,1]:
            q=y*.386+x*.123*sign
            loft(q-z*.209,q+z*.316,.059,.111,teal if k!=7 else rust,10)
            for left,right,radius,c in [(-.308,-.2,.046,brass),(-.336,-.28,.054,iron),(-.34,-.33,.035,glass),(-.19,-.153,.073,gold),(.239,.34,.119,brass),(.322,.344,.098,iron),(.333,.348,.081,glass)]:
                rod(q+z*left,q+z*right,radius,c,10)
            box(q-y*.072,.112,.12,.095,ink)
            rod(q,q+x*.162*sign-y*.067-z*.209,.029,oak)

# Tension screws on selected combs. Keep the rope slot open.
for j in range(3):
    name='The Long Splice/Splice Strand combs '+str(j)
    posts=sorted([p for p,s in parts(name) if abs(s[1]-1.188)<.004 and p[2]>-2527.7],key=lambda p:p[0])
    assert len(posts)>20
    for i,p in enumerate(posts[1::4]):
        if 501<p[0]<559 or 760<p[0]<772:continue
        label='Takeup %d %d'%(j,i)
        site(label,label,p,(1.06,1.064,1.4),(0,.361,0),'A screw handwheel at the end of the guide bar, with exposed thread and stop nut')
        u=y*.307
        box(u,.227,.204,.194,teal)
        rod(u-z*.094,u+z*.356,.04,brass)
        for t in range(4):rod(u+z*(.114+t*.037),u+z*(.13+t*.037),.056,ink,7)
        wheel(u+z*.325,.234,watches[(j+i)%4])
        box(y*.578,.132,.072,.122,gold)
        rod(u-y*.02,u-y*.31-x*.362,.029,ink)
        box(u-y*.299-x*.36,.14,.12,.154,ink)

# The sample outlets are plumbed through the crosspiece of the nursery pressure gauges.
for j in range(18):
    a=(1 if j%2==0 else -1)*(18+18*(j//2))
    v=V(-sin(radians(a)),0,cos(radians(a)))
    p=V(72,372,-84.5)+v*86.54
    label='Sample '+str(j+1)
    site(label,label,p,(1.08,1.52,1.8),(.36,.775,.097),'Brass sample tap, coloured cross handle and a hanging enamel pail',a)
    q=V(.57,.522,0)
    stem(q-y*.048,.413,.063,teal)
    stem(q+y*.348,.145,.026,brass)
    rod(q+y*.475-x*.123,q+y*.475+x*.123,.033,watches[(j//2)%4])
    rod(q+y*.302,q+y*.302+z*.336,.051,brass)
    stem(q+y*.177+z*.314,.162,.055,brass)
    stem(q+y*.165+z*.314,.024,.036,ink)
    u=q-y*.242+z*.314
    skin(u,[(0,.112,None),(.23,.144,blue if j%2 else rust),(.257,.15,gold),(.257,.134,gold),(.022,.099,ink)],9)
    stem(u,.034,.112,dark,9)
    arc(u+y*.226,x,y,.146,.012,chalk,n=7,b=180)
    rod(q+z*.19+y*.29,q+z*.314+y*.116,.017,ink)

# Built-in stove at the Swifts faces away from the tea room. Add a serving hatch
# and water heater to the free side, keeping the flue and rear grille open.
site('Kettle','Swifts boiler',(237.57,349.166,-805.87),(-1.44,.91,1.59),(0,.375,.41),'Tea boiler with a loop handle, rising spout and firebox latch')
box(z*.365,.541,.399,.32,ink)
box(z*.531,.582,.427,.044,brass)
box(z*.562,.51,.361,.034,iron)
for j in range(5):box(V(-.148+j*.074,-.043,.583),.028,.15,.026,rust)
grip(V(0,.115,.579),.123)
for s in [-1,1]:stem(V(-.26,s*.134,.561),.086,.034,gold)
box(V(0,.571,.597),.576,.069,.661,iron)
for s in [-1,1]:rod(V(s*.207,.541,.775),V(s*.207,.308,.284),.042,brass)
q=V(0,.641,.643)
stem(q-y*.037,.065,.214,iron,12)
loft(q,q+y*.184,.192,.244,teal,12)
loft(q+y*.181,q+y*.33,.244,.137,teal,12)
stem(q+y*.32,.033,.167,brass,12)
stem(q+y*.337,.071,.043,dark)
arc(q+y*.202,x,y,.256,.025,iron,n=12,b=180)
for s in [-1,1]:rod(q+x*.256*s+y*.178,q+x*.178*s+y*.178,.049,gold)
loft(q+z*.168+y*.096,q+z*.452+y*.315,.092,.048,brass)
stem(q+z*.432+y*.278,.078,.055,gold)
stem(q+z*.432+y*.354,.006,.037,iron)

# Spindle refectory. Work from the door, local +Z east.
site('Hearth','Nine loaves',(-395.385,738.75,1738.21),(-1.17,.581,2.04),(0,.232,-.069),'Pulls on three baking sheets, scores on the crust and a linked pair of flue dampers',-90)
for j in range(3):
    u=x*(j-1)*.788
    grip(u-z*.006,.172)
    box(u,.714,.094,.037,iron)
    for i in range(3):
        p=u-z*(.272+.423*i)+y*.213
        for sign in [-1,1]:rod(p+x*.069*sign-z*.082,p+x*(.069*sign-.042)+z*.078,.021,gold)
for s in [-1,1]:
    q=V(1.34*s,1.456,.22)
    rod(q-z*.066,q+z*.097,.103,ink)
    rod(q+z*.078,q+z*.139+y*.258-x*s*.183,.028,brass)
    rod(q+z*.13+y*.238-x*s*.164,q+z*.215+y*.354-x*s*.247,.046,oak)
rod(V(-1.34,1.456,.281),V(1.34,1.456,.281),.026,brass)

site('Hearth','Soup crane',(-395.255,739.28,1733.79),(1.266,.096,2.202),(0,.088,-.039),'A crane and hook from the lintel to the tall pot bail',-90)
q=V(0,.733,.019)
box(q,.18,.114,.512,ink)
rod(q-z*.182,q-z*.855+y*.081,.039,brass)
stem(q-z*.825-y*.155,.256,.026,ink)
arc(q-z*.825-y*.141,x,y,.068,.018,brass,n=9)

# Spindle fountain. Put a hand pump over the west rim opposite the dipper.
site('Pitcher','Drinking water',(-385.336,738.561,1745),(-1.13,.753,1.671),(0,.44,0),'A lift pump with hinged lever and downturned brass outlet above the bowl',90)
stem(-y*.043,.105,.157,ink)
stem(y*.045,.666,.094,teal)
for h in [.073,.421,.654]:stem(y*h,.052,.118,brass)
rod(y*.51,y*.51-z*.418,.066,brass)
stem(y*.315-z*.394,.24,.054,brass)
stem(y*.308-z*.394,.011,.043,ink)
stem(y*.69,.185,.032,iron)
rod(y*.84-x*.122,y*.84+x*.122,.049,gold)
rod(y*.84-z*.123,y*.734+z*.318,.031,ink)
rod(y*.735+z*.299,y*.617+z*.431,.034,ink)
rod(y*.639+z*.4,y*.544+z*.521,.046,oak)
rod(y*.568-z*.053,y*.873-z*.11,.038,teal)

# Spindle fruit stands. Find the actual rounded produce in the mesh.
for j,x0 in enumerate([-381.65,-377.65]):
    site('Market','Orchard '+str(j+1),(x0,738.632,1739.87),(.79,.725,2.062),(0,.406,0),'Fresh fruit with bent stems and leaves under a hanging beam balance')
    for p,size in parts('Whistling road/Spindle/Spindle Days catch',[x0,738.632,1739.87]):
        if abs(p[0])>1.6 or abs(p[2])>.5 or not .17<p[1]<.27: continue
        s=1 if p[0]*p[2]>0 else -1
        u=p+y*(size[1]*.5-.031)
        rod(u,u+y*.095+x*.022*s,.011,oak,5)
        loft(u+y*.055,u+y*.102+x*.108*s+z*.048,.031,.003,green if s<0 else teal,4)
    # Hang from the front beam. Pan bottoms well above the walkway.
    u=V(-1.021 if j else 1.021,1.396,.283)
    rod(u+y*.317,u+y*.317+z*1.37,.041,oak)
    rod(u+y*.32,u+y*.946-z*1.919,.021,brass)
    stem(u,.331,.02,brass)
    rod(u-x*.506,u+x*.506,.034,ink)
    rod(u-z*.059,u+z*.059,.076,gold)
    for s in [-1,1]:
        q=u+x*.452*s-y*.426
        for ray in [x,-.5*x+z*.866,-.5*x-z*.866]:rod(q+y*.054+ray*.188,q+y*.426,.011,brass,5)
        loft(q,q+y*.068,.129,.216,teal,10)
        stem(q+y*.067,.012,.207,gold,10)
        if s>0:
            loft(q+y*.076,q+y*.186,.102,.074,ink)
            stem(q+y*.18,.046,.041,brass)

# The Return Post. Link the two drawer studs with a bail. Lay individual sealed
# packets over the paired record discs inside each of the open drawers.
for i in [0,1,2,4,5,6,7]:
    a=135+45*i
    p=V(500,798,2340)+V(cos(radians(a)),0,sin(radians(a)))*11.51
    label='Mail '+str(i+1)
    site('Incoming',label,p,(-1.136,1.582,-1.475),(-.41,.956,-.611),'A return packet, wax seal, routed folds and a wooden bail across the two drawer pulls',a-90)
    q=V(-.406,.914,-.875)
    rod(q-x*.252,q+x*.252,.024,brass)
    rod(q-x*.165,q+x*.165,.036,oak)
    for j in range(i%3+1):
        u=V(-.407+j*.013,.968+.021*j,-.461+.031*j)
        box(u,.46-.012*j,.022,.296,chalk if j==i%3 else green)
    for s in [-1,1]:
        rod(u+x*.214*s+y*.012+z*.13,u+y*.012-z*.051,.006,oak,5)
        rod(u+x*.211*s+y*.012-z*.13,u+y*.012+z*.002+x*.063*s,.005,oak,5)
    stem(u+y*.009-z*.046,.014,.046,watches[i%4],10)
    stem(u+y*.022-z*.046,.006,.021,brass,6)

# Arrow vanes and three open-sided cups on weather posts.
for j,(name,pos) in enumerate([
    ('Lofting floor',(245.872,490.534,-334.911)),
    ('Wire house',(245.536,533.900,-199.911)),
    ('The recording room',(245.981,578.514,-49.911))]):
    site('Wind '+str(j),name,pos,(1.652,1.006,2.183),(0,1.323,0),'A balanced wind arrow above a three cup anemometer')
    stem(y*.492,1.518,.043,ink)
    stem(y*.525,.287,.09,teal)
    stem(y*1.067,.26,.074,gold)
    stem(y*1.751,.268,.073,brass)
    for k in range(3):
        a=k*2*pi/3+j*.73
        v=x*cos(a)+z*sin(a)
        w=z*cos(a)-x*sin(a)
        u=y*1.191+v*.469
        rod(y*1.191+v*.05,u,.023,ink)
        loft(u-w*.134,u+w*.072,.062,.171,brass,9)
        rod(u+w*.069,u+w*.077,.147,dark,9)
    v=x*cos(j*.523)+z*sin(j*.523)
    w=np.cross(y,v)
    u=y*1.86
    rod(u-v*.745,u+v*.651,.034,brass)
    loft(u+v*.548,u+v*.933,.154,.01,rust,4)
    for s in [-1,1]:
        a=u-v*.744+y*.177*s
        b=u-v*.351+y*.177*s
        c=u-v*.135
        d=u-v*.498
        for t in [-1,1]:
            edge=[p+w*t*.014 for p in [a,b,c,d]]
            if s*t<0:edge.reverse()
            face(watches[j],*edge)
        rod(a,b,.023,gold)
        rod(a,d,.018,brass)
        rod(b,c,.018,brass)

# Rail-mounted lifebelts outboard of the walk. Scaled bands over a single tube.
for j,(p,a) in enumerate([((619.07,963.175,1501.45),180),((619.07,963.175,1511.25),0),
                          ((459.695,707.48,2967.179),24),((470.603,707.48,2967.202),-28)]):
    label='Sieve' if j<2 else 'Sounding'
    site(label+' buoys',label+' ring '+str(j%2+1),p,(.729,1.116,-1.663),(0,.122,-.107),'Life ring with contrasting handholds and a perimeter grab line',a)
    q=y*.085-z*.152
    box(V(0,.418,-.091),.184,.135,.219,teal)
    arc(q,x,y,.322,.077,clay,n=24)
    arc(q,x,y,.434,.013,chalk,n=20)
    for k in range(4):
        v=[x,y,-x,-y][k]
        rod(q+v*.362,q+v*.44,.027,ink)
        arc(q,x,y,.322,.084,chalk,k*90-12,k*90+12,3)

# Two shadow players rest over the archive. Fish profile, tail, articulated wing
# and a small pilot boat, all raised on paired sticks behind the upper shelf lip.
for j in range(4):
    p=V([315.46,318.192,321.02,323.5][j],620.125,98.369)
    site('Stage','Marionette '+str(j+1),p,(.65,-1.5,2.69),(0,.31,0),'A shadow fish on jointed sticks' if j%2==0 else 'A sailing boat on rods beside the fish')
    box(y*.047,1.08,.112,.385,oak)
    for s in [-1,1]:
        stem(x*.306*s+y*.09,.419,.026,brass)
        rod(V(s*.306,.452,0),V(s*.306,.452,.109),.049,gold)
    if j%2==0:
        loft(V(-.56,.461,0),V(.185,.461,0),.057,.282,blue,8)
        loft(V(.183,.461,0),V(.646,.461,0),.282,.053,teal,8)
        loft(V(-.491,.461,0),V(-.778,.461,0),.025,.237,rust,4)
        rod(V(.336,.532,.156),V(.336,.532,.24),.075,chalk,9)
        rod(V(.348,.538,.209),V(.348,.538,.249),.041,ink,9)
        loft(V(.074,.42,.216),V(-.256,.246,.297),.1,.021,gold,5)
    else:
        box(y*.41,.917,.207,.233,rust)
        for sign in [-1,1]:
            loft(V(.42*sign,.428,0),V(.71*sign,.52,0),.153,.032,oak,5)
        stem(y*.481,.914,.034,ink)
        for s in [-1,1]:
            vertices=[V(.019*s,.58,0),V(.556*s,.58,0),V(.019*s,1.24+.11*s,0)]
            face(chalk,*(v+z*.006 for v in (vertices if s>0 else vertices[::-1])))
            face(chalk,*(v-z*.006 for v in (vertices[::-1] if s>0 else vertices)))
if __name__=='__main__':
    output(root,'Life.bin')
    assert not check.verify(root/'Life.bin')

