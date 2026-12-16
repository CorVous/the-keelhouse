using static System.Math;
public static class Field {
 public const int Rate=24000;
 static Random rng=new(55881);
 static double U()=>rng.NextDouble();
 static int N;
 static double[] Band(double lo,double hi) {
  var a=new double[N]; double p=0,q=0,s=0;
  double r=1-Exp(-Tau*lo/Rate),t=1-Exp(-Tau*hi/Rate);
  for(int i=0;i<N;i++)a[i]=2*U()-1;
  for(int i=-Rate;i<N;i++){
   var v=a[(i+N)%N];p+=r*(v-p);q+=t*(v-q);
   if(i>=0){a[i]=q-p;s+=a[i]*a[i];}
  }
  for(int i=0;i<N;i++)a[i]/=Sqrt(s/N);
  return a;
 }
 static void Voice(double[] a,int start,double amp,double hz,double decay,double slide){
  int count=(int)(Rate*decay*8);
  double phase=0;
  for(int i=0;i<count;i++){
   double x=i/(decay*Rate);
   phase+=Tau*hz*(1+slide*(1-Exp(-x)))/Rate;
   a[(start+i)%N]+=amp*Sin(phase)*Exp(-x)*(1-Exp(-x*15));
  }
 }
 static void Blur(double[] data,double freq,int times=1){
  double f=1-Exp(-Tau*freq/Rate);
  for(int j=0;j<times;j++){
   double p=0;
   for(int i=-Rate;i<N;i++){
    p+=f*(data[(i+N)%N]-p);
    if(i>=0)data[i]=p;
   }
  }
 }
 static double[] Sea(){
  var a=Band(46,139);var foam=Band(610,3950);var rush=Band(170,730);
  Blur(a,245,2);Blur(foam,5500);Blur(rush,1200);
  for(int i=0;i<N;i++){
   double t=Tau*i/N;
   var swell=.55+.17*Sin(5*t)+.09*Sin(13*t+1.3)+.085*Sin(17*t+1.7);
   a[i]=(.74*a[i]+.29*rush[i])*swell+foam[i]*.036;
  }
  // A return wave climbs a wall, breaks into short splashes and drains away.
  for(int j=0;j<29;j++){
   int start=(int)(N*(j+.86*U())/29);
   double strength=.38+U()*.85,duration=.35+U()*.95;
   for(int i=0;i<duration*Rate*4;i++){
    int k=(start+i)%N;
    double u=i/(duration*Rate),wave=Exp(-1.78*u)*(1-Exp(-12*u));
    a[k]+=strength*wave*(rush[k]*.62+foam[k]*(.32+.24*Sin(41*u+Sin(23*u))));
   }
   for(int h=0;h<135;h++){
    int onset=(start+(int)(Pow(U(),1.33)*duration*Rate*2.16))%N;
    double f=285+Pow(U(),2.16)*3060;
    Voice(a,onset,(.078+U()*.17)*strength,f,.0016+7.8/f,.024+.117*U());
   }
   for(int h=0;h<5;h++){
    int onset=(start+(int)(U()*.43*Rate))%N;
    Voice(a,onset,strength*(.25+U()*.61),68+U()*145,.069+U()*.06,-.12);
   }
  }
  return a;
 }
 static double[] Air(bool open,int channel,double[] core){
  var low=Band(46,102);var wind=Band(110,350);var hiss=Band(460,1800);
  Blur(low,165,2);Blur(wind,510,2);Blur(hiss,2700,2);
  var a=new double[N];
  for(int i=0;i<N;i++){
   double t=Tau*i/N;
   double dir=channel*.94;
   double gale=.63+.18*Sin(t*3+dir)+.105*Sin(t*7+.6*dir)+.07*Sin(t*13+2.7);
   double breath=.5+.27*Sin(9*t+3*Sin(2*t)+dir)+.14*Sin(17*t);
   a[i]=gale*(core[i]*.55+low[i]*.59+wind[i]*(open?.78:.36)+hiss[i]*breath*(open?.32:.105));
  }
  for(int j=0;j<(open?18:10);j++){
   int start=(int)(U()*N);
   double f=open?199+U()*190:69+U()*94;
   Voice(a,start,.16+U()*.30,f,.25+U()*.52,open?.043:-.01);
   if(!open){
    Voice(a,start,.17,f*1.502,.4,.016);
    Voice(a,start,.087,f*3.11,.27,-.002);
   }
  }
  return a;
 }
 static void Render(string title,int seconds,int kind){
  N=seconds*Rate;
  var bed=Band(44,104);Blur(bed,146,2);
  var buffers=kind==0?new[]{Sea()}:new[]{Air(kind==2,0,bed),Air(kind==2,1,bed)};
  foreach(var channel in buffers){
   var eq=(double[])channel.Clone();Blur(eq,35);
   for(int i=0;i<N;i++)channel[i]-=eq[i];
   double rms=Sqrt(channel.Average(q=>q*q));
   for(int i=0;i<N;i++)channel[i]=.93*Tanh(.16*channel[i]/rms);
   Console.WriteLine($"{title} peak {channel.Max(Abs):F3}, RMS {Sqrt(channel.Average(q=>q*q)):F3}, seam {Abs(channel[^1]-channel[0]):F4}");
  }
  Wav("Output/"+title+".wav",buffers);
 }
 public static void Wav(string path,double[][] channels){
  using var f=new BinaryWriter(File.Create(path));
  int count=channels.Length, frames=channels[0].Length;
  f.Write("RIFF"u8);f.Write(36+frames*count*2);f.Write("WAVEfmt "u8);f.Write(16);
  f.Write((short)1);f.Write((short)count);f.Write(Rate);f.Write(Rate*count*2);f.Write((short)(2*count));f.Write((short)16);
  f.Write("data"u8);f.Write(frames*count*2);
  for(int i=0;i<frames;i++)foreach(var a in channels)f.Write((short)Clamp(Round(a[i]*32767),-32767,32767));
 }
 public static void Make(){
  Render("Quay wash",43,0);Render("Vault draft",47,1);Render("Weather side",53,2);
 }
}
