"""Report the isolated shoreline problem before changing its export."""
import csv,re,shutil
from pathlib import Path
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/QuayLens'
def keep(file):
 shutil.copyfile(file,E/file.name)
def recover(tag):
 p=O/(tag+'.txt')
 status=p.read_text(encoding='utf-8-sig')
 assert all(x in status for x in ['same = True','isDirty = False','restored = True','reverted = 0','Count = 1370'])
 assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',status)
 keep(p)
def read(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def initial():
 recover('QuayLens')
 q=O/'QuayLens'
 for n in ['Parts.tsv','Frames.tsv','Bias.txt']:keep(q/n)
 assert (q/'Bias.txt').read_text(encoding='utf-8-sig').strip()=='2 2'
 rows=read(q/'Frames.tsv')
 assert len(rows)==150
 keys=['id','view','cut','side']
 coords={tuple(row[k] for k in keys) for row in rows}
 assert len(coords)==30
 with (E/'Switches.tsv').open('w',encoding='utf8',newline='') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow(keys+'metres predicted active redraw8 same8 hidden8 visible mid32 final32 reference32'.split())
  for site in sorted(coords):
   arms={int(r['force']):r for r in rows if tuple(r[k] for k in keys)==site}
   assert set(arms)=={-1,0,1,2,3}
   r=arms[-1]
   pred=int(r['level'])
   assert int(r['n8'])==int(arms[pred]['n8'])==0
   active=int(r['shown'+str(pred)])
   vis='yes' if int(arms[3]['n8']) else 'occluded' if active else 'district'
   w.writerow([*site,r['metres'],pred,active,r['n8'],arms[pred]['n8'],arms[3]['n8'],vis,arms[1]['n32'],arms[2]['n32'],arms[0]['n32']])
   if site[0]=='493' and (site[2]=='-1' or (site[1]=='Wide' and site[3]=='1')):
    keep(q/('_'.join(site)+'_auto.jpg'))
 keep(q/'493_Desktop_-1_0_2.jpg')
def variants():
 recover('QuayParts')
 q=O/'QuayParts'
 for n in ['Scores.tsv','State.txt']:keep(q/n)
 rows=read(q/'Scores.tsv')
 assert len(rows)==120
 arms=[-4,-3,-2,-1,6,10,15,20,25,30,40,60]
 with (E/'Variants.tsv').open('w',encoding='utf8',newline='') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow('arm faces verts sum8 sum32 worst32 pier32 high32 out32'.split())
  for a in arms:
   group=[row for row in rows if int(row['cut'])==a]
   assert len(group)==10 and len(set((r['view'],r['pose']) for r in group))==10
   assert len(set(r['faces'] for r in group))==1
   def counts(key):return [int(r[key]) for r in group]
   def diff(fov,key):
    r,=[r for r in group if r['pose']==key and r['view']==str(fov)]
    return int(r['n32'])
   out=[a,group[0]['faces'],group[0]['vertices'],sum(counts('n8')),sum(counts('n32')),max(counts('n32')),diff(80,'Pier'),diff(112,'High'),diff(80,'Out')]
   print(*out)
   w.writerow(out)
   if a==-4:assert out[3]==0
if __name__=='__main__':initial();variants()
