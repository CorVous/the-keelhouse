"""Replay the trial and reserved views on the saved asset and directly test old switches."""
from pathlib import Path
import subprocess,sys
t=Path(__file__).resolve().parent
o=t/'Output'
for name in ['PeripheryFinal','PeripheryHold']:
 subprocess.run([sys.executable,'-B',str(t/'periphery_check.py'),name],check=True)
p=o/'PeripheryFinal.cs.txt'
s=p.read_text(encoding='utf-8')
r=(o/'PeripheryHold.cs.txt').read_text(encoding='utf-8')
u=r[r.index('   float angle=j<4'):r.index('   float dist96=')].replace('float angle=','angle=').replace('float incline=','incline=').replace('j<','h103<')
s=s.replace('  for(int j=0;j<9;j++){',r'''
  for(int j=0;j<(idx==3775?57:idx==3771?25:21);j++){
   int h103=j-9;
   bool close103=idx==3771&&j>=21;''')
s=s.replace('   float dist96=near96?2.6f:range96;',r'''
   if(j>=9){
    $REST
   }
   if(j>=21){
    angle=close103?36f+90f*(j-21):1.125f+10f*(j-21);
    incline=close103?26f:new[]{.75f,1.5f,5.25f,2f,7f,15f}[(j-21)%6];
   }
   float dist96=close103?2.6f:range96;'''.replace('$REST',u))
s=s.replace('   float ray102=',r'''   if(j>=9)fraction102=new[]{-.84f,.84f,-.93f,.93f}[h103%4];
   if(j>=21)fraction102=close103?0f:(j%2==0?.89f:-.89f);
   float ray102=''').replace('mark102.x<.045||mark102.x>.955','mark102.x<.033||mark102.x>.967')
s=s.replace('if(!near96&&d>best96)', 'if(!close103&&d>best96)').replace('if(d>120||near96)','if(d>120||close103&&d>0)')
s=s.replace(' var ids77=new',r''' var old103=new List<string>{"group\tkey\toriginalDistance\tstillVisible\tjump\tinsideError\trepeat"};
 var ids77=new''')
s=s.replace('  System.IO.File.WriteAllLines(outdir+"Models.tsv"', '  System.IO.File.WriteAllLines(outdir+"Original.tsv",old103);\n  System.IO.File.WriteAllLines(outdir+"Models.tsv"')
s=s.replace('   if(d>120||close103',r'''
   if(idx==3774&&(j==7||j==8)||idx==3780&&j==1){
    float original103=oldRange102/(2*Mathf.Tan(57.5f*Mathf.Deg2Rad));
    var oldArm103=Quaternion.Euler(-(j==1?el102:Mathf.Asin(1.39f/original103)*Mathf.Rad2Deg),angle,0)*Vector3.forward;
    var oldEye103=origin77+oldArm103*original103;
    float oldTurn103=Mathf.Asin(Mathf.Clamp(Mathf.Sin(ray102)/Mathf.Sqrt(1-oldArm103.y*oldArm103.y),-.99999f,.99999f));
    host.transform.rotation=Quaternion.Euler(Mathf.Atan2(oldArm103.y,Mathf.Sqrt(1-oldArm103.y*oldArm103.y)*Mathf.Cos(oldTurn103))*Mathf.Rad2Deg,angle+180f-oldTurn103*Mathf.Rad2Deg,0);
    host.transform.position=oldEye103;ready=false;set(oldEye103,label+"old");cam.Render();
    var first103=Snap();var show103=Force77(0);var hide103=Force77(-1);
    var previous103=Sample96(1.01f);var next103=Sample96(.99f);
    old103.Add(string.Join("\t",idx,label,original103,Diff(first103,hide103),Diff(previous103,next103),Diff(first103,show103),Diff(first103,Snap())));
    Save(first103,label+"Original");
   }
   if(d>120||close103''')
p.write_text(s,encoding='utf-8')
