"""Survey the submerged banks on the current production code. Run from Nightjar."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(t/'SteamTemplate.cs.txt').read_text(encoding='utf8')
h=s[:s.index(' var roster=new List<string>')]
end=s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
def emit(tag,body):
 (o/('Swell'+tag+'.cs.txt')).write_text((h+body+end).replace('Output/VelaWalk','Output/Swell'+tag),encoding='utf8')
source=(t/'below_deck.py').read_text()
dive=source.split("dive=r'''")[1].split("'''")[0]
assert '16f' in dive
pilot=dive.replace('2929,2930,2931,2932,2933','2932')
pilot=pilot.replace('for(int j=0;j<16;j++)','''for(int gap=0;gap<=24;gap+=4){
  foreach(int z in subset49){
    previewSky.skylineEntry[z]=(inner49+gap)*(inner49+gap);
    previewSky.skylineExit[z]=(outer49+gap)*(outer49+gap);
  }
  for(int j=0;j<16;j++)''').replace('for(int k=0;k<6;k++){','for(int behind=0;behind<=16;behind+=2){ int k=5;')
pilot=pilot.replace('inner49-16f','inner49+gap-Mathf.Max(.25f,behind)').replace('name49,idx,k,fov','name49,gap,behind,fov').replace(r'site\tidx\tk\t',r'site\textra\tlate\t')
pilot=pilot.replace('score>60||j==8||j==10||j==0||j==12||j==13','j==10&&(behind==8||behind==16)').replace('name49+idx+"K"+k','name49+gap+"D"+behind')
pilot=pilot.replace('System.IO.File.WriteAllLines(outdir+"Dives.tsv"','}\n System.IO.File.WriteAllLines(outdir+"Pilot.tsv"')
emit('Pilot',pilot.replace('outer49+20','outer49+gap+20'))

def readBody(file):
 data=(o/(file+'.cs.txt')).read_text(encoding='utf-8-sig').replace('Output/'+file,'Output/VelaWalk')
 assert data.startswith(h) and data.endswith(end),file
 return data[len(h):-len(end)]
original=readBody('SternProof')
prefix=original[original.index(' var observations68='):original.index('   if(dir<2&&')]
suffix=original[original.index('   var a=Get68(k);'):original.index(' System.IO.File.WriteAllLines(outdir+"Replay.tsv"')]
shot=prefix+suffix
shot=shot.replace('foreach(var item in System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/SternStock/Family.tsv").Skip(1)){','''foreach(var item in System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Stern/Stock/Family.tsv").Skip(1)){''')
assert 'var lev68=' in shot
sight=shot.replace('var lev68=members[id68];','''if(id68!=1072&&id68!=2703)continue;
  var lev68=members[id68];''').replace('for(int dir=0;dir<4;dir++)for(int k=0;k<lev68.Length-1;k++){','''float radius72=lev68.SelectMany(l=>l.renderers).Max(r=>Vector3.Distance(r.bounds.center,center68)+r.bounds.extents.magnitude);
  for(int dir=0;dir<4;dir++)foreach(float margin72 in new[]{0f,18f,24f,30f,36f,42f,48f}){int k=1;''')
sight=sight.replace('float dist=sizes[id68]/lev68[k].screenRelativeTransitionHeight*bias68','float dist=Math.Max(sizes[id68]/lev68[k].screenRelativeTransitionHeight,3f*(radius72+margin72))*bias68').replace('id68,k,dir,fov68','id68,margin72,dir,fov68').replace(r'group\tstep\t',r'group\tmargin\t').replace('if(diff68>120||','if(margin72==36||').replace('id68+"L"+k','id68+"L"+margin72')
assert 'Math.Max(sizes' in sight and 'radius72=' in sight
emit("Sight",sight)

verify=(t/'OffingVerify.cs.txt').read_text(encoding='utf-8-sig')
verify=verify[verify.index('  var testsSky'):verify.index('  foreach(var vSky in views)')]
check=source.split("check=r'''")[1].split("'''")[0].replace('51.99f','67.99f')
emit("Check",check+verify)
study=source.split("study=r'''")[1].split("'''")[0]
sweep=source.split("sweep=r'''")[1].split("'''")[0]
swim=study+dive.replace('  for(int j=0;j<16;j++)',sweep+'  for(int j=0;j<16;j++)').replace('for(int k=0;k<6;k++){','for(int speed51=0;speed51<4;speed51++){ int k=5;')
swim=swim.replace('inner49-16f','inner49-worst51[speed51]').replace('name49,idx,k,fov','name49,idx,speed51,fov').replace('name49+idx+"K"+k','name49+idx+"S"+speed51')
swim=swim.replace('if(score>60||j==8||j==10||j==0||j==12||j==13)','if(score>60||(j==14&&speed51==2))')
swim=swim.replace('"Dives.tsv"','"Swim.tsv"').replace('+"oldA"','+"swimOldA"').replace('+"oldB"','+"swimOldB"')
alternate=dive.replace('    cam.targetTexture=shot;', '    dir49=Quaternion.Euler(0,3.75f,0)*dir49;\n    cam.targetTexture=shot;')
alternate=alternate.replace('name49+idx+"K"','name49+idx+"J"').replace('"Dives.tsv"','"Angles.tsv"').replace('+"oldA"','+"angleOldA"').replace('+"oldB"','+"angleOldB"')
emit("Water",'{'+dive+'}\n{'+swim+' System.IO.File.WriteAllLines(outdir+"Curves.tsv",curves51);\n}\n{'+alternate+'}')
proof=shot.replace('for(int dir=0;dir<4;dir++)', '''bool focus72=item.Contains("Hearth Roof and frame ")||item.Contains(" chart");
  for(int dir=0;dir<(focus72?6:4);dir++)''')
for old,extra in [('2f,1f,1f,2f','1f,1f'),('86f,108f,112f,91f','110f,112f'),('-6f,-11f,-3f,4f','-8f,-4f'),('25f,235f,128f,301f','223f,58f')]:
 assert old+'}[dir]' in proof
 proof=proof.replace(old+'}[dir]',old+','+extra+'}[dir]')
proof=proof.replace('if(diff68>120||','if(diff68>120||(k==1&&focus72&&(dir==1||dir>=4))||')
emit("Proof",proof)
emit("Walk",readBody('SternWalk'))

