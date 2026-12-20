"""Run before and after on the same three oblique views plus new side and elevated views."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
v=(o/'ShoalSavedMask.cs.txt').read_text(encoding='utf-8-sig')
a=v.index('  if(outdir.Contains("Mask"))')
b=v.index(' }finally{foreach(var entry7',a)
s=v[a:b]
s=s.replace('foreach(var record7 in changed7){','''for(int h8=0;h8<pool.Length;h8++){
     if(!members[h8][0].renderers.Any(x=>x))continue;
     var nm8=members[h8][0].renderers.First(x=>x).name;
     if(!new[]{"Sound ","Salt ","Gale "}.Any(x=>nm8.StartsWith(x))||!(nm8.EndsWith(" canopy")||nm8.EndsWith(" landing")))continue;
     var record7=string.Join("\\t",h8,pool[h8].name,nm8,"","",string.Join(" ",members[h8].Select(l=>sizes[h8]/l.screenRelativeTransitionHeight)));''')
s=s.replace('if(!(label7.StartsWith("Cabin ")||label7.EndsWith(" canopy")||label7=="Open tide"))continue;', '')
s=s.replace('k<lev7.Length-1','k<lev7.Length').replace('dir7<3','dir7<5').replace('76f,90f,104f','76f,90f,104f,112f,83f').replace('-8f,5f,-3f','-8f,5f,-3f,-26f,11f').replace('-91,146,37','-91,146,37,-23,89').replace('new[]{4,5}','new[]{5}').replace('var to7=Capture7(k+1);','var to7=k+1<lev7.Length?Capture7(k+1):new Color32[from7.Length];')
s=s.replace('if((idx7==250||idx7==234||idx7==615||idx7==301||idx7==363)&&k==0&&dir7==0)','if((idx7==234||idx7==354||idx7==295)&&k==1&&dir7==2)')
s=s.replace('  }\n }\n','''  }
  foreach(int idx8 in new[]{234,354,295}){
   var center8=centersLocal[idx8];
   foreach(int dist8 in new[]{100,127,175,225,265}){
    cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=90f;
    host.transform.position=center8+new Vector3(-.91f,.13f,.395f).normalized*dist8;
    host.transform.LookAt(center8);ready=false;set(host.transform.position,"View"+idx8);
    Save(Snap(),"View"+idx8+"At"+dist8);
   }
  }
 }
''')
assert s.count('int idx8')==1
for name in ['ShoalSavedMaskSounderOld','ShoalSavedMaskSounderNew']:
 (o/(name+'.cs.txt')).write_text((v[:a]+s+v[b:]).replace('ShoalSavedMask',name),encoding='utf-8')

