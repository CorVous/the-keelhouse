from pathlib import Path
import shutil
T=Path(__file__).resolve().parent
E=T/'Evidence/Widen'
O=T/'Output/WalkProfiles'
restore=O.with_suffix('.txt')
assert all(x in restore.read_text(encoding='utf-8-sig') for x in ['same = True','isDirty = False','restored = True'])
for tag,n in [('Saved',425),('Return',425),('High',850)]:
 a=O/tag;b=E/tag;b.mkdir(parents=True,exist_ok=True)
 assert len((a/'Moves.tsv').read_text().splitlines())==n
 shutil.copyfile(restore,b/'Restore.txt')
 for f in ('Moves','Pool','Profile','Eyes','Cuts'):
  shutil.copyfile(a/(f+'.tsv'),b/(f+'.tsv'))
 for key in ('WBend3','WBend10','WQuay17','WCloth26','WYera12','WCloth71','RCloth7','RCloth15','RQuay50','RYera21','RYera15'):
  for suf in ('Auto','Prior'):
   f=a/(key+suf+'.jpg')
   if f.is_file():shutil.copyfile(f,b/f.name)

