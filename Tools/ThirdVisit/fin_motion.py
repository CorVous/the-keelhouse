"""Create a Unity assay from the current Tarn desktop harness. Do not run during a build."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
name=sys.argv[1]
assert name in ['FinPacked','FinRestored','FinSavedRun','FinTrialRun','FinPilot','FinHold','FinWhole']
raw=(o/'TarnD.cs.txt').read_text(encoding='utf-8-sig')
head=raw[:raw.index(' views=views.Concat(')].replace("Tools/Visit/Output/bench/Output/TarnD/","Tools/ThirdVisit/Output/"+name+"/")
tail=raw[raw.index(' }finally{scope?.Dispose();'):].replace("Tools/Visit/Output/bench/Output/TarnD.txt","Tools/ThirdVisit/Output/"+name+".txt")
src=(t/'FinOuter.cs.txt').read_text(encoding='utf-8-sig')
body=src[:src.index(' Color32[] Obtain()')]+src[src.index(' foreach(var info'):src.index('      var eye=core')]
body+=(t/'FinMotion.cs.txt').read_text(encoding='utf-8-sig').replace('STAGE',name)
if name in ['FinPacked','FinRestored']:
    addon=(t/'GalleryOuter.cs.txt').read_text(encoding='utf-8-sig')
    addon=addon[addon.index(' var m=f.sharedMesh;'):addon.index(' if(m.name=="Gallery DRAFT 1"')].replace('coll[m].Count()','0').replace('dir+m.name','outdir+key').replace('m.name,f.name','key,f.name').replace('log.Add','eyeLog.Add')
    body=body[:body.index('    for(int angle=')].replace('if(!candidates.Contains(key))continue;','')+'    var f=subject.GetComponent<MeshFilter>();\n'+addon+' }\n System.IO.File.WriteAllLines(outdir+"Roster.tsv",eyeLog);\n'
else:body=body.replace('GalleryOuter/Planes.tsv','FinPacked/Planes.tsv').replace('if(!candidates.Contains(key))continue;','')
if name=='FinSavedRun':
    body=body.replace('FinPacked/Planes.tsv','FinRestored/Planes.tsv').replace('int limit=wanted||ids.Count>0?6:1;', 'int limit=wanted||key=="Long view 881"||key=="Long view 905"?6:1;')
if name in ['FinTrialRun','FinSavedRun']:
    if name=='FinSavedRun':
        body=body.replace('var seq=Enumerable.Range(0,tri.Length/3);','''var seq=Enumerable.Range(0,tri.Length/3);
      var sourceMesh=UnityEngine.Object.Instantiate(old);
      using(var reader=new System.IO.BinaryReader(System.IO.File.OpenRead("Tools/ThirdVisit/Output/FinPacked/"+key+".bin"))){
        int[] src=new int[reader.BaseStream.Length/48];
        for(int t=0;t<src.Length;t++){src[t]=reader.ReadInt32();reader.BaseStream.Position+=44;}
        sourceMesh.SetIndices(src,MeshTopology.Triangles,0,false);
      }''').replace('filt.sharedMesh=old;','filt.sharedMesh=old;UnityEngine.Object.DestroyImmediate(sourceMesh);')
    else:body=body.replace('var seq=Enumerable.Range(0,tri.Length/3);','''var sourceMesh=old;
      var tableLine=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/FinPacked/Faces.txt").Select(p=>p.Split('\\t')).Single(p=>p[0]==key);
      var drops=tableLine[2].Split(',').Where(token=>token.Length>0).Select(int.Parse).ToHashSet();
      using(var sha=System.Security.Cryptography.SHA256.Create()){
       var hashFn=AppDomain.CurrentDomain.GetAssemblies().Select(g=>g.GetType("Nightjar.KeelDistant")).Single(a=>a!=null).GetMethods(methods).Single(m=>m.Name=="GeometryHash"&&m.GetParameters().Length==3);
       if((string)hashFn.Invoke(null,new object[]{tri.Select(i=>pts[i]).ToArray(),tri,sha})!=tableLine[1])throw new Exception("Bad hash "+key);
      }
      var seq=Enumerable.Range(0,tri.Length/3).Where(i=>!drops.Contains(i));old=WithIndices(seq);''').replace('filt.sharedMesh=old;','filt.sharedMesh=sourceMesh;UnityEngine.Object.DestroyImmediate(old);')
    body=body.replace('var orig=capture(old,off);','var baseline=capture(sourceMesh,off);var orig=capture(old,off);').replace('int shown=0','int colorShifts=0,coverage=0,loss=0,newPix=0;int shown=0')
    body=body.replace('if(diff(hidden,i)>24)shown++;','''if(diff(hidden,i)>24)shown++;
            if(diff(baseline,i)>24)colorShifts++;
            int prev=Math.Abs(baseline[i]-hidden[i])+Math.Abs(baseline[i+1]-hidden[i+1])+Math.Abs(baseline[i+2]-hidden[i+2]);
            if(prev>24)coverage++;
            if(prev>24&&diff(hidden,i)<2)loss++;
            if(prev<2&&diff(hidden,i)>24)newPix++;''').replace('minor,ids.Count','minor,ids.Count,coverage,colorShifts,loss,newPix').replace('file.Write(rep);','file.Write(rep);file.Write(baseline);')
(o/(name+'.cs.txt')).write_text(head+body+'\n'+tail,encoding='utf8')

