from pathlib import Path
import shutil,sys
T=Path(__file__).resolve().parent
O=T/'Output'
root=T/'Evidence'/'Lace'
for tag in sys.argv[1:]:
 assert tag in ('Pilot','Trial','Reserve','Check','All','Final','Timing')
 src=O/('TiersLace' if tag=='Timing' else 'Lace'+tag)
 dst=root/tag
 report=src.with_suffix('.txt')
 assert all(t in report.read_text(encoding='utf-8-sig') for t in ('same = True','isDirty = False','restored = True'))
 dst.mkdir(parents=True,exist_ok=True)
 shutil.copyfile(report,dst/'Restore.txt')
 files=['Frames.tsv','Probe.tsv','Grid.tsv'] if tag=='Timing' else ['Models.tsv','Views.tsv']
 for f in files:shutil.copyfile(src/f,dst/f)
 for stem in {'Pilot':['RCloth7','RCloth62','C1663L0V0','C1663L0V3'],
              'Trial':['AuthoredRCloth7','FittedC1663L0V0'],
              'Reserve':['BuiltC1665L0V0','FittedC1665L0V0','FittedC2735L1V0'],
              'Check':['BuiltC1664L0V0','FittedC1664L0V0','FittedC2734L1V0'],
              'All':['BuiltC1666L0V0','FittedC1666L0V0'],
              'Final':['C1663L0V0','C1664L0V0','C1665L0V0','C1666L0V0','C2734L1V0','C2735L1V0']}.get(tag,[]):
  for side in ('A','B','MaskA','MaskB'):
   f=stem+side+'.jpg'
   shutil.copyfile(src/f,dst/f)
 if tag=='Final':
  for route in ('Return','Saved','High'):
   (dst/route).mkdir(exist_ok=True)
   for name in ('Profile.tsv','Moves.tsv','Cuts.tsv','Eyes.tsv','Pool.tsv'):
    shutil.copyfile(src/route/name,dst/route/name)
   for point in ('RCloth7','RCloth62','RQuay50','WBend3','WCloth26'):
    for side in ('Auto','Prior'):
     path=src/route/(point+side+'.jpg')
     if path.is_file():shutil.copyfile(path,dst/route/path.name)
  for image in src.glob('C*jpg'):shutil.copyfile(image,dst/image.name)
 if tag=='Timing':
  for stem in ('BankNormal','BankFit','StartNormal','StartBefore'):
   shutil.copyfile(src/(stem+'.jpg'),dst/(stem+'.jpg'))

