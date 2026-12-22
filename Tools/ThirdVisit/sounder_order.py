from sounder_prepare import build,o,t
prefix=(t/'Sounder.cs.txt').read_text(encoding='utf-8-sig').split(' var level8')[0]
code=prefix+'''
 var old8=new Dictionary<MeshRenderer,Material>();
 var copies8=new Dictionary<Material,Material>();
 try{
 foreach(var r in all8){
  if(r.sharedMaterials.Length!=1||r.sharedMaterial.shader.name!="Nightjar/Keelhouse Clay"||r.sharedMaterial.renderQueue!=2000)continue;
  var src8=r.sharedMaterial;
  if(!copies8.ContainsKey(src8))copies8[src8]=new Material(src8){hideFlags=HideFlags.HideAndDontSave};
  old8[r]=src8;r.sharedMaterial=copies8[src8];
 }
 foreach(string site8 in new[]{"Rain","Pier","ReverseCrest"}){
  var v=views.Single(x=>x[0]==site8);aim(v,shot);ready=false;set(host.transform.position,site8);
  var heading=host.transform.rotation;
  for(int round8=0;round8<9;round8++){
   for(int j=0;j<3;j++){
    int offset8=((round8+j)%3-1)*10;
    foreach(var m in copies8.Values)m.renderQueue=2000+offset8;
    host.transform.rotation=heading;
    if(round8==0){
     cam.Render();cam.Render();RenderTexture.active=shot;pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply();
     System.IO.File.WriteAllBytes(outdir+site8+"_"+offset8+".png",pic.EncodeToPNG());
    }
    bench(site8,offset8.ToString(),round8,13);
   }
  }
  System.IO.File.WriteAllLines(outdir+"Order.tsv",results);
 }
 }finally{
  foreach(var kv in old8)kv.Key.sharedMaterial=kv.Value;
  foreach(var m in copies8.Values)UnityEngine.Object.DestroyImmediate(m);
 }
'''
build('SounderOrder',code)
