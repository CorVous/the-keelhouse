"""Test both sides of a long distance transition, including previously unused angles."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'BreakPilot.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace('BreakPilot','BreakSpan').replace('foreach(int i in new[]{316,319})','for(int i=0;i<live.Count;i++)')
s=s.replace('  var box=q.r.localBounds;', '''  float radius=Vector3.Distance(q.c,q.r.bounds.center)+q.r.bounds.extents.magnitude;
  if(simple==fine||simple.subMeshCount!=1||fine.subMeshCount!=1||simple.GetIndexCount(0)*2>fine.GetIndexCount(0)||fine.GetIndexCount(0)<30000||driver.distant[i].sharedMaterial!=q.r.sharedMaterial)continue;
  var box=q.r.localBounds;''')
s=s.replace('j<6;j++)foreach(float distance in new[]{330f,460f,640f,900f}', 'j<10;j++)foreach(float distance in new[]{Mathf.Ceil(780+radius),Mathf.Ceil(876+radius)}')
s=s.replace('-1f,-3f,1f,-25f,-39f,-10f','-1f,-3f,1f,-25f,-39f,-10f,-14f,-5f,-31f,-56f').replace('14,-84,163,101,215,305','14,-84,163,101,215,305,48,261,339,135').replace('90f,80f,104f,78f,70f,96f','90f,80f,104f,78f,70f,96f,65f,75f,84f,64f')
s=s.replace('    Save(a,name+"a");Save(b,name+"b");','    if(Diff(a,b)>20||j==6){Save(a,name+"a");Save(b,name+"b");}')
(o/'BreakSpan.cs.txt').write_text(s,encoding='utf8')

