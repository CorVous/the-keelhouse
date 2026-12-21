"""Compare the exact trajectory keys. Keep lateral deflection distinct from a fall."""
from pathlib import Path
import csv,collections
T=Path(__file__).resolve().parent
def table(tag,file='Cross'):
    with (T/'Evidence'/'Splice'/tag/(file+'.tsv')).open(encoding='utf-8-sig') as f:
        return list(csv.DictReader(f,delimiter='\t'))
def walk(tag):
    return {tuple(row[k] for k in ('Id','End','Side','Offset','Radius','Yaw')):row for row in table(tag)}
def fall(row):
    return float(row['Drop'])>.30
if __name__=='__main__':
    for original,trial,saved,n,count in [('Before','Patch','Saved',1674,18),('DiagonalBefore','Angle','Final',2232,40),('HoldBefore','HoldTrial','HoldSaved',2232,39)]:
        a,b,c=map(walk,[original,trial,saved])
        assert len(a)==n and a.keys()==b.keys()==c.keys()
        assert sum(map(fall,a.values()))==count
        assert not any(map(fall,b.values())) and not any(map(fall,c.values()))
        outside=[p for p in a if p[:2] not in [('7','0'),('4','0'),('4','1')]]
        assert all(a[p]==c[p] for p in outside)
        print(saved,n,count,'to 0, unaffected tests',len(outside),'trial differences',sum(b[p]!=c[p] for p in a),'largest drop',max(float(x['Drop']) for x in c.values()),'traces with any air',sum(int(x['Air'])>0 for x in c.values()))
    for tag in ['HoldBefore','HoldTrial','HoldSaved']:
        r=table(tag,'Forward')
        assert len(r)==162 and all(int(x['Air'])==int(x['Block'])==0 and float(x['Drift'])<.001 for x in r)
        print(tag,'through',len(r),'max rise or fall per 35 mm',max(float(x['Peak']) for x in r))
    for tag,n in [('Trial',7),('Diagonal',4)]:
        assert sum(map(fall,walk(tag).values()))==n
