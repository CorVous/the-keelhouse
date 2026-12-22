"""Test a replacement using existing export parts without writing source assets."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'SamphireQuarter.cs.txt').read_text(encoding='utf-8-sig')
head=s[:s.index('  foreach(var p116 in new[]')]
body=s[s.index('  foreach(var p116 in new[]'):s.index('  Bias112(1);',s.index('  foreach(var p116 in new[]'))]
tail=s[s.index('   System.IO.File.WriteAllLines(outdir+"Angles.tsv",scores112);',s.index('  foreach(var p116 in new[]')):]
mix=r'''
  var parts117=new List<string>{"part\tmesh\tmaterial\tbatch\tfaces\tproviders"};
  foreach(var part in parts116.Concat(new[]{proxy116})){
    var m=part.GetComponent<MeshFilter>().sharedMesh;
    parts117.Add(string.Join("\t",part.name,m.name,part.sharedMaterial.name,part.isPartOfStaticBatch,m.GetIndexCount(0)/3,string.Join(",",pool.Where(g=>g.GetLODs().Any(l=>l.renderers.Contains(part))).Select(g=>g.name))));
  }
  System.IO.File.WriteAllLines(outdir+"Parts.tsv",parts117);
  var family117=family112.Where(i=>members[i][0].renderers.Any(r=>parts116.Contains(Shown(r)))).ToArray();
  var others117=parts116.Where(r=>!family117.Any(i=>members[i].Any(l=>l.renderers.Any(rr=>Shown(rr)==r)))).ToArray();
  var sky117=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Nightjar.KeelDistant")).Single(x=>x!=null);
  var joins117=new List<string>{"mode\tfaces\tvertices\tparts"};
  foreach(string mode117 in new[]{"Middle","Deck","Long","Full"}){
    var scope117=(IDisposable)Activator.CreateInstance(sky117,true);
    try{
      var pieces117=family117.SelectMany(i=>members[i][mode117=="Middle"||mode117=="Deck"&&i!=2966?1:0].renderers).Concat(others117).ToArray();
      if(pieces117.Any(r=>r.isPartOfStaticBatch||r.sharedMaterial!=proxy116.sharedMaterial))throw new Exception("Check parts");
      var join117=sky117.GetMethod("JoinWash",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
      join117.Invoke(scope117,new object[]{proxy116,pieces117,mode117,false,mode117=="Long"?1.6f:0f,null});
      var current117=proxy116.GetComponent<MeshFilter>().sharedMesh;
      joins117.Add(string.Join("\t",mode117,current117.GetIndexCount(0)/3,current117.vertexCount,pieces117.Length));
      System.IO.File.WriteAllLines(outdir+"Joins.tsv",joins117);
'''
finish=r'''
    }finally{scope117.Dispose();}
  }
'''
s=(head+mix+body.replace('string name="Gate"','string name=mode117+"Gate"')+finish+tail).replace('SamphireQuarter','SamphireMerge')
(o/'SamphireMerge.cs.txt').write_text(s,encoding='utf8')
