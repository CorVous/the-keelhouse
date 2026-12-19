"""Reuse the unchanged Seventh route. Apply the same group distances as the build."""
from pathlib import Path
import subprocess,sys
base=Path('Tools/Sixth')
out=base/'Output'
out.mkdir(exist_ok=True)
(out/'Arrival.cs.txt').write_text((base/'Arrival.cs.txt').read_text(encoding='utf-8-sig'),encoding='utf8',newline='\n')
other=Path('Tools/Seventh')
for file in ['Continuous','Views','FogDepth','Switch','CheckProgram','Compile']:
    if file=='Continuous':
        subprocess.run([sys.executable,'-B',str(other/'continuous.py'),'Continuous'],check=True)
    if file=='Compile':
        continue
    source=(other/'Output'/(file+'.cs.txt')).read_text(encoding='utf-8-sig')
    if file=='CheckProgram':
        (out/'CheckProgram.cs.txt').write_text(source,encoding='utf8')
        continue
    line='var enterSquared=driver.enterSquared;var leaveSquared=driver.leaveSquared;'
    assert source.count(line)==1
    source=source.replace(line,'''
 var arrivalType=typeof(Nightjar.KeelArrival);
 var reach=(float[][])arrivalType.GetMethod("Ranges",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,new object[]{driver});
 var enterSquared=reach[0];var leaveSquared=reach[1];
 int shortened=0;
 for(int index=0;index<enterSquared.Length;index++){
  float a=Mathf.Sqrt(enterSquared[index]),b=Mathf.Sqrt(leaveSquared[index]);
  float c=Mathf.Sqrt(driver.enterSquared[index]),d=Mathf.Sqrt(driver.leaveSquared[index]);
  if(a>c||Mathf.Abs((b-a)-(d-c))>.003f||!(b>a&&a>0))throw new Exception("Bad range "+index);
  if(a>=c)continue;
  shortened++;
  float radius(Renderer r)=>Vector3.Distance(r.bounds.center,driver.centers[index])+r.bounds.extents.magnitude;
  float edge=radius(driver.distant[index]);
  for(int j=driver.starts[index];j<driver.starts[index+1];j++)edge=Mathf.Max(edge,radius(driver.details[j]));
  if(a-edge<219.99f)throw new Exception("Margin "+index);
 }
 System.IO.File.WriteAllText(outdir+"Ranges.txt",shortened+" / "+enterSquared.Length);
''')
    source=source.replace('if(scene.path!=','if(scene.isDirty || scene.path!=').replace('scene.isDirty || scene.isDirty ||','scene.isDirty ||')
    if file=='Continuous':
        for label in sys.argv[1:] or ('FinalA','FinalB','FinalC'):
            assert label.isalpha()
            text=source.replace('Tools/Seventh/Output/Continuous','Tools/Sixth/Output/'+label)
            (out/(label+'.cs.txt')).write_text(text,encoding="utf8",newline="\n")
    else:
        source=source.replace('Tools/Seventh/Output/','Tools/Sixth/Output/')
        (out/(file+'.cs.txt')).write_text(source,encoding='utf8',newline='\n')
        if file=='Views':
            checks=(base/'Water.cs.txt').read_text(encoding='utf-8-sig')
            water=source[:source.index('  var keys=new[]{"Pier"')]+checks+'\n'+source[source.rindex(' }finally{scope?.Dispose();'):]
            (out/'Water.cs.txt').write_text(water,encoding='utf8',newline='\n')
