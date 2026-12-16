from select_lod import *
options={r[0]:r for r in tsv('Candidates')}
def assess(row):
 views=[list(map(int,a.split(',')))for a in row[1:]]
 def rates(v):
  a,b,match,edge,miss,occ,g=v
  ar=max(64,a,b)
  return abs(a-b)/ar,edge/ar,miss/ar,occ/ar,g/(255*ar),miss
 return [max(x)for x in zip(*(rates(v) for v in views))]+[max(v[0] for v in views)]
records={row[0]:assess(row) for row in tsv('Silhouettes')}
def qualify(limits):
 return [options[key]for key,v in records.items()if all(a<=b for a,b in zip(v,limits)) and v[6]>0]
def summary(rows):
 count=Counter()
 for r in rows:count[r[5]]+=(int(r[7])-int(r[8]))*int(r[9])
 print(len(rows),sum(count.values())//31,count.most_common(4))
if __name__=='__main__':
 picked=[r for r in qualify((.08,.12,.002,.09,.052,20))if (int(r[7])-int(r[8]))*int(r[9])>10000]
 summary(picked)
 docks=['2057000112','1006587144']
 boards=[]
 for key in docks:
  b=lookup[options[key][2]]
  boards.append((key,b[2],b[3]))
 for name,rows in [('Boards',boards),('Selected',picked)]:
  with (out.parent/(name+'.tsv')).open('w',encoding='utf-8',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
