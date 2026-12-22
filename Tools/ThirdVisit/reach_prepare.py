from pathlib import Path
import sys
t=Path(__file__).resolve().parent
src=(t/'Moor.cs.txt').read_text(encoding='utf-8-sig')
tag=sys.argv[1]
assert tag in ('ReachPort','ReachBanks','ReachAfter','ReachTrial','ReachSave')
header=src[:src.index('bool pilot=')].replace('MoorTrial',tag)
ctl=src[src.index(' var ctl=foot.AddComponent<CharacterController>'):src.index('foreach(string line in new[]{"Gale"')].split('walk.Add(string.Join("\\t",key,offset,order,n,lost,still,drift,step,metres,dy));')[0]
assert ctl.count('if(drift>.66f)break;')==2
ctl=ctl.rstrip()+'''\n   walk.Add(string.Join("\\t",key,offset,order,n,lost,still,drift,step,metres,dy,foot.transform.position.ToString("F4")));
  }
 }
'''
tail="""
}finally{
 cam.targetTexture=null;RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);
 UnityEngine.Object.DestroyImmediate(img);UnityEngine.Object.DestroyImmediate(holder);UnityEngine.Object.DestroyImmediate(foot);
}
System.IO.File.WriteAllLines(outdir+"Views.tsv",rows);
System.IO.File.WriteAllLines(outdir+"Floor.tsv",report);
System.IO.File.WriteAllLines(outdir+"Walk.tsv",walk);
System.IO.File.WriteAllLines(outdir+"Snags.tsv",drifts);
System.IO.File.WriteAllLines(outdir+"Joints.tsv",jumps);
return new{sc.isDirty,lines=report.Count,trips=walk.Count,drifts=drifts.Count,changes=jumps.Count,images=rows.Count};
"""
body=(t/'Reach.cs.txt').read_text()
wake=(t/'Wake.cs.txt').read_text()
night=wake[wake.index('var nightRoots='):wake.index('foreach(var job in visits)Shot("Dark"')]+'''
Reach("NightTurn",P(222,74.49f,-2531),P(210,78,-2531));
Reach("NightGate",P(891,74.9f,-2531),P(880,78,-2531));
Reach("NightBridge",P(822,575,-2519.4f),P(822,575,-2526));
Reach("NightLift",P(310,575,-2526),P(298,576,-2526));
Reach("NightBase",P(298,74.49f,-2519.4f),P(298,74.49f,-2531));
Reach("NightSpur",P(835,74.9f,-2531),P(819,74.9f,-2531));
''' + wake[wake.index('\n }\n}finally{',wake.index('Shot("NightMouth"')):wake.index('if(tag=="WakeSave")')]
body=body.replace('// NIGHT HERE',night)
(t/'Output'/(tag+'.cs.txt')).write_text(header+"""
var foot=EditorUtility.CreateGameObjectWithHideFlags("Reef return",HideFlags.HideAndDontSave);
try{
"""+ctl+body+tail,encoding="utf8")

