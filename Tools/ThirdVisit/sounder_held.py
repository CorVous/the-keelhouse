from sounder_prepare import t,o
p=o/'ShoalSavedMaskSounderNew.cs.txt'
raw=p.read_text()
assert 'var alt8=' not in raw, 'Run sounder_roofs.py first'
raw=raw.replace('Save(Snap(),"View"+idx8+"At"+dist8);','''Save(Snap(),"View"+idx8+"At"+dist8);
    if(idx8==354){
     var alt8=new Vector3(.85f,.38f,-.55f).normalized;
     host.transform.position=center8+alt8*dist8;
     host.transform.LookAt(center8);ready=false;set(host.transform.position,"East"+idx8);
     Save(Snap(),"East"+idx8+"At"+dist8);
    }''')
raw=raw.replace('if(aspect.GetMethod("ProtectShore",methods)==null)','if(aspect.GetMethod("IsStationPart",methods)==null)')
p.write_text(raw)
s=(o/'SounderOrder.cs.txt').read_text(encoding='utf8')
s=s.replace('SounderOrder','SounderHeld').replace('new[]{"Rain","Pier","ReverseCrest"}','new[]{"Backwash","Down","Orchard"}').replace('Clay"||r.sharedMaterial.renderQueue!=2000','Clay"||(r.sharedMaterial.renderQueue!=2010&&r.sharedMaterial.renderQueue!=2000)').replace('int offset8=((round8+j)%3-1)*10;', 'int offset8=((round8+j)%2)*10;').replace('j<3;j++','j<2;j++').replace('round8<9','round8<13')
s=s.replace(' foreach(string site8',' if(old8.Count==0)throw new Exception("No hull");\n System.IO.File.WriteAllText(outdir+"Hull.txt",old8.Count.ToString());\n foreach(string site8')
(o/'SounderHeld.cs.txt').write_text(s,encoding='utf8')
final=raw.replace('ShoalSavedMaskSounderNew','ShoalSavedMaskSounderFinal')
final=final.replace(' System.IO.File.WriteAllLines(outdir+"Eyes.tsv",paths);',''' if(aspect.GetNestedType("Changes",System.Reflection.BindingFlags.NonPublic).GetMethod("DrawHullLast",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!=null)throw new Exception("Old setup");
 foreach(string walk8 in new[]{"Saved","SavedReturn"}){
  var track8=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/Shoal"+walk8+"/Eyes.tsv");
  paths.AddRange(track8.Select(x=>(walk8=="Saved"?"W":"R")+x));
 }
 System.IO.File.WriteAllLines(outdir+"Eyes.tsv",paths);''')
(o/'ShoalSavedMaskSounderFinal.cs.txt').write_text(final,encoding='utf8')
