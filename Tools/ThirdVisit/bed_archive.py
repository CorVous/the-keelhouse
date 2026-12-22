from pathlib import Path
import shutil
t=Path(__file__).resolve().parent
o=t/'Output'
proof=t/'Evidence'/'Tuning'
for label in ['BedStudy','BedTrial','BedCheck','BedSaved','BedFinal']:
 src=o/label
 dst=proof/label
 dst.mkdir(parents=True,exist_ok=True)
 shutil.copy2(o/(label+'.txt'),proof)
 for f in src.glob('*.tsv'):shutil.copy2(f,dst)
 for pose in ('Beds4Eye2','Beds4Crane64','Beds4Swap0A1','Beds4Swap1A2','Beds9Swap0A2','Beds23Swap0A2','Beds23Swap1A6','Beds23Old0A2','Beds9Old0A2','Beds4Old1A2'):
  for f in src.glob(pose+'L*.jpg'):
   shutil.copy2(f,dst)

