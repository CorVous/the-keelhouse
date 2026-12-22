from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'SeatWays.cs.txt').read_text().replace('SeatWays','SeatReplay')
# Independent new paths after choosing the joint shape.
extra='''
  for(int k=0;k<3;k++){
   var a=new[]{new Vector3(402,58,-1803),new Vector3(880,56,-640),new Vector3(23,74,-845)}[k];
   var b=new[]{new Vector3(595,124,-1110),new Vector3(491,130,-1313),new Vector3(635,148,-1176)}[k];
   for(int n=0;n<=123;n++){
    float u=n/123f;
    var eyePt=Vector3.Lerp(a,b,u);
    var target=Vector3.Lerp(new Vector3(491,147,-1301),new Vector3(621,133,-1078),k==1?1-u:u);
    Add("Extra"+k+"x"+n,eyePt,target,new[]{86f,73f,97f}[k],n==0,n%40==0);
   }
  }
'''
s=s.replace('  System.IO.File.WriteAllLines(outdir+"Eyes.tsv"',extra+'  System.IO.File.WriteAllLines(outdir+"Eyes.tsv"')
(o/'SeatReplay.cs.txt').write_text(s,encoding='utf8')

