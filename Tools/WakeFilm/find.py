from take import *
import re
add={}
for title in ['LaceBuild','BloomBuild','HarpBuild','SoilViews']:
 for s in (base.parents[1]/'Assets/Editor/Nightjar'/(title+'.cs')).read_text().splitlines():
  m=re.search(r'(?:s|shot|V)\("([^"]+)",(?:P\()?([-0-9f.,]+)\)?,(?:P\()?([-0-9f.,]+)\)(?:,([0-9]+)\))?;',s)
  if not m:continue
  n=m[1]
  try:a=list(map(float,(m[2]+','+m[3]).replace('f','').split(',')))
  except:continue
  if title=='SoilViews':
   a=[774+a[0],a[2],a[1]-550,774+a[3],a[5],a[4]-550,a[6] if len(a)==7 else 68]
  else:a+=[int(m[4] or 68)]
  if len(a)==7:add[title[0]+n]=a
for k in [0,3,5,8,13,17,19,21,23,24,25,26,27,28,30,32,34,35]:
 j=(k//2)%6;l=k//12;s=1-k%2*2
 z=([179,222,246,277,302,341],[171,216,242,280,308,348],[181,215,242,279,306,343])[l][j]
 x=[-110,-53,75][l]+4.55*math.sin(z*.063+l*4)+2.49*math.cos(z*.094+l*3)-s*(14.3+1.96*math.sin(k*1.384))
 z+=1.94*math.cos(k*1.85)
 add['home'+str(k)]=[x+s*4.54,3.62,z+.09,x-1.2*s,3.23,z+.07,78]
views.update(add)
if __name__=='__main__':
 print(len(add))
 scout('places',add)
 twilight={}
 for t in [1800,2150,3600,5080]:
  for k in ['Sun','Moon','Cape','Harp','WatchFar','LineCrown','Pier','Quay','L13 Canal','B41 Chimes','Hollow','Lark','Reef','West','LineGale']:
   if k in views:twilight[str(t)+k]=take('sun',views[k],light=t)
 scout('sky',twilight)
