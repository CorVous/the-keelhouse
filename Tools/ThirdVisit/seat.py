from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
key=sys.argv[1]
assert key in ['SeatStart','SeatOne','SeatFit','SeatSave','SeatRead','SeatProof','SeatEqual','SeatLast','SeatReload']
s=(t/'StaysSite.cs.txt').read_text(encoding='utf-8-sig')
head=s[:s.index('var list=')].replace('"StaysSite"','"'+key+'"')
tail=s[s.index('System.IO.File.WriteAllLines(outdir+"Cameras'):].replace('cam.targetTexture=null;', 'foreach(var part in draft)if(part)UnityEngine.Object.DestroyImmediate(part);cam.targetTexture=null;').replace('item=report.FirstOrDefault()','shots=rows.Count')
body=(t/'Seat.cs.txt').read_text(encoding='utf-8-sig')
if key in ('SeatEqual','SeatLast'):
 body=body.replace('"SeatOne","SeatFit","SeatSave"','"SeatEqual","SeatLast"').replace('tag=="SeatSave"','tag=="SeatLast"')
 body=body.replace('+"SeatStart/Mesh.tsv"','+"SeatRead/Mesh.tsv"').replace('+"SeatFit/Mesh.tsv"','+"SeatEqual/Mesh.tsv"').replace('+"SeatFit/Pairs.tsv"','+"SeatEqual/Pairs.tsv"')
 body=body.replace('var dir=tag=="SeatOne"?tag:"SeatFit";','var dir="SeatTwin";int keep=int.Parse(System.IO.File.ReadAllLines(directory+"SeatStart/Mesh.tsv")[i].Split(\'\\t\')[3]);int fixedIndices=3*int.Parse(System.IO.File.ReadAllLines(directory+"SeatStart/Mesh.tsv")[i].Split(\'\\t\')[4]);')
 body=body.replace('j<old.Length&&','j<keep&&').replace('t.Take(m.triangles.Length).SequenceEqual(m.triangles)','t.Take(fixedIndices).SequenceEqual(m.triangles.Take(fixedIndices))')
 body=body.replace('for(int j=0;j<4;j++){\n    var target','for(int j=1;j<4;j++){\n    var target')
(o/(key+'.cs.txt')).write_text(head+body+'\n'+tail,encoding='utf8')

