"""Generate a second cut without touching the originals. Run from Nightjar."""
import csv,json,math,sys
from pathlib import Path

base=Path(__file__).resolve().parent
foot=base/'Output'
visit=base.parent/'Visit'
out=foot/'RedSail'
out.mkdir(exist_ok=True)
old=[json.loads(s) for s in (foot/'edit.jsonl').read_text().splitlines()]
source=[(r['name'],i) for r in old for i in range(r['frames'])]
assert len(source)==3456
aim={}
with (visit/'Sites.tsv').open(encoding='utf-8-sig') as f:
 for r in csv.DictReader(f,delimiter='\t'):
  aim[r['id']]=tuple(float(r[p+d]) for p in ('eye','target') for d in 'XYZ')
with (visit/'Evidence/trades.tsv').open(encoding='utf-8-sig') as f:
 for r in csv.reader(f,delimiter='\t'):
  aim[r[0]]=tuple(map(float,r[1:7]))
# endpoints use fraction of the scout stand-off, lateral offset and lift in metres, vertical framing and lens
shots=[
 ('Fish','Craft075',18.75,21.90,(1.29,-.105,.09,.015,40),(.95,.074,.018,.014,41)),
 ('Shears','ShoreLife001',24.25,26.65,(1.02,-.31,.10,-.008,46),(.76,.11,-.065,.01,44)),
 ('Loom','Craft079',26.65,29.65,(1.33,-.10,.056,.066,42),(.91,.068,-.075,.025,39)),
 ('Sail','Craft068',29.65,33.50,(.80,-.06,-.083,.048,40),(1.43,.155,.065,.044,42)),
 ('Tern','LinesLife032',107.0,109.86,(.93,-.31,.10,.105,43),(.64,.15,.11,.081,42))]
def camera(key,mode):
 x,y,z,a,b,c=aim[key]
 scale,slide,lift,up,lens=mode
 d=math.hypot(a-x,c-z)
 return [a+(x-a)*scale+slide*(c-z)/d,b+(y-b)*scale+lift,c+(z-c)*scale-slide*(a-x)/d,a,b+up,c,lens]
def plan():
 rows=[]
 for name,key,start,end,a,b in shots:
  i,j=round(start*24),round(end*24)
  rows.append([name,i,j-i,*camera(key,a),*camera(key,b)])
  source[i:j]=[(name,k) for k in range(j-i)]
 with (out/'moves.tsv').open('w',newline='') as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 print([(n,f) for n,s,f,*_ in rows])
if __name__=='__main__':plan()

