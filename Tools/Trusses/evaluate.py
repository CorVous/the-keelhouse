from spans import d,tab
import math
views=[l.split('\t') for l in (d.parent/'Views.tsv').read_text().splitlines()]
src=tab('Input')
def cost(v,centre,span,cuts,values,bias=2):
 ratio=span*bias/(2*math.tan(math.radians(float(v[7])/2))*math.dist(centre,map(float,v[1:4])))
 return next(x for c,x in zip(cuts,values) if c<=ratio)
def original(i,v):
 a=src[4*i+1:4*i+4]
 return cost(v,list(map(float,a[0][12][1:-1].split(','))),float(a[0][10]),[float(r[11])for r in a],[int(r[8])for r in a])
def pred(x,v,pad=32,low=165):
 radius=float(x[11]);span=radius*2;guard=2*math.tan(math.radians(55))
 return cost(v,list(map(float,x[8:11])),span,[min(.85,span/guard/(pad+radius)),span/guard/(low+radius),0],[int(x[i+3])-int(x[i])for i in [2,3,4]])
if __name__=='__main__':
 for i in range(30):
  if i in (12,18):continue
  t=[]
  for length in (54,80):
   pieces=[x for x in tab('Run'+str(length)) if int(x[0])==i]
   scores=[original(i,v)-sum(pred(x,v)for x in pieces) for v in views]
   t.append([len(pieces),scores[0],round(sum(scores)/len(scores)),min(scores)])
  print(i,src[4*i][1][5:-5],*t)
