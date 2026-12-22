"""Retain each site's inventory. Revisit the first holdout in reverse plus four fresh cameras."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'ShelterHeld.cs.txt').read_text(encoding='utf8')
assert 'ShelterHeld' in s
s=s.replace('ShelterHeld','ShelterReplay')
s=s.replace('foreach(var site62 in new[]{"Right","West","ReverseHomes","ReverseOrchard","FenWalk"}){',r'''
 views=views.Concat(new[]{new[]{"Mud","-89","-0.32","41","-157","-2","1","84"},
  new[]{"Stem","79","39","-37","28","88","-139","80"},
  new[]{"AtBridge","-7.5","2.04","-12","-2","1","5","80"},
  new[]{"AcrossPier","10.3","2.4","-13.05","19","2.5","5","81"}}).ToArray();
 foreach(var site62 in new[]{"FenWalk","ReverseOrchard","ReverseHomes","West","Right","Mud","Stem","AtBridge","AcrossPier","Pier"}){''')
s=s.replace('System.IO.File.WriteAllLines(outdir+"Parts.tsv",lines106);','System.IO.File.WriteAllLines(outdir+"Parts"+site62+".tsv",lines106);')
s=s.replace('System.IO.File.WriteAllLines(outdir+"Faces.tsv",sums106);','System.IO.File.WriteAllLines(outdir+"Faces"+site62+".tsv",sums106);')
s=s.replace('round105/2+(round105%2==0?step105:modes105.Length-step105-1)','(round105/2+1)+(round105%2!=0?step105:modes105.Length-step105-1)')
s=s.replace('q.n8>32','q.n2>0')
(o/'ShelterReplay.cs.txt').write_text(s,encoding='utf-8')
