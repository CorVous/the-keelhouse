"""Evaluate all car, station landing, chart, Return and brake group transitions."""
from pathlib import Path
import sys, subprocess
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
assert tag in ('YardStock','YardSaved','YardWalk')
base='MirrorWalk' if tag=='YardStock' else 'YardBase'
subprocess.run([sys.executable,'-B',str(t/'mirror_prepare.py'),base],check=True)
s=(o/(base+'.cs.txt')).read_text(encoding='utf-8-sig').replace('Output/'+base,'Output/'+tag)
if tag!='YardWalk':
 s=s[:s.index('    var test9=')]+'''
    var test9=new[]{233,250,2703,3101,2652};
    var all9=Enumerable.Range(0,members.Length).Where(i=>{
      var n=members[i][0].renderers.First().name;
      return (n.StartsWith("Cabin ")&&n.Length==8)||
       (n.EndsWith(" landing")&&(n.StartsWith("Sound ")||n.StartsWith("Salt ")||n.StartsWith("Gale ")))||
       n.EndsWith(" chart")||(i>=3101&&i<=3109)||i==2652;
    }).ToArray();
    var sample9=new List<string>{"id\\tname\\tfaces\\tv0\\tv1\\tsame\\tmaterial\\tsecond\\t0.25\\t0.5\\t0.8\\t1.2\\t2.0"};
    var kind9=aspect.Assembly.GetType("Nightjar.KeelDistant");
    var keep9=kind9.GetMethod("LongMembers",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
    foreach(int idx9 in all9){
     var origin9=centersLocal[idx9];var lev9=members[idx9];
     if(test9.Contains(idx9))foreach(var r9 in lev9[0].renderers){
       var layer9=lev9[1].renderers;
       var j9=Array.IndexOf(lev9[0].renderers,r9);
       var m9=r9.GetComponent<MeshFilter>().sharedMesh;
       var item9=layer9[Math.Min(j9,layer9.Length-1)];
       var counts9=new[]{.25f,.5f,.8f,1.2f,2f}.Select(v=>((int[])keep9.Invoke(null,new object[]{m9,r9.localToWorldMatrix,v})).Length/3);
       sample9.Add(string.Join("\\t",idx9,r9.name,m9.GetIndexCount(0)/3,m9.vertexCount,item9.GetComponent<MeshFilter>().sharedMesh.vertexCount,r9.localToWorldMatrix==item9.localToWorldMatrix,r9.sharedMaterial.name,item9.sharedMaterial.name,string.Join("\\t",counts9)));
     }
     System.IO.File.WriteAllLines(outdir+"Selection.tsv",sample9);
''' +s[s.index('     for(int k=0;k<lev9.Length;k++)foreach(var r in lev9[k].renderers)'):]
 s=s.replace('dir9<((idx9==2508||idx9==2509)?11:5)','dir9<6')
 s=s.replace('if((dir9==0||dir9==2||dir9==6||dir9==10)&&k<lev9.Length-1)','if(test9.Contains(idx9)&&(dir9==0||dir9==2)&&k<lev9.Length-1)')
 s=s.replace('42,-40,117,177,-132,10','26,-53,129,169,-109,4').replace('3f,-5f,8f,-18f,-2f,6f','2f,-8f,4f,-14f,-3f,9f')
 s=s[:s.index(' foreach(string walk8')]+s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
if tag=='YardWalk':
 s=s.replace('if(new[]{"RShore22","RCloth9"','if(new[]{"RUpper4","RRoad66","WRoad24","WQuay17","RQuay31","RShore22","RCloth9"')
(o/(tag+'.cs.txt')).write_text(s,encoding='utf-8')

