"""Check production distances without ever applying the temporary candidate."""
from pathlib import Path
from span_reach import prepare
T=Path(__file__).resolve().parent
O=T/'Output'
def generate():
    prepare('SoundingsExtra')
    s=(O/'SoundingsExtra.cs.txt').read_text(encoding='utf-8-sig')
    s=s.replace('Tools/ThirdVisit/Output/SoundingsExtra','Tools/ThirdVisit/Output/SpanInstalled')
    s=s[:s.index('        // A crossing can be split')]+s[s.index('  var allGroupsR='):]
    s=s.replace('var targetR=SpanRanges(rosterR,driver,distant,allGroupsR,pairs,mirrors);','var targetR=(Dictionary<LODGroup,float>)aspect.GetMethod("SpanRanges",methods).Invoke(null,new object[]{rosterR,driver,distant,allGroupsR,pairs,mirrors});')
    a=s.index('  void changeModeR(bool')
    b=s.index('  var footRows=',a)
    s=s[:a]+'''  if(aspect.GetMethod("SpanRanges",methods)==null)throw new Exception("Stale build pipeline");
  var errorsR=savedR.Where(e=>e.old.Last().screenRelativeTransitionHeight>e.trial.Last().screenRelativeTransitionHeight*1.00002f).ToList();
  System.IO.File.WriteAllLines(outdir+"Shortfalls.tsv",errorsR.Select(e=>e.g.name+"\\t"+e.old.Last().screenRelativeTransitionHeight+"\\t"+e.trial.Last().screenRelativeTransitionHeight));
  void changeModeR(bool modeR){}
'''+s[b:]
    assert 'editR.g.SetLODs' not in s
    s=s.replace('aimAt=lookFloor+Vector3.up*.08f;','aimAt=index==0||index==13||index==50?p.point+Vector3.up*.1f+Vector3.ProjectOnPlane(other.point-p.point,Vector3.up).normalized*.8f:lookFloor+Vector3.up*.08f;')
    # The minimum span applies to separation of the two sampled ends, not to the gaze vector.
    s=s.replace('float span=(aimAt-eye).magnitude;', 'float span=(other.point-p.point).magnitude;')
    (O/'SpanInstalled.cs.txt').write_text(s,encoding='utf8')
if __name__=='__main__':generate()
