from survey import *
def loc(k,z):
    b.board(k)
    for i in range(len(b.run)):
        at=(z-b.nodes[i][2])/b.f[i][2]
        if 0<=at<=b.run[i]:
            return b.road(i,0,at),i,at,b.x[i],b.f[i],b.grade[i]
    raise ValueError(z)
if __name__=='__main__':
    lines=[]
    for z in range(1020,1640,10):
        a=loc(8,z)[0]
        d=loc(6,z)[0]
        lines.append((z,*a,*d))
    save('Grid',lines)
    shots=[]
    for z in [1180,1280,1380,1480]:
        a=loc(8,z)[0]+Y*1.65
        d=loc(6,z)[0]+Y*1.65
        centre=(a+d)*.5
        for title,p,target in [('West',a,d),('East',d,a),('South',centre-V(0,-25,378),centre),('North',centre+V(0,25,378),centre),('Roof',centre+Y*334,centre+V(0,0,1)),('Floor',centre-Y*54,centre)]:
            shots.append((title+str(z),*p,*target,76))
    save('Cross',shots)
