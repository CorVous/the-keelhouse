from channel import *
shots=[]
for n in graph:
 for k,pts in graph[n].items():
  p=locations[n];a=bearing(n,k)
  r=scale(n)
  foot=along(pts,.05)
  camera=(p[0]-math.sin(a)*r*.96,p[1]+1.49,p[2]-math.cos(a)*r*.96)
  dest=along(pts,3.15*r)
  aim=(dest[0],dest[1]+min(.27,.32*r),dest[2])
  shots.append([n+'-'+k,*camera,*aim,82])
put('Leaving.tsv',shots)

