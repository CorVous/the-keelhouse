from targets import d,tab,groups
def choose(r):
 k,near,far=r[:3]
 return k not in ("4640","4642","4689","4874","5221","5223") and r[-1].startswith(('Bank ','Root profile','Horizon detail')) and int(far)<.70*int(near) and int(near)-int(far)>=300
def cut(r):
 if r[0] in ("4876","4646"):return 2380
 if r[-1].startswith('Bank '):return 2020
 if r[-1].startswith('Root '):return 2020
 if r[0] in ('4652','4654','4656','4658','4660','4662','4664','4666','4668'):return 2240
 return 1790
def record(r):
 k=r[0]
 return '\t'.join([k,str(cut(r)),groups[k][0][5] if k in groups else '-',r[-1]])
if __name__=='__main__':
 b=[r for r in tab('Built') if choose(r)]
 (d/'Shortlist.tsv').write_text(''.join(record(r)+'\n' for r in b))
 print(len(b),sum(int(r[1])-int(r[2])for r in b))
