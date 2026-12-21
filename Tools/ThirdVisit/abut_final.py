"""Recheck each installed quarter, its distant model and the two new independent approaches."""
from pathlib import Path
from crossing_slots import crossings
t=Path(__file__).resolve().parent
o=t/'Output'
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=(t/'crossing_audit.py').read_text(encoding='utf-8-sig').split("ref=r'''")[1].split("'''")[0].replace('$FINAL','true')
stage='AbutFinal'
ref=ref.replace('  if(id!=325&&(set99.Length',r'''  if(id==325&&(set99.Length!=3||zero99!=3||single99.Length!=0||tris99!=24206||!mesh99.name.EndsWith(" market")))valid99=false;
  if(id!=325&&(set99.Length''')
ref=ref.replace('"Wide","High","Reserve","Deck"','"Wide","High","Reserve","Deck","Vista","Wade"')
ref=ref.replace('if(profile99=="Reserve"&&failures99!=0)break;',r'''if(profile99=="Vista"&&failures99!=0)break;
  bool vista100=profile99=="Vista",wade100=profile99=="Wade";''')
ref=ref.replace('  if(id==325&&!deck99&&!reserve99)continue;', '')
ref=ref.replace('var scales97=',r'''if(vista100){fov99=88f;bias99=2f;count99=40;}
 if(wade100){fov99=112f;bias99=1f;count99=20;}
 var scales97=''')
ref=ref.replace('    var center97=',r'''    if(vista100){deg=4.375f+j*9f;tilt=new[]{17,3,29,8,-3,14,2,21}[j%8];}
    if(wade100)deg=2.625f+18f*j;
    var center97=''')
ref=ref.replace('    var v=Quaternion.Euler',r'''    if(wade100)tilt=Mathf.Asin((2.1f-center97.y)/(d+(edge97==0?-.03f:.03f)))*Mathf.Rad2Deg;
    var v=Quaternion.Euler''')
ref=ref.replace('if(change>best||change>120)', 'if(change>best||change>120||id==325&&!horizon99&&edge97==0&&((reserve99&&(j==1||j==2||j==6))||(wade100&&j==3)))')
(o/(stage+'.cs.txt')).write_text(crossings(s[:a]+ref+s[b:]).replace('WalkProfiles',stage),encoding='utf8')
