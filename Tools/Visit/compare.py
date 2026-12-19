"""Measure the same framed views on either side of the local scene pass."""
import csv,sys
from pathlib import Path
import numpy as np
from PIL import Image,ImageDraw
here=Path('Tools/Visit')
out=here/'Output'
v=list(csv.DictReader(open(here/'Sites.tsv',encoding='utf8'),delimiter='\t'))
def img(s,phase):
 with Image.open(out/phase/(s+'.jpg')) as im:return im.convert('RGB')
def sheets(keys,cols,w,count,name,both=False,previous=None):
 h=w*9//16
 for start in range(0,len(keys),count):
  sub=keys[start:start+count]
  canvas=Image.new('RGB',(w*cols*(1+both),(h+18)*((len(sub)+cols-1)//cols)),(22,24,25));draw=ImageDraw.Draw(canvas)
  for i,label in enumerate(sub):
   x=(i%cols)*w*(1+both);y=(i//cols)*(h+18)
   for phase in (['PRE','POST'] if both else ['POST']):
    source=img(previous[label],'POST') if phase=='PRE' and previous and label in previous else img(label,phase)
    canvas.paste(source.resize((w,h)),(x,y))
    draw.text((x+4,y+h+1),label+'  '+phase,fill='white')
    x+=w
  canvas.save(out/(name+str(start//count)+'.jpg'),quality=93)
if __name__=='__main__':
 if len(sys.argv)>1:
  sheets(sys.argv[1:],2,368,10,'pairs',True);sys.exit()
 res=[]
 for r in v:
  label=r['id']
  if not (out/'POST'/(label+'.jpg')).exists() or not (out/'PRE'/(label+'.jpg')).exists():continue
  a=np.asarray(img(label,'PRE'),dtype=float)
  b=np.asarray(img(label,'POST'),dtype=float)
  delta=np.max(abs(a-b),axis=-1)
  res.append([label,int((delta>21).sum()),int((delta[90:198,173:339]>21).sum()),round(float(b.mean()),1),r['site']])
 with open(here/'Evidence'/'Pairs.tsv','w',encoding='utf8',newline='') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow('site changed centre luminance name'.split());w.writerows(res)
 print(len(res),'pairs',sum(r[1]<40 for r in res),'low change',sum(r[2]<10 for r in res),'low central change')
 print(sorted(res,key=lambda r:r[1])[:6])
 sheets([r[0] for r in res],6,216,48,'overview')
 sheets([r[0] for r in sorted(res,key=lambda r:r[1])[:18]],3,225,18,'weak',True)

