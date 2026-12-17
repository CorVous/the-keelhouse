"""Checks for the original gate crossings and the local reach study."""
from pathlib import Path
import math,struct
from spans import d,tab
p=d.parent
choices={int(a[0]):a for a in [r.split('\t') for r in (p/'Choices.tsv').read_text().splitlines()]}
views=[r.split('\t')for r in (p/'Views.tsv').read_text().splitlines()]
def guard(mode):
 rows=tab(mode+'/Parts')
 keys=set()
 for i,(key,n,close,far)in choices.items():
  ran=[r for r in tab('Run'+n)if r[0]==key]
  for j in range(3):
   cut=[r for r in rows if int(r[0])==i and int(r[2])==j]
   assert len(cut)==len(ran) and cut[0][8]=='0' and cut[-1][9]==tab('Input')[4*i+j+1][8]
   for a,b in zip(cut,cut[1:]):assert a[9]==b[8]
   for a,r in zip(cut,ran):
    assert a[8:10]==[r[2+j],r[5+j]] and int(a[9])>int(a[8])
    assert a[3]not in keys
    keys.add(a[3])
    radius=float(r[11])
    s=float(a[5])
    z=lambda idx:s/(2*math.tan(math.radians(55))*float(a[idx]))-radius
    assert z(6)+.002>=float(close)and z(7)+.002>=float(far)
    assert float(r[12])<=.055
 return len(rows)//3
def trial(mode):
 n=guard(mode)
 t=tab(mode+'/Stats');pix=tab(mode+'/Pixels')
 assert len(t)==len(views)*2==2*len(pix)
 total=lambda r:sum(map(int,r[2:5]))
 delta=[]
 for a,b,q,r in zip(t[::2],t[1::2],pix,views):
  assert a[0]==b[0]==q[0]==r[0] and a[1]=='Before' and b[1]=='After'
  assert 0<=total(a)<=len(choices) and 0<=total(b)<=n
  delta.append((a[0],int(a[5])-int(b[5]),total(b)-total(a),int(q[2]),int(q[3])))
 print(mode,n,'saved',sum(r[1]for r in delta),'max changed pixels',max(r[3]for r in delta),'strong',max(r[4]for r in delta))
 return delta
if __name__=='__main__':
 for mode in ('Standard','Wide'):trial(mode)
