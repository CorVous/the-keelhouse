from pathlib import Path
import numpy as np
O=Path(__file__).resolve().parent/'Output'
from PIL import Image,ImageDraw
p=O/'WarpHold'
q=Image.new('RGB',(3*480,3*270))
for j,yaw in enumerate(['','-11','11']):
 def read(m):return np.fromfile(p/('ReverseCrest'+m+yaw+'.rgb'),np.uint8).reshape(1080,1920,3).astype('i2')[::-1]
 a=read('normal');b=read('shortPair');c=read('normal2')
 d=abs(a-b).max(2);e=abs(a-c).max(2)
 y,x=np.where(d>8)
 print(yaw,len(y),np.percentile(y,[0,10,50,90,100]),np.percentile(x,[0,10,50,90,100]))
 ab=Image.fromarray(np.uint8(a)).resize((480,270));q.paste(ab,(0,270*j))
 for i,m in enumerate([d,e]):
  pic=ab.point(lambda v:v*.44)
  draw=ImageDraw.Draw(pic)
  for y,x in zip(*np.where(m>8)):
   draw.point((x//4,y//4),fill=(255,60,0))
  q.paste(pic,(480*(i+1),270*j))
q.save(O.parent/'Evidence/RainCosts/WarpHold/CrestTest.png')
