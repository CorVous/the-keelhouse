from survey import *
def loc(k,z):
    b.board(k)
    for i in range(len(b.run)):
        at=(z-b.nodes[i][2])/b.f[i][2]
        if 0<=at<=b.run[i]:
            return b.road(i,0,at),i,at,b.x[i],b.f[i],b.grade[i]
    raise ValueError(z)
if __name__=='__main__':
    pts=[]
    views=[]
    for z in [1460,1480,1500]:
        for k in (8,6):
            p,j,d,x,f,grade=loc(k,z)
            u=-x
            print(z,k,p,j,d,u,grade)
            pt=p+u*(b.width/2)
            pts.append((str(k)+' at '+str(z),*pt))
            for n,o,a in [('approach',p-f*8+Y*1.66,pt+Y),('high',p+Y*16+u*8,p+u*10),('outside',p+u*18+Y*2.6,p+Y)]:
                views.append((str(k)+' at '+str(z)+' '+n,*o,*a,70))
    p=V(636.5,2.42,1444.901)
    pts.append(('Rain',*p))
    for n,o,a in [('end',p-V(0,-1.63,3),p+V(0,.65,1)),('high',p+Y*12+V(0,0,2),p),('outside',p+V(0,2,7),p+Y)]:
        views.append(('Rain '+n,*o,*a,70))
    save('Tips',pts)
    save('Ends',views+views[-3:])
