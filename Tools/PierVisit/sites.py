from pathlib import Path
import csv,math,re
root=Path(__file__).resolve().parent
def rows(path):
    return list(csv.reader(open(path,encoding='utf-8-sig'),delimiter='\t'))
u='Tools/WaterStair/Output/'
anchors=[]
for i,r in enumerate(rows(u+'Ramps.tsv')):
    ax,ay,az,bx,by,bz,w,L=map(float,r[1:9])
    dx,dz=round((ax-bx)/L),round((az-bz)/L)
    anchors.append((r[0][5:-8],bx+dx*L/4+dz*(w+.39),1.36,bz+dz*L/4-dx*(w+.39),dz,-dx))
inventory=list(csv.DictReader(open('Tools/Visit/Output/all.tsv',encoding='utf-8-sig'),delimiter='\t'))
for i,r in enumerate(t for t in inventory if t['path'].startswith('The wick fields/') and t['path'].endswith('oak foot')):
    s=(-1)**(i+1)
    anchors.append((r['path'].split('/')[1],float(r['cx'])+s*(float(r['sx'])/2-.22),float(r['cy'])+.197+.77,float(r['cz']),s,0))
paths=dict(rows('Concepts/Keelhouse/Bloom/Bearings.tsv'))
for name,sign in zip(['Russet channel','The low fork','Outer carpet','Freshwater','Wet feet','The listening path','Under the sill'],[1,-1,-1,1,-1,1,-1]):
    p=[[float(x) for x in a.split(',')] for a in paths[name].split()]
    j=round(len(p)/8)*4
    x,y,z=p[j]
    dx=p[j+1][0]-p[j-1][0]
    dz=p[j+1][2]-p[j-1][2]
    a,b=dz*sign/math.hypot(dx,dz),-dx*sign/math.hypot(dx,dz)
    anchors.append((name,x+1.40826*a,y+.71,z+1.40826*b,a,b))
anchors.extend([('High lip',508.37,3.04,1712,-1,0),('Cutwater',502.97,2.13,1844,-1,0),('Outfall',408.77,1.65,2240,-1,0),('Low water',334.11,1.42,1712,-1,0),('Return shoal',366.27,2.5,1976,-1,0)])

if __name__=="__main__":
    out=root/'PierVisit.cs.txt'
    text=out.read_text(encoding='utf-8-sig')
    lines=['    static readonly (string title,Vector3 origin,Vector3 outward)[] pierBearings={']
    views=[]
    for i,(name,x,y,z,a,b) in enumerate(anchors):
        lines.append(f'        ("{name}",P({x:.4f}f,{y:.4f}f,{z:.4f}f),P({a:.6f}f,0,{b:.6f}f)),')
        run=1.35 if i>=26 else 1.13 if 13<=i<=18 else .88
        lean=1.15 if i>=13 else 1.33
        eye=y+.81 if i>=13 else 1.24
        views.append('\t'.join([f'Pier{i:02d}']+[f'{q:.4f}' for q in [x-a*lean+b*1.09,eye,z-b*lean-a*1.09,x+a*run,y-.21,z+b*run,61]]))
    lines.append('    };')
    out.write_text(text.split('// BEGIN bearings')[0]+'// BEGIN bearings\n'+'\n'.join(lines)+'\n    // END bearings'+text.split('// END bearings')[1],encoding='utf-8-sig')
    (root/'Views.tsv').write_text('\n'.join(views)+'\n')
