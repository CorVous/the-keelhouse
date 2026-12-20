"""Inspect both crane districts and the final LOD under the real distance controller."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
import sys
case=sys.argv[1]
assert case in ('LatticeSight','LatticeHold','LatticeFinal','LatticeFinalHold')
s=(o/'LatticeD.cs.txt').read_text(encoding='utf-8-sig')
pre=s[:s.index('  results.Clear();')]
post=s[s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
b=(t/'Warp.cs.txt').read_text(encoding='utf-8-sig')
b=b[:b.index('  string test9=')]+'''
  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
  cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
  bool held9=false,pilot9=false;
'''+b[b.index('  var transitions9='):]
b=b.replace('Wash Batea ','Cantor Guard ').replace('rafts9.Length!=3','rafts9.Length!=2').replace('new[]{295,504}','new[]{450,451}')
b=b.replace('if(test9=="WarpSight"){','{').replace('else foreach(var g9 in rafts9)','foreach(var g9 in rafts9)')
b=b[:b.index('   foreach(var group9 in rafts9){', b.index('var locations9='))]+'''   locations9.RemoveAll(x=>x[0]!="2508"&&x[0]!="2509");
'''+b[b.index('   foreach(var record9 in locations9)'):]
b=b.replace('aim9.y=.35f','aim9.y=17f').replace('from_raft','from_crane').replace('trial9<2','trial9<6')
b=b.replace('Enumerable.Range(0,5)','Enumerable.Range(0,11)').replace('104f,80f,112f,90f,76f','104f,80f,112f,90f,76f,97f,102f,74f,85f,110f,89f').replace('view9==2?1:', '(view9==2||view9==6||view9==9)?1:').replace('3f,-5f,8f,-18f,-2f','3f,-5f,8f,-18f,-2f,6f,-4f,-12f,2f,9f,-1f').replace('42,-40,117,177,-132','42,-40,117,177,-132,10,69,97,151,209,269')
if case.endswith("Hold"):b=b.replace('held9=false','held9=true')
if case.startswith("LatticeFinal"):
 b=(t/'LatticeVerify.cs.txt').read_text(encoding='utf-8-sig')+'\n'+b
 b=b.replace('float nominal9=record9[0]', '''if(levels9.Last().screenRelativeTransitionHeight!=0)throw new Exception("Local cull still active "+record9[1]);
    float nominal9=record9[0]''').replace('g9.size*g9.transform.lossyScale.x/levels9.Last().screenRelativeTransitionHeight','470f')
(o/(case+'.cs.txt')).write_text((pre+b+post).replace('Tools/Visit/Output/bench/Output/LatticeD','Tools/ThirdVisit/Output/'+case),encoding='utf-8')

