from pathlib import Path
import re
root=Path('Tools/Daywatch')
src=Path("Tools/Landfall/Air.cs").read_text()
s=src.replace('static V Trace(V ray,float jitter){','''static readonly V pole=V.Normalize(new V(-.302268f,.9135455f,.272164f));
 static readonly V dawn=V.Transform(sun,Quaternion.CreateFromAxisAngle(pole,-1.82f));
 static readonly V dusk=V.Transform(sun,Quaternion.CreateFromAxisAngle(pole,1.82f));
 static readonly V moon=V.Transform(V.Normalize(new V(-.862f,.347f,.369f)),Quaternion.CreateFromAxisAngle(pole,PI));
 static float Direct(V p,V dir){
   float shadow=0,s=.06f;
   for(int j=0;j<8;j++){
    float ds=.103f+s*.595f;
    shadow+=Density(p+dir*s,true)*ds;
    if(shadow>3)break;
    s+=ds;
   }
   return .68f*Exp(-2.17f*shadow)+.32f*Exp(-.48f*shadow);
 }
 static V Trace(V ray,float jitter){''')
s=s.replace('float trans=1,light=0;', 'float trans=1;V light=V.Zero;')
a=s.index('   float shadow=0;',s.index('static V Trace('))
s=s[:a]+'''   V direct=new V(Direct(p,dawn),Direct(p,dusk),Direct(p,moon));
'''+s[s.index('   float amount=',a):]
s=s.replace('(.08f+.126f*Sat(p.Y*.104f)+.88f*direct)','(new V(.08f+.126f*Sat(p.Y*.104f))+.88f*direct)').replace('light+=trans*fringe*(.59f+.23f*bank);','light+=new V(trans*fringe*(.59f+.23f*bank));').replace('light+=amount*.12f;', 'light+=new V(amount*.12f);')
s=s[:s.index('  var q=ray*11.6f')]+'''  return light;
 }
'''+s[s.index(' static byte B'):]
s=s[:s.index(' static void Moon()')]+''' static void Stars(){
  const int w=2048,h=1024;
  float[] stars=new float[w*h];
  byte[] atlas=new byte[w*h*3];
  V axis=V.Normalize(new V(.56f,.43f,-.72f));
  var rnd=new Random(119);
  for(int k=0;k<5200;k++){
   float a=rnd.NextSingle()*w;
   float elevation=Asin(2*rnd.NextSingle()-1);
   float y=h*(elevation/PI+.5f);
   float r=.32f+.41f*Pow(rnd.NextSingle(),6);
   float lux=.105f+.89f*Pow(rnd.NextSingle(),3);
   for(int j=Math.Max(0,(int)y-3);j<h&&j<=y+3;j++)
   for(int i=(int)a-5;i<=a+5;i++){
    float dx=(i+.5f-a)*Max(.21f,Cos(elevation)),dy=j+.5f-y;
    stars[j*w+(i+w)%w]+=lux*Exp(-.65f*(dx*dx+dy*dy)/(r*r));
   }
  }
  Parallel.For(0,h,opt,j=>{
   for(int i=0;i<w;i++){
    float lat=((j+.5f)/h-.5f)*PI,lon=2*PI*((i+.5f)/w-.5f);
    V p=new V(Sin(lon)*Cos(lat),Sin(lat),Cos(lon)*Cos(lat));
    float stria=V.Dot(p,axis)+.073f*Fr(p*6);
    float band=Exp(-27*stria*stria)*Sat(.55f+.75f*Fr(p*8,7,.64f));
    float rift=S(.005f,.10f,Abs(stria+.042f*Fr(p*25,6)));
    int o=j*w+i;atlas[o*3]=B(Sqrt(stars[o]));atlas[o*3+1]=B(band*(.25f+.75f*rift));
    atlas[o*3+2]=B(.5f+Fr(p*4)*.68f);
   }
  });
  File.WriteAllBytes("Output/Stars.rgb",atlas);
 }
'''+s[s.index(' static void Main('):]
s=s.replace('  Moon();','  Stars();').replace('Output/Front.rgb','Output/Hours.rgb')
(root/'Output'/'Phase.cs').write_text(s)
