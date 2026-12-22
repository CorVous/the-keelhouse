from sounder_prepare import o,build,t
import sys
def cross(order):
 raw=(o/'RailAngle.cs.txt').read_text(encoding='utf-8-sig')
 loop=raw[raw.index('  var heading=host.transform.rotation;',raw.index('int kind7=')):raw.index(' }\n }\n System.IO.File.WriteAllLines(outdir+"Angles.tsv"')]
 loop=loop.replace('int N=repeatTurns?75:39;', 'int N=39;').replace('for(int i=0;i<4;i++)cam.Render();','for(int i=0;i<10;i++)cam.Render();')
 loop=loop.replace('   host.transform.rotation=Quaternion.AngleAxis(repeatTurns?(reverse?37f-i:i-37f)*.30f:(kind7==4?13f:kind7==5?0f:reverse?19f-i:i-19f+shift7)*.58f,Vector3.up)*heading;', '''   if(i==19 && which>=0)foreach(var r in lists[which])r.forceRenderingOff=false;
   host.transform.rotation=Quaternion.AngleAxis((which<0?i-19f:15f)*.58f,Vector3.up)*heading;''')
 assert 'kind7' not in loop and 'int N=39' in loop
 section=(t/'Sounder.cs.txt').read_text(encoding='utf-8-sig').split(' var level8')[0]
 section+=''' var v=views.Single(x=>x[0]=="Rail2_5");aim(v,shot);ready=false;set(host.transform.position,v[0]);
 var lists=new[]{
 all8.Where(r=>r.name=="Distant profile"&&Vector3.Distance(r.bounds.center,new Vector3(834.38f,159.45f,2463.36f))<2f).ToArray(),
 all8.Where(r=>r.name=="Seven ribs").ToArray(),
 all8.Where(r=>r.name=="Salt cushions").ToArray(),
 all8.Where(r=>r.name.StartsWith("Carried On duty 4")||r.name.StartsWith("EndsLife Moon dial")).ToArray()
 };
 var log8=new List<string>();
 for(int i=0;i<lists.Length;i++){
  lists[i]=lists[i].Where(r=>r.enabled&&!r.forceRenderingOff).ToArray();
  foreach(var r in lists[i])log8.Add(string.Join("\\t",i,r.name,r.GetComponent<MeshFilter>().sharedMesh.name,r.bounds));
 }
 System.IO.File.WriteAllLines(outdir+"Labels.tsv",log8);
 try{
 foreach(var arr in lists)foreach(var r in arr)r.forceRenderingOff=true;
 foreach(var which in new[]{-1,'''+order+''',-2}){
  var key="set"+which;
  aim(v,shot);
  if(which>=0)host.transform.rotation=Quaternion.AngleAxis(15f*.58f,Vector3.up)*host.transform.rotation;
'''+loop.replace('  var heading=host.transform.rotation;', '  var heading=host.transform.rotation;\n  if(which>=0)heading=Quaternion.AngleAxis(-15f*.58f,Vector3.up)*heading;')+'''
 }
 System.IO.File.WriteAllLines(outdir+"Cross.tsv",results);
 }finally{foreach(var arr in lists)foreach(var r in arr)r.forceRenderingOff=false;}
'''
 return section
build('SounderCross',cross('0,1,2,3'))
build('SounderFlip',cross('3,2,1,0'))
