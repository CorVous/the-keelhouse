from survey import *
raw=np.load(home/'Output/local.npy')
v=raw[:,:9].reshape(-1,3,3)
low,high=v.min(1),v.max(1)
caisson=latest('Wash Caisson')
new=np.load(home/'Output/new.npy').astype(float)
paths=rows('Tools/BelowWorks/Survey.tsv')[1:]
ramps=rows('Tools/WaterStair/Output/Ramps.tsv')
slopes=rows('Tools/WaterStair/Output/BeforeSlopes.tsv')
profiles=np.loadtxt(home/'Stations.tsv')
tide=Path('Tools/SoundingLine/Output/Tide.bin').read_bytes()
n,m=struct.unpack_from('<ii',tide)
water=np.frombuffer(tide,dtype='<f4',offset=8+n*24).reshape(3,m,3).transpose(1,0,2)
stats=[];stations=[];routes=[]
for i,j in enumerate([4,1,-1,0,-2,10,11,8,12,9,6]):
    title=paths[i][0]
    x,z=map(float,paths[i][-2:])
    start=np.array([x,z])
    if j>=0:
        key=ramps[j][0]; row=slopes[j*3+1]
        ax,ay,az,bx,by,bz,w,L=map(float,ramps[j][1:9]); h=float(row[4])
        end=np.array([bx,bz]); top=np.array([ax,az])
        ramp=latest(key) if not any(r["path"].endswith("/"+key) for r in renders) else get(next(r['path'] for r in renders if r['path'].endswith('/'+key)))
        line=np.array([[bx,by,bz],[ax,h,az]])
    elif j==-1:
        key='Sounding stool'
        ramp=np.vstack([caisson,np.load(home/"Output/lip.npy")])
        end=np.array([991.1,-1442.99]);top=np.array([996.4,-1442.99])
        line=np.array([[991.1,-1.071,-1442.99],[992.5,-1.071,-1442.99],[996,.329,-1442.99],[996.4,.329,-1442.99]])
    else:
        key='Silt return'
        ramp=np.vstack([new,get('First Soil/Soil Home past the roots')])
        line=np.vstack([profiles[:,[2,3,1]],[701.644043,.62,-592.95]])
        end=line[0,[0,2]];top=line[-1,[0,2]]
    direction=line[1,[0,2]]-end;direction/=np.linalg.norm(direction)
    near=end-2.2*direction
    route=[start,near,end]
    if i==2:route=[start,[987,-1478],[987,-1442.99],near,end]
    if i==4:route=[start,[700,-623.7],near,end]
    if i==0:route=[start,[309.7,-3425],[293,-3425],near,end]
    if i==6:route=[start,[71,658.3],near,end]
    route=np.array(route)
    rrlo=route.min(0)-1;rrhi=route.max(0)+1
    mask=(low[:,0]<rrhi[0])&(low[:,2]<rrhi[1])&(high[:,0]>rrlo[0])&(high[:,2]>rrlo[1])&(low[:,1]<.43)&(high[:,1]>-1.67)
    tri=v[mask];idx=raw[mask,-1].astype(int)
    labels=[r['path'].split('/')[-1] for r in renders]
    for name,g in [('Sounding stool',caisson),('New return',new),('Dive',np.fromfile('Tools/BelowWorks/Output/Divers '+title+'.bin','<f4').reshape(-1,3,3))]:
        filt=(g.min(1)[:,1]<.43)&(g.max(1)[:,1]>-1.67)
        tri=np.vstack([tri,g[filt]]);idx=np.r_[idx,np.full(filt.sum(),len(labels))];labels.append(name)
    bad=set()
    for b,c in zip(route,route[1:]):
        f=c-b;L=np.linalg.norm(f);f=f/L
        a=(tri[:,:,[0,2]]-b)@np.array([[f[0],f[1]],[f[1],-f[0]]])
        upper=(.61 if j!=-1 else 1) if np.array_equal(c,end) else 0
        overlaps=(a.max(1)>[-.31,-.32]).all(1)&(a.min(1)<[L+.31-upper,.32]).all(1)
        bad.update(labels[n] for n in idx[overlaps] if not labels[n].startswith(('Root air','Downwind','North Intake surface','Forewater Surface across reef')))
        for p in np.linspace(b,c,int(1+L/.24)+1):
            assert abs(floor(water,*p).max()+.608)<.002
    rl=ramp.min(1);rh=ramp.max(1);worst=0;count=0;gap=0
    for lane in [-.48,0,.48]:
        loc=[]
        for a,b in zip(line,line[1:]):
            n=int(np.ceil(np.linalg.norm(a-b)/.05))
            f=b-a;f[1]=0;f/=np.linalg.norm(f)
            for pt in np.linspace(a+f*.002,b-f*.002,n+1):
                p=pt+np.cross(f,[0,1,0])*lane
                f0=floor(ramp[(rl[:,0]<=p[0])&(rh[:,0]>=p[0])&(rl[:,2]<=p[2])&(rh[:,2]>=p[2])],p[0],p[2])
                q=f0[abs(f0-p[1])<.08]
                if not len(q):gap+=1;continue
                worst=max(worst,abs(q.max()-p[1]));count+=1
                loc.append([p[0],q.max(),p[2]])
        for p in loc:stations.append([i,lane,*p])
    print(i,key,count,gap,round(worst,4),bad)
    stats.append([i,title,key,count,gap,round(worst,4),len(bad)])
    for x,z in route:routes.append([i,key,x,z])
np.savetxt(home/'Output/Feet.tsv',stations,fmt='%.6f',delimiter='\t')
for name,data in [('Routes',routes),('Checks',stats)]:
    with open(home/(name+'.tsv'),'w',newline='') as file:csv.writer(file,delimiter='\t').writerows(data)
