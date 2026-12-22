from pathlib import Path
t=Path("Tools/ThirdVisit")
o=t/"Output"
s=(o/"BedCheck.cs.txt").read_text(encoding="utf-8-sig")
src=Path("Assets/Editor/Nightjar/KeelDistant.cs").read_text(encoding="utf-8-sig")
part=src[src.index("        void FitTuningBeds("):src.index("        // Keep the source collider.")]
compact=src[src.index('        Mesh Compact('):src.rindex('    }')].replace("throw new InvalidDataException","throw new System.IO.InvalidDataException").replace("IndexFormat.","UnityEngine.Rendering.IndexFormat.").replace("MeshUpdateFlags.","UnityEngine.Rendering.MeshUpdateFlags.")
code=part.replace('static int[] TuningRings','int[] TuningRings')+compact
begin=s.index(' var bedNumbers=')
end=s.index(' }finally{scope?.Dispose();',begin)
for name in ('BedTrial','BedSaved'):
 sub=s[begin:end]
 if name=='BedSaved':
  sub=sub.replace('       bedNumbers.Add',"       using(var dump=new System.IO.BinaryWriter(System.IO.File.Create(outdir+\"Beds\"+token+\"L\"+i+\"M\"+Array.IndexOf(l.renderers,originalBed)+\".bin\"))){\n          if(!face.localToWorldMatrix.Equals(Matrix4x4.identity)||m.subMeshCount!=1)throw new Exception(\"Check bed space\");\n          var vv=m.vertices;var tt=m.triangles;\n          dump.Write(vv.Length);dump.Write(tt.Length);\n          foreach(var point in vv){dump.Write(point.x);dump.Write(point.y);dump.Write(point.z);}\n          foreach(var v in tt)dump.Write(v);\n       }\n"+'       bedNumbers.Add').replace('    var visible=',''+"    if(pose[0].StartsWith(\"Swap\")){\n       var at=host.transform.position;\n       for(int side=-1;side<=1;side+=2){\n         var original=host.transform.rotation;\n         host.transform.position=pivot+(at-pivot)*(1+side*.04f);\n         try{\n           ready=false;set(host.transform.position,nameNow);cam.Render();\n           var auto=ReadFoot(null);\n           int expected=int.Parse(pose[0].Substring(4,1))+(side+1)/2;\n           ChooseTree(bed,expected);\n           var chosen=ReadFoot(null);\n           logFeet.Add(string.Join(\"\\t\",nameNow,side,expected,CompareFoot(auto,chosen),Vector3.Distance(pivot,host.transform.position)));\n         }finally{ChooseTree(bed,-1);host.transform.position=at;host.transform.rotation=original;}\n       }\n       ready=false;set(at,nameNow);cam.Render();\n    }\n"+'    var visible=')+' System.IO.File.WriteAllLines(outdir+"Walk.tsv",logFeet);\n'
 if name=='BedTrial':
  sub='''var temporary=new List<Mesh>();
 var originals=new Dictionary<MeshFilter,Mesh>();
 '''+code+'''
 try{
 FitTuningBeds(bloomBeds.Where(g=>g.name=="Bloom Tuning beds 4"));
 '''+sub.replace('&&outdir.Contains("Study")','')+'''
 }finally{
  foreach(var kv in originals)kv.Key.sharedMesh=kv.Value;
  foreach(var m in temporary)UnityEngine.Object.DestroyImmediate(m);
 }
 '''
 (o/(name+".cs.txt")).write_text((s[:begin]+sub+s[end:]).replace("Output/BedCheck","Output/"+name),encoding="utf8")

freeze="""      var prev=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/BedCheck/BedStats.tsv").First(line=>line.StartsWith("Beds"+token+"Swap"+slot+"A0"+"\\t")).Split('\\t');
      float oldRad=float.Parse(prev.Last());
      for(int loc=0;loc<8;loc++){
        var dir=Quaternion.AngleAxis(loc*45+13,Vector3.up)*Vector3.forward;
        var target=pivot;target.y=1.6f;
        var away=target+dir*oldRad;away.y=loc%2==0?1.6f:18;
        away=pivot+(away-pivot).normalized*oldRad;
        viewpoints.Add(new[]{"Old"+slot+"A"+loc,away.x.ToString(),away.y.ToString(),away.z.ToString(),target.x.ToString(),target.y.ToString(),target.z.ToString(),"90"});
      }
"""
src=(o/"BedSaved.cs.txt").read_text()
src=src.replace('      for(int h=0;h<8;h++){',freeze+'      for(int h=0;h<8;h++){')
(o/"BedFinal.cs.txt").write_text(src.replace("Output/BedSaved","Output/BedFinal"),encoding="utf8")
