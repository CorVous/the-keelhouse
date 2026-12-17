from pathlib import Path
import struct,math
D=Path('Tools/Fanlight/Output')
def tab(s):return [r.split('\t')for r in (D/(s+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
from collections import Counter
sets=tab('Sets');fans=tab('Fans')
def vec(s):return list(map(float,s[1:-1].split(',')))
def src(i):
 name=f'Harp colony {i} fan'
 v=list(struct.iter_unpack('<6f4s',(D/(name+'.v')).read_bytes()))
 t=[a[0]for a in struct.iter_unpack('<H',(D/(name+'.i')).read_bytes())]
 return v,t

# Use the folded blade and rosette vertices of the installed model directly.
def build(i,mode):
 v,t=src(i)
 assert len(v)==5992 and t==[k+j for k in range(0,len(v),4)for j in (0,1,2,0,2,3)]
 pos=[p[:3]for p in v];col=[p[6]for p in v]
 p=[];ix=[];ids={}
 def mix(a,b,s):return tuple(u+(w-u)*s for u,w in zip(a,b))
 def face(h,ps,n):
  js=[]
  for xyz in ps:
   item=struct.pack('<6f4s',*xyz,*v[n][3:6],h)
   if item not in ids:ids[item]=len(p);p.append(item)
   js.append(ids[item])
  for j in range(2,len(js)):
   u,w,q=ps[0],ps[j-1],ps[j]
   a,b,c=(y-x for x,y in zip(u,w));d,e,f=(y-x for x,y in zip(u,q))
   assert (b*f-c*e)**2+(c*d-a*f)**2+(a*e-b*d)**2>1e-11
   ix.extend([js[0],js[j-1],js[j]])
 for k in range(5):
  for j in range(20):
   start=680*k+(j//4)*136+(52+28*(j%4-1) if j%4 else 0)
   stride=4 if j%4 else 8
   lifts=[0,3,5,6] if mode=='Silk' or k==2 else [0,4,6]
   for a,b in zip(lifts,lifts[1:]):
    l=start+a*stride;r=start+(b-1)*stride;u=start+((a+b)//2)*stride
    face(col[u],[pos[l],pos[l+1],pos[r+2],pos[r+3]],u)
    if not j%4 and mode!='Mat':
     l+=8 if a==5 else 4;r+=8 if b==6 else 4
     face(col[l],[pos[l],pos[l+1],pos[r+2],pos[r+3]],l)
   edge=start+5*stride+4
   assert col[edge].hex()=='ebd399ff'
   face(col[edge],pos[edge:edge+4],edge)
 for j in range(54):
  start=3400+j*48
  o=pos[start];r=math.hypot(pos[start+2][0]-o[0],pos[start+2][2]-o[2])
  assert .40<r<1.48
  for k in range(6):
   a=start+8*k;b=start+8*((k+1)%6)
   if mode=='Silk' or (mode=='Lace' and r>.84):
    # Each rosette keeps the six tips. Keep both corners for the notches.
    face(col[a],[o,pos[a+1],pos[a+2],pos[a+3]],a)
   else:
    def lip(h):
     u=mix(o,pos[h+2],.89)
     return u[0],o[1]+r*(.184 if h%16 else .112),u[2]
    face(col[a],[o,lip(a),lip(b)],a)
 assert max(ix)<65535
 (D/f'{mode}{i}.v').write_bytes(b''.join(p))
 (D/f'{mode}{i}.i').write_bytes(struct.pack('<%dH'%len(ix),*ix))
 return (mode,i,len(p),len(ix)//3)
if __name__=='__main__':
 for mode in ['Silk','Mat','Lace']:
  for i in range(6):print(*build(i,mode))
