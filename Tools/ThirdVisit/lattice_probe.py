"""Measure visibility with and without the last district-level screen cutoff."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'LatticeFinalHold.cs.txt').read_text(encoding='utf-8-sig')
i=s.index('   var locations9=')
j=s.index('   foreach(var g9 in rafts9)',i)
s=s[:i]+'''  }
   var probes9=new List<string>{"code\\tgroup\\trange\\tactual\\tazimuth\\ttravel\\toffset\\told\\tforced\\thidden\\trestored"};
'''+s[j:]
s=s.replace('var zone9=live[owner9];','''var zone9=live[owner9];
      var screen9=root.GetComponentsInChildren<LODGroup>(true).Single(g=>g.GetLODs().Any(l=>l.renderers.Contains(zone9.r)));
      float cutoff9=screen9.size*screen9.transform.lossyScale.x/screen9.GetLODs().Last().screenRelativeTransitionHeight;
      ''')
s=s.replace('var bearings9=held9?', 'var bearings9=held9?').replace('161,206,298,46,117,235','161,182,166,212,117,309').replace('110,92,100,78,117,86','110,116,92,104,117,85').replace('QualitySettings.lodBias=trial9==2&&!held9||trial9==3&&held9||trial9==5?2f:1f;', 'QualitySettings.lodBias=1f;')
i=s.index('        var actual9=Read9(')
j=s.index('       }finally{g9.ForceLOD',i)
s=s[:i]+r'''        Region9(false);var local9=Read9("local");
        foreach(var r in zone9.p)r.forceRenderingOff=true;
        var blank9=Read9("");
        Region9(true);var far9=Read9("far");
        screen9.ForceLOD(0);
        var forced9=Read9("forced");
        screen9.ForceLOD(-1);
        var again9=Read9("");
        int score9=0,correct9=0,hidden9=0,residual9=0;
        for(int k=0;k<local9.Length;k++){
         if(Diff9(local9[k],far9[k])>60)score9++;
         if(Diff9(local9[k],forced9[k])>60)correct9++;
         if(Diff9(blank9[k],far9[k])>60)hidden9++;
         if(Diff9(again9[k],far9[k])>60)residual9++;
        }
        float cutoffWorld9=cutoff9/(2f*Mathf.Tan(fov9*.5f*Mathf.Deg2Rad));
        probes9.Add(string.Join("\t",code9,screen9.name,cutoffWorld9,Vector3.Distance(eyePos9,screen9.transform.TransformPoint(screen9.localReferencePoint)),yaw9,travel9,delta9,score9,correct9,hidden9,residual9));
        System.IO.File.WriteAllLines(outdir+"Probe.tsv",probes9);
'''+s[j:]
(o/'LatticeProbe.cs.txt').write_text(s.replace('LatticeFinalHold','LatticeProbe'),encoding='utf-8')

