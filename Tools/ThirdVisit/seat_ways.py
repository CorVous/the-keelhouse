from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
raw=(o/'SlipwayD.cs.txt').read_text(encoding='utf-8-sig')
head=raw[:raw.index(' views=views.Concat(')].replace("Tools/Visit/Output/bench/Output/SlipwayD/","Tools/ThirdVisit/Output/SeatWays/").replace('1920','960').replace('1080','540')
tail=raw[raw.index(' }finally{scope?.Dispose();'):].replace("Tools/Visit/Output/bench/Output/SlipwayD.txt","Tools/ThirdVisit/Output/SeatWays.txt")
part=(t/'RiggingPass.cs.txt').read_text(encoding='utf-8-sig').replace('if(outdir.Contains("Outer")){\n   itinerary.Clear();','{')
new='''
  for(int anchor=0;anchor<4;anchor++){
   var parts=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/SeatFit/Joints.tsv")[anchor].Split('\\t');
   Vector3 PointAt(int q)=>new Vector3(float.Parse(parts[q]),float.Parse(parts[q+1]),float.Parse(parts[q+2]));
   var low=PointAt(9);var upper=PointAt(6);
   for(int j=0;j<=112;j++){
    var a=j/112f;
    var watch=Vector3.Lerp(low,upper,.5f-.5f*Mathf.Cos(2*Mathf.PI*a));
    var nearP=anchor<2?new Vector3(491,129.61f,-1310):new Vector3(621,116.61f,-1066);
    var farP=anchor<2?new Vector3(890,30,-1840):new Vector3(133,77,-577);
    var p=Vector3.Lerp(nearP,farP,a*a);
    Add("Stay"+anchor+"x"+j,p,watch,anchor%2==0?74:94,j==0,j%14==0);
   }
  }
'''
part=part.replace('  System.IO.File.WriteAllLines(outdir+"Eyes.tsv"',new+'  System.IO.File.WriteAllLines(outdir+"Eyes.tsv"')
(o/'SeatWays.cs.txt').write_text(head+part+'\n'+tail,encoding='utf8')

