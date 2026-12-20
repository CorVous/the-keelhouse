from pathlib import Path
t=Path('Tools/ThirdVisit')
o=t/'Output'
data=[]
for key in ['SeatWays','SeatTwin']:
 lines=(o/key/'Events.tsv').read_text().splitlines()
 data.append([r.split('\t') for r in lines if r.split('\t')[1] in ['District180','Slings Backstays']])
assert len(data[0])==len(data[1])==44
report=['label\tpart\tpriorLevel\tnextLevel\tinstalled\tfull\tchange']
for a,b in zip(*data):
 assert a[:4]==b[:4] and a[4]==b[4]=='0'
 report.append('\t'.join([*a[:4],a[5],b[5],str(int(b[5])-int(a[5]))]))
 if int(a[5]) or int(b[5]):print(report[-1])
for k in [0,1]:
 print('Total',sum(int(a[5]) for a in data[k]))
dest=t/'Evidence/StayPins'
(dest/'Full.tsv').write_text('\n'.join(report)+'\n')
(dest/'FullStatus.txt').write_text((o/'SeatTwin.txt').read_text())

