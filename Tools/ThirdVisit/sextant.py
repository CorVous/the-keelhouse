"""Generate paired, temporary previews to diagnose renderer bounds. Does not edit the source scene."""
from pathlib import Path
import sys
T=Path(__file__).resolve().parent
O=T/'Output'
def make(label,change):
 source=(O/'BendWalkD.cs.txt').read_text(encoding='utf-8-sig')
 old='  proxy.localBounds=old.localBounds;'
 assert source.count(old)==1
 if change:
  source=source.replace(old,'  if(!old.localBounds.Equals(old.GetComponent<MeshFilter>().sharedMesh.bounds))proxy.localBounds=old.localBounds;')
 source=source.replace('Tools/Visit/Output/bench/Output/BendWalkD','Tools/ThirdVisit/Output/'+label)
 i=source.index(' {\n  results.Clear();')
 j=source.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"')
 source=(source[:i]+(T/'SextantViews.cs.txt').read_text(encoding='utf-8-sig')+'\n'+source[j:]).replace('1920,1080','960,540')
 prefix='  skyType.GetMethod("PrepareSkyline",methods)'
 assert source.count(prefix)==1
 source=source.replace(prefix,r'''  var auditRows=new List<string>{"district\tcustomOriginal\tmeshChanged\tmatchesMesh\toriginalSize\tcurrentSize\tmeshSize\tcenter\tentry"};
  for (int k=0;k<distant.Length;k++){
   var a=driver.distant[k];
   var p=distant[k];
   var orig=a.GetComponent<MeshFilter>().sharedMesh;
   var now=p.GetComponent<MeshFilter>().sharedMesh;
   float radiusP=Vector3.Distance(driver.centers[k],p.bounds.center)+p.bounds.extents.magnitude;
   auditRows.Add(string.Join("\t",k,!a.localBounds.Equals(orig.bounds),orig!=now,p.localBounds.Equals(now.bounds),a.localBounds.size.ToString("F5"),p.localBounds.size.ToString("F5"),now.bounds.size.ToString("F5"),p.bounds.center.ToString("F5"),Mathf.CeilToInt(780+radiusP)));
  }
  System.IO.File.WriteAllLines(outdir+"Bounds.tsv",auditRows);
'''+prefix)
 assert 'results.Clear()' not in source and 'undoShore?.Invoke()' in source
 (O/label).mkdir(exist_ok=True)
 (O/(label+'.cs.txt')).write_text(source,encoding='utf8')
def compare_build(rev):
 from bundle_skyline import read,compare
 actual=read(O/('Local'+rev)/'Serialized.tsv')
 for row in actual:
  for k in ('index','district','near','far','full','reduced'):row[k]=int(row[k])
 for label in ('SextantControl','Sextant'):
  preview=read(O/label/'Skyline.tsv')
  b=read(O/label/'Bounds.tsv')
  assert len(b)==533 and len(preview)==35
  if len(actual)==34:preview=preview[:-1]
  diffs=compare(actual,preview)
  print(label,len(diffs),'different fields',[(q['district'],q['field']) for q in diffs])
  print('custom original',sum(r['customOriginal']=='True' for r in b),'mismatched bounds',sum(r['matchesMesh']=='False' for r in b))
  if label=='SextantControl':assert preview==read(T/'Evidence/BendWalk/BendWalkDSkyline.tsv')[:len(actual)]
  else:assert not diffs,diffs
if __name__=='__main__':
 if len(sys.argv)==1:
  make('SextantControl',False)
  make('Sextant',True)
 else:compare_build(sys.argv[1])
