from spans import tab,raw,d,candidates,mid
import math
base=d.parent.parent
master=[l for l in (base/'Brine/Views.tsv').read_text().splitlines() if l]
# Anchor eye heights to the authored board tops.
roads={0:'WestRoad',1:'EastRoad',2:'Dune',3:'Salt',6:'EastSalt',8:'Fern',9:'South',10:'Gauge',11:'Kite',14:'Plume',19:'Reeds',24:'Creek',25:'WestSalt'}
for i,key in roads.items():
 _,a=candidates(i)
 for n,k in enumerate([len(a)//4,3*len(a)//4]):
  eye=a[k][4]
  target=a[k+int(math.copysign(6,1-2*n))][4]
  pt=(*[eye[0],eye[1]+1.63,eye[2]],target[0],target[1]+1.0,target[2])
  master.append(key+str(n)+'\t'+'\t'.join(f'{v:.5f}' for v in pt)+'\t74')
master.extend(['Rain\t730\t132\t1405\t688\t4\t854\t67','Inlet\t530\t78\t635\t631\t2\t1235\t72','Fens\t250\t44\t1250\t745\t8\t1046\t82','Trestle\t530\t-2.2\t3583\t525\t8\t3566\t74','Sea\t530\t1\t4102\t530\t21\t3422\t65','Long\t544\t136\t2435\t545\t13\t3781\t75'])
(base/'Trusses/Views.tsv').write_text('\n'.join(master)+'\n')
