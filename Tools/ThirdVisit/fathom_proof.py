"""Verify the saved fog variant on 124 moving camera paths with no keyword overrides."""
from pathlib import Path
T=Path("Tools/ThirdVisit")
O=T/'Output'
E=T/'Evidence/FathomProof'
E.mkdir(exist_ok=True)
s=(O/'LamplightRepeatD.cs.txt').read_text(encoding='utf-8-sig')
h=(T/'Fathom.cs.txt').read_text(encoding='utf-8-sig')
h=h[h.index(' var fog='):h.index(' if(!fog.InitializeOnStart')].replace(' var src=System.IO.File.ReadAllText(AssetDatabase.GetAssetPath(oldMat.shader)).Replace("\\r","");','')
a=s.index('results.Clear();')
b=s.index(' }finally{scope?.Dispose();',a)
body=r'''
 results.Clear();
 if(fog.BicubicFroxelFilter||!fog.InitializeOnStart||!oldMat.IsKeywordEnabled("_FROXEL_BILINEAR"))throw new Exception("Saved settings");
 var tmpFog=new Material(oldMat){hideFlags=HideFlags.HideAndDontSave};
 var tmpBuild=new Material(oldBuild){hideFlags=HideFlags.HideAndDontSave};
 int seenFog=0;
 Exception failedFog=null;
 void Before(Camera c){
  if(c!=cam||failedFog!=null)return;
  try{
   clearFog();
   RenderTexture atlas=ensure(fog,c,true);
   updateFog(fog,c,atlas);blitFog(fog,atlas,c,false,true);
   if(!atlas||!atlas.IsCreated()||tmpFog.GetVector("_VRCLVFogFroxelGridParams").y!=64||tmpFog.GetVector("_VRCLVFogFroxelCameraParams").x!=32||!tmpFog.IsKeywordEnabled("_FROXEL_BILINEAR")||!tmpFog.IsKeywordEnabled("_FOG_MEDIUM_EXCLUDERS")||Shader.GetGlobalFloat("_UdonClusteringEnabled")<.5f||fmr.sharedMaterial!=tmpFog)throw new Exception("Missing live setting at "+seenFog);
   seenFog++;
  }catch(Exception e){failedFog=e;}
 }
 void After(Camera c){if(c==cam)clearFog();}
 var oldAsync=ShaderUtil.allowAsyncCompilation;
 try{
  ShaderUtil.allowAsyncCompilation=false;
  cam.depthTextureMode|=DepthTextureMode.Depth;
  fmr.sharedMaterial=fog.RenderMaterial=tmpFog;fog.FroxelMaterial=tmpBuild;
  Camera.onPreRender+=Before;Camera.onPostRender+=After;
  foreach(var v in views){
   foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
   cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
   aim(v,shot);ready=false;set(host.transform.position,v[0]);
   var facing=host.transform.rotation;
   for(int i=-2;i<=2;i++){
    host.transform.rotation=Quaternion.AngleAxis(5.5f*i,Vector3.up)*facing;
    cam.Render();
    if(failedFog!=null)throw failedFog;
    if(i==0&&(v[0]=="Pier"||v[0]=="ReverseCrest"||v[0]=="Water_Backwash"||v[0]=="Rain")){
     sync();pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply();
     System.IO.File.WriteAllBytes(outdir+v[0]+".jpg",pic.EncodeToJPG(93));
    }
   }
   results.Add(string.Join("\t",v[0],seenFog,string.Join(",",tmpFog.shaderKeywords),tmpFog.GetVector("_VRCLVFogFroxelGridParams"),tmpFog.GetVector("_VRCLVFogFroxelCameraParams")));
  }
  sync();
  if(seenFog!=620||results.Distinct().Count()!=124)throw new Exception("Coverage "+seenFog);
  System.IO.File.WriteAllLines(outdir+"Sites.tsv",results);
 }finally{
  Camera.onPreRender-=Before;Camera.onPostRender-=After;
  clearFog();
  ShaderUtil.allowAsyncCompilation=oldAsync;
  fmr.sharedMaterial=fog.RenderMaterial=oldMat;fog.FroxelMaterial=oldBuild;
  UnityEngine.Object.DestroyImmediate(tmpFog);UnityEngine.Object.DestroyImmediate(tmpBuild);
 }
 }
'''
s=s[:a]+h+body+s[b:]
(O/'FathomProof.cs.txt').write_text(s.replace("Tools/Visit/Output/bench/Output/LamplightRepeatD","Tools/ThirdVisit/Evidence/FathomProof"))

