"""Eight separate upholstered places on the four sections of a Gale bench."""
from pathlib import Path
import sys
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
from menders import *
import menders
menders.home=here
begin()
for side in sides:
 for z in [-2.203,-.973,.973,2.203]:
  p=V(side*.515,0,z)
  tint,shadow=('2a7774','194946') if side==1 else ('304e72','1e334d')
  def band(y,w,d):
   return [p+V(x,y,k) for x,k in [(w,-d+.045),(w,d-.045),(w-.045,d),(-w+.045,d),(-w,d-.045),(-w,-d+.045),(-w+.045,-d),(w-.045,-d)]]
  a=band(.516,.224,.524);b=band(.546,.24,.534)
  c=band(.555,.24,.534);d=band(.576,.219,.512)
  # Order around XZ is clockwise from above for the face helper.
  for low,high,col in [(a,b,shadow),(b,c,'dca363'),(c,d,tint)]:
   for i in range(8):face(col,low[i-1],low[i],high[i],high[i-1])
  face(tint,*d);face(shadow,*a[::-1])
  for s in sides:
   for offset,width,col in [(.43,.031,'e5ae69'),(.393,.009,'fce1b2')]:
    u=p+Z*s*offset+Y*.578
    face(col,u-X*.216-Z*width/2,u+X*.216-Z*width/2,u+X*.216+Z*width/2,u-X*.216+Z*width/2)
finish('Gale cushions',O)
(here/'pads.tsv').write_text('\t'.join(map(str,models[0]))+'\n')

