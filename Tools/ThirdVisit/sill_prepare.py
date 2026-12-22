"""All 92 station, Return, chart and brake profiles. Independent upper views."""
from pathlib import Path
import sys,subprocess
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
assert tag in ('SillOld','SillNew','SillWalk')
base='YardWalk' if tag=='SillWalk' else 'YardSaved'
subprocess.run([sys.executable,'-B',str(t/'yard_prepare.py'),base],check=True)
s=(o/(base+'.cs.txt')).read_text(encoding='utf-8-sig').replace('Output/'+base,'Output/'+tag)
if base=='YardSaved':
 s=s.replace('233,250,2703,3101,2652','233,234,250,2703,3101,2652')
 s=s.replace('n.EndsWith(" landing")','(n.EndsWith(" landing")||n.EndsWith(" canopy"))').replace('||i==2652;', '||n.StartsWith("Tally - tide brake ");')
 s=s.replace('var sample9=new', 'if(all9.Length!=92)throw new Exception("Profile count "+all9.Length);var scenes21=new List<string>();var sample9=new')
 s=s.replace('dir9<6','dir9<10').replace('9f,-4f,-12f,2f,9f,-1f','9f,-29f,-43f,-16f,-32f,-1f').replace('4,69,97,151,209,269','4,68,106,197,247,269')
 s=s.replace('if(test9.Contains(idx9)&&(dir9==0||dir9==2)&&k<lev9.Length-1)', '''if(dir9==0||dir9==2||dir9==7||dir9==9){
       cam.RemoveCommandBuffer(UnityEngine.Rendering.CameraEvent.AfterEverything,cb7);
       cam.cullingMask=oldMask;cam.clearFlags=oldClear;cam.backgroundColor=oldBG;cam.allowHDR=hdr7;
       var label21="G"+idx9+"L"+k+"D"+dir9;
       try {
        ready=false;set(host.transform.position,label21);
        int active21=lev9[k].renderers.Select(Shown).Count(r=>r.enabled&&!r.forceRenderingOff);
        OverrideLevel(idx9,k);var near21=Snap();ResetLevels();
        OverrideLevel(idx9,k+1==lev9.Length?-1:k+1);var far21=Snap();ResetLevels();
        var score21=Diff(near21,far21);
        scenes21.Add(string.Join("\\t",idx9,k,dir9,active21,score21,distance9));
        if((test9.Contains(idx9)&&(dir9==0||dir9==7))||idx9==2653||score21>350){
          Save(near21,label21+"a");Save(far21,label21+"b");
        }
       }finally{
        ResetLevels();
        cam.cullingMask=0;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.allowHDR=false;
        cam.AddCommandBuffer(UnityEngine.Rendering.CameraEvent.AfterEverything,cb7);
       }
      }
      if(test9.Contains(idx9)&&dir9==0&&k<lev9.Length-1)''')
 s=s.replace('System.IO.File.WriteAllLines(outdir+"Mask.tsv",vals9);','System.IO.File.WriteAllLines(outdir+"Mask.tsv",vals9);System.IO.File.WriteAllLines(outdir+"Visible.tsv",scenes21);')
else:
 s=s.replace('if(new[]{"RUpper4","RRoad66"', 'if(new[]{"WQuay56","RShore82","WRoad58","RCloth31","WRoad1","RRoad37","RUpper5","RQuay50","RUpper4","RRoad66"')
(o/(tag+'.cs.txt')).write_text(s,encoding='utf-8')

