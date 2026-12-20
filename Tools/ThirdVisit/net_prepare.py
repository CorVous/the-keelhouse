"""Rebuild from timing.py prepare Weir. NetDive checks immersion at absolute heights."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
ranges={'NetBase':(0,8),'NetSaved':(0,8),'NetHold':(8,12),'NetLines':(0,12),'NetDive':(8,10),'NetSwim':(8,10)}
begin,end=ranges[tag]
s=(o/'WeirD.cs.txt').read_text(encoding='utf-8-sig')
fragment=(t/'NetCompare.cs.txt').read_text(encoding='utf-8-sig')
fragment=fragment.replace('@tag@',tag).replace('@start@',str(begin)).replace('i<dirs9.Length;',f'i<{end};')
if tag in ('NetDive','NetSwim'):
 fragment=fragment.replace('pos9=center9+flat9*Mathf.Sqrt(distance9*distance9-1)+Vector3.up;',
     'float lift9=(i==8?-1.6f:-2.45f)-center9.y;pos9=center9+flat9*Mathf.Sqrt(distance9*distance9-lift9*lift9)+Vector3.up*lift9;')
 fragment=fragment.replace('i==8||i==10','i==8||i==9||i==10')
 fragment=fragment.replace('if(!end9)g9.ForceLOD(j+1);',
     '''foreach(var r in members9)r.forceRenderingOff=true;
        var empty9=Frame9("c");
        for(int k=0;k<members9.Length;k++)members9[k].forceRenderingOff=blocked9[k];
        support9=Count9(left9,empty9,out _,out _);
        if(!end9)g9.ForceLOD(j+1);''').replace('Color32[] left9,right9;', 'int support9; Color32[] left9,right9;')
 fragment=fragment.replace('residual\\teye','residual\\teye\\tvisible_pixels').replace('restored9,pos9.ToString("F3")','restored9,pos9.ToString("F3"),support9')
if tag=='NetSwim':
 fragment=fragment.replace('for(int i=8;', '''foreach(var probe9 in levels9[0].renderers.Where(r=>r.name.StartsWith("Wash Batea ")))
     for(int i=8;''').replace('j<levels9.Length;j++){\n       bool end9','j<1;j++){\n       bool end9')
 fragment=fragment.replace('var pos9=center9+', '''distance9=14f;
       center9=probe9.bounds.center;center9.y=-1.7f;
       code9=probe9.name.Substring(11).Replace(" ","_");
       var pos9=center9+''').replace('foreach(var r in members9)r.forceRenderingOff=true;\n        var empty9','probe9.forceRenderingOff=true;\n        var empty9')
p=s[:s.index('  results.Clear();')]+fragment+s[s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
(o/(tag+'.cs.txt')).write_text(p.replace('WeirD',tag),encoding='utf8')
