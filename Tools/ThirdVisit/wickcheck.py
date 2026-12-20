from pathlib import Path
import csv,sys,collections,shutil
T=Path(__file__).resolve().parent
W=T/'Output/Wick'
def read(p):return list(csv.reader(p.open(),delimiter='\t'))
def check(phase):
 d=W/phase
 sockets={tuple(r[:3]) for r in read(W/'Sockets.tsv')}
 if phase=='Pilot':sockets={k for k in sockets if k[0]=='Turnmouth'}
 total=0
 data=read(d/'Contacts.tsv')
 assert {tuple(r[1:4]) for r in data}==sockets
 for key in sorted(sockets):
  tag=key[0]
  posts={'-37',*({'Lee trumpet':['644','646'],'Turnmouth':['645','646'],'Scallop':['657','658']}[tag])}
  lamps=set({'Lee trumpet':['13371','13373','13375','-517'],'Turnmouth':['2355','2356','-159'],'Scallop':['2358','2359','-159']}[tag])
  got=[r for r in data if tuple(r[1:4])==key]
  assert len(got)==len(lamps|posts) and {r[0] for r in got}==lamps|posts
  for k,_,_,_,n,cap,err,low,high in got:
   floor,tip=(-.15,1.08) if k in posts else (1.06,1.41)
   assert (int(n),int(cap))==((8,9) if k in posts else (16,18))
   assert float(err)<.00025 and abs(float(low)-floor)<.0001 and abs(float(high)-tip)<.0001
  total+=len(posts)*len(lamps)
 stock={r[0]:int(r[4]) for r in read(W/'Stock.tsv')}
 delta=sum(int(r[3])-stock[r[0]] for r in read(d/'Hash.tsv'))
 print(phase,len(data),len(sockets),total,delta,max(float(r[6]) for r in data))
 if phase!='Saved':
  table=read(d/'Replace.tsv')
  change=collections.Counter((n,before) for *_,before,n in table)
  print(change)
  assert len(table)==len(data)-2*len(sockets)
  assert delta==sum(int(n)-int(before) for *_,before,n in table)
 if phase=='Trial':
  assert total==354 and len(data)==226 and delta==1684
  (d/'Passed.txt').write_text('36 positions / 226 connections / 354 pairs')
 if phase=='Saved':
  e=T/'Evidence/WickPost'
  e.mkdir(exist_ok=True)
  for k in ('Stock','Sockets','Scene'):shutil.copyfile(W/(k+'.tsv'),e/(k+'.tsv'))
  for k in ('Contacts','Hash'):
   f=d/(k+'.tsv')
   assert f.read_bytes()==(W/'Trial'/f.name).read_bytes()
   shutil.copyfile(f,e/f.name)
  shutil.copyfile(W/'Trial/Replace.tsv',e/'Replace.tsv')
if __name__=='__main__':
 check('Pilot')
 check('Trial')
 if sys.argv[1]=='saved':check('Saved')
