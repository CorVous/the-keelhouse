"""Compare paired night views without enhancing exposure."""
from compare import out,Image,ImageDraw
import numpy as np
views=[s.split('\t')[0] for s in (out/'Night.tsv').read_text().splitlines()]
diff=[]
for name in views:
 pair=[np.asarray(Image.open(out/root/'Night'/(name+'.jpg'))).astype(float) for root in ['Light','FinalLight']]
 delta=pair[1]-pair[0]
 diff.append((round(float(abs(delta).mean()),3),name,round(float(delta.mean()),3)))
print(sorted(diff,reverse=True)[:6])
print(sum(d[0]==0 for d in diff),'identical night views')
for idx in range(0,len(views),25):
 pic=Image.new('RGB',(1100,710))
 for i,name in enumerate(views[idx:idx+25]):
  x=i%5*220;y=i//5*142
  pic.paste(Image.open(out/'FinalLight'/'Night'/(name+'.jpg')).resize((220,124)),(x,y))
  ImageDraw.Draw(pic).text((x+3,y+125),name)
 pic.save(out/('nightcheck'+str(idx)+'.jpg'),quality=92)

