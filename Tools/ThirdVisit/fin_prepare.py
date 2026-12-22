from pathlib import Path
import sys
t=Path(__file__).resolve().parent
tag=sys.argv[1]
assert tag in ['FinTrial','FinSave','FinSaved']
base=(t/'FinViews.cs.txt').read_text(encoding='utf-8-sig')
body=(t/'FinSetup.cs.txt').read_text(encoding='utf-8-sig')
text=base.replace('// patch',body).replace('string tag="FinBefore"',f'string tag="{tag}"').replace('foreach(string key in new[]{','if(tag!="FinSave")foreach(string key in new[]{')
(t/'Output'/(tag+'.cs.txt')).write_text(text,encoding='utf8')
