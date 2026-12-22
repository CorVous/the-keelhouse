"""Reuse the paired district test. Tune on the old bearings only, without opening the new ones."""
from pathlib import Path
import sys
from crossing_slots import crossings
t=Path(__file__).resolve().parent
o=t/'Output'
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=(t/'crossing_audit.py').read_text(encoding='utf-8-sig').split("ref=r'''")[1].split("'''")[0].replace('$FINAL','true')
stage='AbutPilot'
ref=ref.replace(' if(id==325&&!deck99&&!reserve99)continue;', ' if(id!=325)continue;')
ref=ref.replace('for(int step99=0;step99<(true?4:2);step99++){',r'''
  var filter100=mf99;
  var prior100=filter100.sharedMesh;
  var bounds100=distant[id].localBounds;
  var orig100=close99;
  var longer100=typeof(Nightjar.KeelArrival).Assembly.GetType("Nightjar.KeelDistant").GetMethod("LongMembers",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
  if(members[2898][0].renderers.Length!=9||members[2898][0].renderers[0].name!="Wash Needle cradles 1"||
    !members[1670][0].renderers[0].name.StartsWith("Wash Needle causeway rails ")||
    !members[1671][0].renderers[0].name.StartsWith("Wash Needle causeway rails "))throw new Exception("Cradle groups changed");
  foreach(int arm100 in new[]{-1,0,1,2,3}){
   var made100=new List<Mesh>();
   try{
    close99=orig100;
    if(arm100>=0){
     var parts100=new List<CombineInstance>();
     foreach(int gi100 in new[]{1670,1671,2898}){
      int level100=gi100==2898?(arm100==0?1:0):1;
      foreach(var rr100 in members[gi100][level100].renderers){
       var piece100=rr100.GetComponent<MeshFilter>().sharedMesh;
       if(gi100==2898&&arm100>1){
        var ix100=(int[])longer100.Invoke(null,new object[]{piece100,rr100.localToWorldMatrix,arm100==2?1.75f:3.5f});
        if(ix100.Length==0)continue;
        piece100=UnityEngine.Object.Instantiate(piece100);made100.Add(piece100);piece100.SetTriangles(ix100,0);
       }
       parts100.Add(new CombineInstance{mesh=piece100,transform=distant[id].worldToLocalMatrix*rr100.localToWorldMatrix});
      }
     }
     close99=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};made100.Add(close99);
     close99.CombineMeshes(parts100.ToArray(),true,true);
    }
    previewSky.skylineDetailed[slot99]=close99;
    filter100.sharedMesh=close99;distant[id].localBounds=close99.bounds;
    if(profile99=="Wide")System.IO.File.AppendAllText(outdir+"Mesh.tsv",arm100+"\t"+close99.GetIndexCount(0)/3+"\n");
    for(int step99=0;step99<2;step99++){
''')
ref=ref.replace(' int failures99=0;',r''' System.IO.File.WriteAllText(outdir+"Mesh.tsv","arm\ttriangles\n");
 int failures99=0;''')
ref=ref.replace('if(profile99=="Reserve"&&failures99!=0)break;', '').replace('string title=profile99+', 'string title="A"+arm100+profile99+')
ref=ref.replace('if(change>best||change>120)', 'if(change>best||change>120||reserve99&&edge97==0&&(j==1||j==2||j==6))')
ref=ref.replace('  System.IO.File.WriteAllLines(outdir+"Trials.tsv",trials97);',r'''
   }finally{
    previewSky.skylineDetailed[slot99]=orig100;filter100.sharedMesh=prior100;distant[id].localBounds=bounds100;
    foreach(var m100 in made100)UnityEngine.Object.DestroyImmediate(m100);
   }
   System.IO.File.WriteAllLines(outdir+"Trials.tsv",trials97);
  }''')
(o/(stage+'.cs.txt')).write_text(crossings(s[:a]+ref+s[b:]).replace('WalkProfiles',stage),encoding='utf8')
