"""Check both sides of each new fan transition at unexplored camera angles."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'FluteSaved.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace('FluteSaved','FluteReach')
s=s[:s.index('  var ids7=')]+'''  var ids7=new[]{2732,2733};
'''+s[s.index('  int Diff7('):]
s=s.replace('k<levels7.Length;k++)for(int d=0;d<6;d++','k<levels7.Length-1;k++)for(int d=0;d<12;d++')
s=s.replace('-124,35,78,163,208,289','-155,-125,-96,-61,-32,-4,26,51,87,115,138,175').replace('104,90,112,84,107,98','117,112,95,108,90,117,84,115,107,106,90,116')
s=s.replace('d==2||d==4?1f:2f','d%3==1?2f:1f').replace('old7[k]*QualitySettings','g7.size*g7.transform.lossyScale.x/levels7[k].screenRelativeTransitionHeight*QualitySettings')
s=s.replace('3,-5,4,-9,1,-1','2,-1,0,-4,1,-1,3,-4,-6,-9,2,0').replace('idx7==615','idx7==2732')
s=s.replace('Level7(k);var a7=Get7','Level7(-1);var auto7=Get7("");Level7(k);var a7=Get7')
s=s.replace('int a=0,b=0,delta=0,control=0;', 'int a=0,b=0,delta=0,control=0,toA=0,toB=0;').replace('if(Diff7(a7[j],none7[j])','if(Diff7(auto7[j],a7[j])>60)toA++;if(Diff7(auto7[j],b7[j])>60)toB++;if(Diff7(a7[j],none7[j])')
s=s.replace('a,b,delta,control));','a,b,delta,control,toA,toB));').replace('changed\\tcontrol"', 'changed\\tcontrol\\tauto_vs_near\\tauto_vs_far"')
(o/'FluteReach.cs.txt').write_text(s,encoding='utf-8')

# Repeat the worst direction with one group forced at a time.
s=(o/'FluteEdge.cs.txt').read_text(encoding='utf-8-sig')
b=s[s.index('  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}\n  cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;\n  bool held9='):s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows')]
b=b.replace('    var bearings9=', '''    if(owner9!=3&&owner9!=9&&code9!="Long_view_589")continue;
    var all9=groups7.Where(q=>q.GetLODs()[0].renderers.Any(zone9.p.Contains)).ToList();
    all9.AddRange(root.GetComponentsInChildren<LODGroup>(true).Where(q=>q.GetLODs()[0].renderers.Any(zone9.p.Contains)));
    all9.AddRange(shadowRoot.GetComponentsInChildren<LODGroup>(true).Where(q=>q.GetLODs()[0].renderers.Any(zone9.p.Contains)));
    all9=all9.Distinct().ToList();
    var bearings9=''').replace('int yaw9=bearings9[trial9];','int yaw9=bearings9[trial9];if(trial9!=(owner9==3?4:3))continue;')
b=b.replace('new[]{1,-1}','new[]{-1}').replace('new[]{-1f,1f}','new[]{1f}').replace('delta9<0&&trial9==0','delta9>0')
b=b.replace('        transitions9.Add(','''        Region9(false);
        int Count9(Color32[] a,Color32[] b){
          int n=0;for(int j=0;j<a.Length;j++)if(Diff9(a[j],b[j])>60)n++;return n;
        }
        try{
         foreach(var q in all9){
          var ll=q.GetLODs();
          q.ForceLOD(ll.Length-1);
          var one=Read9("");
          trace7.Add(string.Join("\\t",owner9,q.name,ll[0].renderers[0].name,ll.Length,Count9(local9,one),Count9(far9,one)));
          q.ForceLOD(-1);
         }
         foreach(var q in all9)q.ForceLOD(q.lodCount-1);
         var last=Read9("all");
         trace7.Add(string.Join("\\t",owner9,"all","all",all9.Count,Count9(local9,last),Count9(far9,last)));
        }finally{foreach(var q in all9)q.ForceLOD(-1);Region9(away9);}
        System.IO.File.WriteAllLines(outdir+"Trace.tsv",trace7);
        transitions9.Add(''')
h=(o/'FluteReach.cs.txt').read_text(encoding='utf-8-sig')
h=h[:h.rindex('}',0,h.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'))]+h[h.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
h=h.replace(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows', ' var trace7=new List<string>{"zone\\tname\\tfirst\\tcount\\tlocal_difference\\tfar_difference"};\n'+b+' }finally{scope?.Dispose();if(RenderSettings.sun.shadows')
(o/'FluteReach.cs.txt').write_text(h,encoding='utf-8')

