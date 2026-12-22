"""Freeze the pilot decision, compare installed results and isolate the five transforms."""
import csv, sys, shutil, subprocess, hashlib
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
p=o/'Pinion'
e=t/'Evidence/Pinion'
def rows(tag, file='Pairs'):
 with (o/('Pinion'+tag)/(file+'.tsv')).open(encoding='utf-8-sig') as f:
  return list(csv.reader(f,delimiter='\t'))
r=rows("Family")
assert len(r)==80
a,b=r[::2],r[1::2]
assert len({tuple(row[:2]) for row in a})==40
assert rows('Pilot')[:1][0][:7]==a[4][:7]
for old,fit in zip(a,b):
 assert old[:2]==fit[:2] and old[2]=='False' and fit[2]=='True'
 assert int(fit[5])<=int(old[5])+20 and int(fit[6])<=int(old[6])+20 and int(fit[7])<=5 and int(fit[3])==0
def total(data,i):
 return sum(int(z[i]) for z in data[5:] if z[1]!='0')
for i in (5,6):
 assert total(b,i)<.2*total(a,i)
if '--trial' in sys.argv:
 (p/'Passed.txt').write_text('40 pairs checked')
 sys.exit()
c=rows('Saved')
assert len(c)==40
for fit,saved in zip(b,c):
 assert fit[:3]==saved[:3] and max(abs(int(fit[i])-int(saved[i])) for i in range(3,8))<=5
print('Held-out moving totals',[(total(a,i),total(c,i)) for i in (5,6)])
checks=rows('','Bind')
assert len(checks)==356 and max(float(z[-1]) for z in checks)<.001
print('Sampled vertices',sum(int(z[-2]) for z in checks))
trace=rows('SavedRoute','Crossings')
assert len(trace)==1212 and all(0<=int(z[5])<4 for z in trace)
switch=[z for z in trace if int(z[6])>=0]
assert len(switch)==34 and all(int(z[6])==0 for z in switch)
print('Strongest transition',max(switch,key=lambda z:int(z[7])))
# Merge the two child and three parent records only. Preserve parallel edits on disk and off branch.
scene='Assets/Scenes/Keelhouse.unity'
old=(p/'Before.unity').read_bytes()
assert hashlib.sha256(old).hexdigest()=='5bbe1a79c19be590a7e20efe9f53146721b77b63e2bff88c013f15bd8b5fb25c'
new=Path(scene).read_bytes()
base=subprocess.check_output(['git','show','90d5b358:'+scene])
def body(buf,uid):
 i=buf.index(b'--- !u!4 &%d\n'%uid)
 return buf[i:buf.index(b'\n--- !u!',i)]
rev=old
for uid in (428658604,1164375805,1782661232,2050858268,1917115097):
 before,after=body(old,uid),body(new,uid)
 assert before==body(base,uid) and after!=before
 base=base.replace(before,after,1)
 rev=rev.replace(before,after,1)
assert rev==new
(p/'Branch.unity').write_bytes(base)
e.mkdir(exist_ok=True,parents=True)
for file in ('Gear','Chain','Bind','Buffers'):
 shutil.copyfile(p/(file+'.tsv'),e/(file+'.tsv'))
for tag in ('Pilot','Family','Saved'):
 shutil.copyfile(o/('Pinion'+tag)/'Pairs.tsv',e/(tag+'.tsv'))
shutil.copyfile(o/'PinionSavedRoute/Crossings.tsv',e/'Crossings.tsv')
for key in ('In3661','Out634'):
 for tag,flag,tier in [('Family','O','District'),('Saved','F','Close'),('Saved','F','District')]:
  name=key+'_44'+flag+tier+'.jpg'
  shutil.copyfile(o/('Pinion'+tag)/name,e/name)
for view in ('Out642_44','In3633_27.5'):
 for mode in ('Prior','Auto'):
  name=view+mode+'.jpg'
  shutil.copyfile(o/'PinionSavedRoute'/name,e/name)

