"""Attribute visible changes by withholding one actual displayed component at a time."""
from pathlib import Path
import csv,sys,collections,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Clothwork'
if sys.argv[1]=='prepare':
 s=(o/'ArchNew.cs.txt').read_text(encoding='utf-8-sig').replace('Output/ArchNew','Output/ArchTrace')
 s=s.replace('foreach(int idx9 in all9){','''var ownerHits=new List<string>{"group\\tcut\\tdirection\\tside\\trenderer\\tchanged\\tvisible\\thelp\\thurt\\tcontrol\\tposition\\tfov"};
    foreach(int idx9 in new[]{2744,2745,2751,2363,2364}){''')
 s=s.replace('if(lev9[k].screenRelativeTransitionHeight==0)continue;', '''if((dir9!=2 && dir9!=9) || (k>0 && idx9!=2744 && idx9!=2745 && idx9!=2751))continue;
      if(lev9[k].screenRelativeTransitionHeight==0)continue;''')
 s=s.replace('var score21=Diff(near21,far21);',r'''var score21=Diff(near21,far21);
         bool Changed27(Color32 x,Color32 y)=>Math.Abs(x.r-y.r)+Math.Abs(x.g-y.g)+Math.Abs(x.b-y.b)>60;
         for(int side27=0;side27<2;side27++){
          var reference27=side27==0?near21:far21;
          var other27=side27==0?far21:near21;
          OverrideLevel(idx9,k+side27);
          var control27=Diff(reference27,Snap());
          foreach(var raw27 in lev9[k+side27].renderers){
           var part27=Shown(raw27);
           bool previous27=part27.forceRenderingOff;
           try{
            part27.forceRenderingOff=true;
            var missing27=Snap();
            int influenced27=0,match27=0,still27=0;
            for(int p27=0;p27<reference27.Length;p27++){
             if(!Changed27(reference27[p27],other27[p27]))continue;
             bool affected27=Changed27(reference27[p27],missing27[p27]);
             if(!affected27)continue;
             influenced27++;
             if(!Changed27(other27[p27],missing27[p27]))match27++;
             else still27++;
            }
            ownerHits.Add(string.Join("\t",idx9,k,dir9,side27,raw27.name,score21,influenced27,match27,still27,control27,host.transform.position,cam.fieldOfView));
           }finally{part27.forceRenderingOff=previous27;}
          }
          ResetLevels();
         }''')
 s=s.replace('System.IO.File.WriteAllLines(outdir+"Mask.tsv",vals9);','System.IO.File.WriteAllLines(outdir+"Owners.tsv",ownerHits);System.IO.File.WriteAllLines(outdir+"Mask.tsv",vals9);')
 assert 'var ownerHits=' in s and 'missing27=Snap' in s and 'Owners.tsv' in s
 (o/'ArchTrace.cs.txt').write_text(s,encoding='utf8')
else:
 from spindle_report import load,read,save
 d=load("Trace",["Owners","Visible","Models"])
 assert sorted(read(d/'Roster.tsv'))==sorted(read(e/'Walk'/'Roster.tsv'))
 f=list(csv.DictReader((d/'Owners.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 assert all(int(r['control'])==0 for r in f)
 key=lambda r:tuple(map(int,[r[k] for k in ('group','cut','direction','side')]))
 groups=collections.defaultdict(list)
 for r in f:groups[key(r)].append(r)
 assert len(groups)==32
 expected=collections.Counter((int(r[0]),int(r[1])) for r in read(d/'Models.tsv'))
 report=[['group','cut','direction','side','members','changed','most_involved','visible','resolved_by_omission','other_visible','camera','fov']]
 for (i,c,a,side),rows in sorted(groups.items()):
  assert len(rows)==expected[i,c+side]
  best=max(rows,key=lambda r:int(r['visible']))
  report.append([i,c,a,side,len(rows),best['changed'],best['renderer'],best['visible'],best['help'],best['hurt'],best['position'],best['fov']])
  if int(best['changed'])>=1000:print(*report[-1][:9])
 save(d/'Leaders.tsv',report)
 print(len(f),'individual omissions')

