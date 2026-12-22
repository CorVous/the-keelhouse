"""Compare in-memory variants of Works with geometry and image settings unchanged."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'SamphireWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
assets=read(t/'Costs/Materials.cs.txt').replace('new[]{"Works","Keelhouse","KeelPools","KeelRunoff","KeelSea"}','new[]{"Works"}').replace('sets["Standard"]','sets["Normal"]')
assets=assets.replace('swaps.Add(material,clone);',r'''
   if(modeName!="Recompile"&&static119.Contains(material)){
     bool deck=deck119.Contains(material);
     if(modeName=="Skin"&&deck)continue;
     if(modeName=="Skin")clone.EnableKeyword("_RIB_CLEAR");
     if(modeName=="World"||modeName=="Both")
       clone.EnableKeyword((deck||modeName=="World"?"_RIB_BOARD":"_RIB_DRY")+(int)material.GetFloat("_Zone"));
   }
   swaps.Add(material,clone);''')
prepare=r'''
 var static119=new HashSet<Material>();var deck119=new HashSet<Material>();
 var selected119=new List<string>{"material\tzone\tink\tvehicle\tusers\tdeck\tblocks\teligible"};
 foreach(var m in available){
   var users=attached.Where(kv=>kv.Value.Contains(m)).Select(kv=>kv.Key).ToArray();
   int uv=users.Count(r=>r.additionalVertexStreams||r.GetComponent<MeshFilter>().sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord3));
   int blocks=users.Count(r=>r.HasPropertyBlock());
   if(uv>0)deck119.Add(m);
   float zone=m.GetFloat("_Zone"),ink=m.GetFloat("_Ink"),vehicle=m.GetFloat("_Vehicle");
   if(!m.IsKeywordEnabled("_QUAY_LIGHT")&&blocks==0&&ink==0&&vehicle==0&&(zone==0||zone==1))static119.Add(m);
   selected119.Add(string.Join("\t",m.name,zone,ink,vehicle,users.Length,uv,blocks,static119.Contains(m)));
 }
 System.IO.File.WriteAllLines(outdir+"Selected.tsv",selected119);
 if(static119.Count==0)throw new Exception("No candidates");
'''
assets=assets.replace(' var owns=',prepare+' var owns=')
pilot=r'''
 var sites72=new[]{"Pier"};int rounds72=8,frames72=48;var capture72=new[]{0,-11,11,-5,5};
 foreach(string mode119 in new[]{"Recompile","Skin","World","Both"}){
  NewVariant(mode119,"Works",src=>{
    if(mode119=="Recompile")return src+"\n ";
    string symbols=mode119=="Skin"?"_RIB_CLEAR":mode119=="World"?"_RIB_BOARD0 _RIB_BOARD1":"_RIB_DRY0 _RIB_DRY1 _RIB_BOARD0 _RIB_BOARD1";
    var change=src.Replace("#pragma target 4.5","#pragma target 4.5\n #pragma multi_compile_local __ "+symbols);
    change=change.Replace("float _Ink,_Zone,_Vehicle;",@"#if defined(_RIB_BOARD0) || defined(_RIB_DRY0)
 static const float _Ink=0, _Zone=0, _Vehicle=0;
 #elif defined(_RIB_BOARD1) || defined(_RIB_DRY1)
 static const float _Ink=0, _Zone=1, _Vehicle=0;
 #else
 float _Ink,_Zone,_Vehicle;
 #endif");
    change=change.Replace("#if !defined(_QUAY_LIGHT)","#if !defined(_QUAY_LIGHT) && !defined(_RIB_CLEAR) && !defined(_RIB_DRY0) && !defined(_RIB_DRY1)");
    return change;
  });
 }
'''
runner=read(t/'BollardRun.cs.txt').replace('Standard','Normal').replace('Repeat','Full')
runner=runner.replace('  var maps72=',r'''  System.IO.File.WriteAllLines(outdir+"Keys.tsv",sets.SelectMany(s=>s.Value.Select(p=>string.Join("\t",s.Key,p.Value.name,string.Join(",",p.Value.shaderKeywords)))));
  var maps72=''')
s=(head+assets+pilot+runner+'\n'+tail).replace('Tools/Visit/Output/bench/Output/SamphireWalkD','Tools/ThirdVisit/Output/RibbedPier')
assert s.count('Output/RibbedPier')==2
(o/'RibbedPier.cs.txt').write_text(s,encoding='utf8')

if sys.argv[1:]==['held']:
 s=s.replace('RibbedPier','RibbedHeld').replace('new[]{"Pier"};int rounds72','new[]{"Right","Arc","Bank","West","Orchard","ReverseHomes","Rain","ReverseCrest"};int rounds72').replace('new[]{"Recompile","Skin","World","Both"}','new[]{"Recompile","Skin"}')
 (o/'RibbedHeld.cs.txt').write_text(s,encoding='utf8')
