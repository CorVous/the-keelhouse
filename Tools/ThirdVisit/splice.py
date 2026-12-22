from pathlib import Path
import sys
T=Path(__file__).resolve().parent
tag=sys.argv[1]
assert tag in ['Before','Trial','HoldBefore','HoldTrial','HoldSaved','Patch','Angle','DiagonalBefore','Diagonal','Apply','Rebind','Saved','Final']
base=(T/'Splice.cs.txt').read_text()
rig=(T/'BowFamily.cs.txt').read_text()
head=rig[rig.index('var rows='):rig.index('Vector3 P(')].replace('var report=new List<string>();','').replace('Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;','')
cleanup=rig[rig.index(' cam.targetTexture=null;'):rig.index('return new{sc.isDirty')]
r=(T/'SeedRim.cs.txt').read_text()
r=r[r.index('var results='):r.index('}finally')].replace('try{','').replace('if((id==4&&end==1)!=pilot)continue;','')
r=r.replace('in new[]{.17f,.245f,.32f}', 'in (diag?new[]{.195f,.265f}:new[]{.17f,.245f,.32f})').replace('for(int k=-15;', 'foreach(float yaw in (diag?new[]{-17f,17f}:new[]{0f}))for(int k=-15;')
r=r.replace('var begin=centre+forward*k*.05f;', 'var begin=centre+forward*(k*.05f-2*Mathf.Tan(yaw*Mathf.Deg2Rad));var velocity=(dx+forward*Mathf.Tan(yaw*Mathf.Deg2Rad)).normalized;')
r=r.replace('ctl.Move(dx*.043f','ctl.Move(velocity*.043f').replace(r'\tPos"',r'\tPos\tYaw"').replace('ToString("F3")))','ToString("F3"),yaw))')
if tag.startswith("Hold"):
    r=r.replace('-17f,17f','-27f,27f').replace('.195f,.265f','.21f,.27f')
(T/'Output/Splice.cs.txt').write_text(base.replace('$VIEWS',head).replace('$CLEAN',cleanup).replace('$TEST',r).replace('$MODE',tag))

