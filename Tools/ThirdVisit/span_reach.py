from pathlib import Path
import sys
T=Path(__file__).resolve().parent
O=T/'Output'
def read(s):return (T/(s+'.cs.txt')).read_text(encoding='utf-8-sig')
def prepare(tag):
 s=read('Output/SextantWalkD')
 a=s.index(' {\n  results.Clear();')
 b=s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"')
 lead=read('CapeTrial').split('  float presetR=')[0]
 lead=lead[:lead.index('  var rosterR=')]+'''  var rosterR=renderers;
  var targetR=SpanRanges(rosterR,driver,distant,allGroupsR,pairs,mirrors);
  foreach(var unitR in allGroupsR){
   var oldR=unitR.GetLODs();
   if(oldR.Length==0||!targetR.TryGetValue(unitR,out float reachR))continue;
   var membersR=oldR.SelectMany(x=>x.renderers).Where(x=>x).ToList();
   var cR=unitR.transform.TransformPoint(unitR.localReferencePoint);
   var scaleR=unitR.size*Span17(unitR);
'''+lead[lead.index('   var trialR='):]
 rule=read('SoundingsRule').replace('KeelDistance controller','Nightjar.KeelDistance controller')
 if tag=='SoundingsSpanCost':
  timer=s[s.index('  int N=repeatTurns?75:39;',a):s.index('  System.IO.File.WriteAllLines(outdir+(repeatTurns?',a)]
  body=lead+"""
  var costNames=new[]{"Pier","Right","West","Bank","Arc","Orchard","Rain","Sound","ReverseHomes","Harp","Thread","ReverseNursery","Water_Backwash","Water_Low"};
  results.Clear();
  try{
   int siteNumber=0;
   foreach(var site in costNames){
    var v=views.Single(x=>x[0]==site);
    aim(v,shot);ready=false;set(host.transform.position,site);
    var baseRotation=host.transform.rotation;
    for(int roundIndex=0;roundIndex<8;roundIndex++){
     bool reverse=roundIndex%2==1;
     bool proposed=((siteNumber+roundIndex/2+roundIndex%2)%2)==1;
     changeModeR(proposed);
     var key=site+"|"+roundIndex+"|"+(proposed?"trial":"base");
     var heading=baseRotation;host.transform.rotation=heading;
     for(int warm=0;warm<8;warm++)cam.Render();
     sync();
  """+timer+"""
    }
    siteNumber++;
   }
  }finally{changeModeR(false);}
  System.IO.File.WriteAllLines(outdir+"Paired.tsv",results);
 """
 elif tag=='SoundingsWatch':
  body=lead+'  float presetR='+read('CapeTrial').split('  float presetR=')[1].replace('targetR[deckR]','targetR[allGroupsR.Single(x=>x.GetLODs().Any(l=>l.renderers.Contains(deckR)))]')
 elif tag=='SoundingsWalkD':
  body=lead+'  try{changeModeR(true);\n'+s[a:b]+'  }finally{changeModeR(false);}'
 else:
  main=read('CapeFamilySample')
  main=main[:main.index('    bool pairedR=')]+'''    bool pairedR=bracketR!=null;
    float rangeR=1080f*deckR.bounds.extents.magnitude/32f;
'''+main[main.index('    var centreR='):]
  main=main.replace('targetR.ContainsKey(distant[idR])','groupMapR.TryGetValue(distant[idR],out var gdR)&&targetR.ContainsKey(gdR)').replace('targetR.ContainsKey(distant[subR])','groupMapR.TryGetValue(distant[subR],out var gfR)&&targetR.ContainsKey(gfR)')
  main=main.replace('  var collectedR=',read('SoundingsTrace')+'\n  var collectedR=')
  if tag=='SoundingsPilot':
   main=main.replace('    string mateR=', '''    if(!new[]{"North return deck","Immersed tube and dry ramps","Sunken steps deck","Breaker lip spoke deck","The archive lip spoke deck","Cape Winch deck","Weather The recording room deck","Pools spiral deck"}.Contains(nameR))continue;
    string mateR=''').replace('if(indexR%5==0||indexR==deckListR.Length-1)','if(true)')
  main=main.replace('modeR<5','modeR<9').replace('     string tagR=', '''     if(modeR>=5){
      biasR=modeR<7?1:2;fieldR=modeR<7?112:89;
      yawR=(251.7f+141.2f*indexR+(modeR<7?0:103))%360f;
      pitchR=-(6+indexR%5*3f);
      gateR=Mathf.Max(540f,rangeR*2f)*biasR/(2*Mathf.Tan(fieldR*Mathf.Deg2Rad*.5f));
      distR=gateR+(modeR%2==1?-3f:3f);
     }
     string tagR=''')
  main=main.replace('if(missingR>60||deltaR>60||modeR==4&&signalDeckR>120)','if(missingR>0||deltaR>100||modeR==4&&signalDeckR>120)')
  main=main.replace('  var deckListR=',read('SoundingsEye')+"""
  var earlierR=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Cape/CapeFamilySampleResults.tsv").Skip(1).Select(v=>v.Split('\\t')).ToArray();
  var deckListR=""")
  main=main.replace('modeR<9','modeR<11').replace('     string tagR=',"""     if(modeR<5)distR=float.Parse(earlierR[indexR*5+modeR][4],System.Globalization.CultureInfo.InvariantCulture);
     string tagR=""").replace('     QualitySettings.lodBias=biasR;',"""     var aimPointR=centreR;
     if(modeR>=9){
      biasR=modeR==9?2:1;
      fieldR=modeR==9?75:107;
      if(!fromDeck(deckR,indexR,modeR,out eyeR,out aimPointR))continue;
      var deltaEyeR=aimPointR-eyeR;
      distR=deltaEyeR.magnitude;
      yawR=Mathf.Atan2(deltaEyeR.x,deltaEyeR.z)*Mathf.Rad2Deg;
      pitchR=Mathf.Asin(deltaEyeR.normalized.y)*Mathf.Rad2Deg;
     }
     QualitySettings.lodBias=biasR;""").replace('host.transform.LookAt(centreR);','host.transform.LookAt(aimPointR);').replace('if(missingR>0||deltaR>100','if(modeR>=9||missingR>0||deltaR>100').replace('     System.IO.File.WriteAllLines(outdir+"RosterView.tsv"','     System.IO.File.WriteAllLines(outdir+"Feet.tsv",footRows);\n     System.IO.File.WriteAllLines(outdir+"RosterView.tsv"')
  if tag=='SoundingsExtra':
   main=main.replace('var surface=item.GetComponent<Collider>();',"""var surface=item.GetComponent<Collider>();
   if(!surface&&item.name.StartsWith("Weather ",StringComparison.Ordinal)){
    string groundName=item.name.Substring(8,item.name.Length-13)+" ground";
    var grounds=scene.GetRootGameObjects().SelectMany(y=>y.GetComponentsInChildren<MeshCollider>(true)).Where(c=>c.enabled&&c.gameObject.activeInHierarchy&&c.sharedMesh&&(c.name.EndsWith(groundName,StringComparison.Ordinal)||c.sharedMesh.name.EndsWith(groundName,StringComparison.Ordinal))).ToArray();
    if(grounds.Length==1)surface=grounds[0];
   }""").replace('    string mateR=',"""    if(!new[]{0,10,13,50,52,90,91,92}.Contains(indexR))continue;
    string mateR=""").replace('if(indexR%5==0||indexR==deckListR.Length-1)','if(true)').replace('int modeR=0','int modeR=9')
   main=main.replace('aimAt=other.point+Vector3.up*.36f;',"""var lookFloor=Vector3.Lerp(p.point,other.point,Mathf.Min(.72f,5f/Vector3.Distance(p.point,other.point)));
    aimAt=lookFloor+Vector3.up*.08f;""").replace('case_omit','').replace('float span=(other.point-p.point).magnitude;', 'float span=(aimAt-eye).magnitude;')
   main=main.replace('modeR<11','modeR<19').replace('     if(modeR>=9){','     if(modeR>=11){\n      if(indexR!=50&&indexR!=52)continue;\n      biasR=modeR%2==1?2:1;\n      fieldR=modeR%2==1?68:103;\n      yawR=12f+45f*(modeR-11);\n      pitchR=modeR%2==1?-4:9;\n      aimPointR=bracketR.bounds.center;\n      distR=bracketR.bounds.extents.magnitude*1.42f;\n      eyeR=aimPointR+distR*(Quaternion.Euler(pitchR,yawR,0)*Vector3.forward);\n     }else if(modeR>=9){')
  body=lead+main
  if tag=='SoundingsExtra':body+='\n  {float presetR='+read('CapeTrial').split('  float presetR=')[1].replace('targetR[deckR]','targetR[groupMapR[deckR]]')+'\n  }'
 out=s[:a]+rule+'\n'+body+'\n'+s[b:]
 if tag=='SoundingsWalkD':out=out.replace('SextantWalkD',tag)
 else:out=out.replace('Tools/Visit/Output/bench/Output/SextantWalkD','Tools/ThirdVisit/Output/'+tag)
 assert 'SextantWalkD' not in out and out.count('undoShore?.Invoke()')==1
 (O/(tag+'.cs.txt')).write_text(out,encoding='utf8')
if __name__=='__main__':prepare(sys.argv[1])
