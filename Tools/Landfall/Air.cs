using System.Numerics;
using System.Runtime.CompilerServices;
using static System.MathF;
using V=System.Numerics.Vector3;

class Air {
 const int M=127;
 static readonly float[] lattice=new float[128*128*128];
 static readonly V sun=new(.6302226f,.5299193f,-.5674549f);
 static readonly ParallelOptions opt=new(){MaxDegreeOfParallelism=9};
 [MethodImpl(MethodImplOptions.AggressiveInlining)]
 static float Sat(float a)=>Math.Clamp(a,0,1);
 [MethodImpl(MethodImplOptions.AggressiveInlining)]
 static float Ease(float a)=>a*a*(3-2*a);
 [MethodImpl(MethodImplOptions.AggressiveInlining)]
 static float S(float a,float b,float x)=>Ease(Sat((x-a)/(b-a)));
 [MethodImpl(MethodImplOptions.AggressiveInlining)]
 static float L(float a,float b,float x)=>a+(b-a)*x;
 [MethodImpl(MethodImplOptions.AggressiveInlining)]
 static float N(V p){
  int x=(int)Floor(p.X),y=(int)Floor(p.Y),z=(int)Floor(p.Z);
  float u=Ease(p.X-x),v=Ease(p.Y-y),w=Ease(p.Z-z);
  int a=x&M,b=(x+1)&M,c=(y&M)<<7,d=((y+1)&M)<<7,e=(z&M)<<14,f=((z+1)&M)<<14;
  var t=lattice;
  return L(L(L(t[e+c+a],t[e+c+b],u),L(t[e+d+a],t[e+d+b],u),v),
           L(L(t[f+c+a],t[f+c+b],u),L(t[f+d+a],t[f+d+b],u),v),w);
 }
 static float Fr(V p,int oct=5,float gain=.52f) {
  float amp=.6f,val=0;
  for(int k=0;k<oct;k++){
   val+=amp*N(p);
   p=new V(p.Z*1.714f+p.X*1.06f,p.Y*2.017f,p.X*1.714f-p.Z*1.06f)+new V(15,21,9);
   amp*=gain;
  }
  return val;
 }
 // Isolated convective columns and associated spreading caps, km.
 readonly record struct Cell(float x,float z,float h,float radius,float lean);
 static Cell[] cells={
  new(19,13,11.8f,4.3f,1.4f),new(13.4f,15,7.4f,3.15f,.6f),new(21,9,6,3,.65f),
  new(-10,-17,8.6f,3.2f,1.74f),new(-15,-15,11.6f,4,1.65f),new(-19,-14,7.9f,3.2f,.72f),
  new(6,-23,5.6f,2.55f,.8f),new(8,-21,4,2.2f,.5f),
  new(-3,22,7.1f,3.45f,1.1f),new(-8,24,4.45f,3.2f,1.3f),
  new(-23,-1,5.9f,3.2f,1.2f),new(22,-8,6.6f,3,1f)
 };
 static float Density(V p,bool shadow=false){
  float h=p.Y;
  if(h<1||h>13.8f)return 0;
  float d=-10;
  if(h<3.9f){
   float baseNoise=N(p*.201f);
   d=-.183f+.31f*baseNoise+.214f*N(p*.584f)-.39f*Abs(h-2.06f);
   d-=.65f*S(1.67f,1.2f,h);
  }
  if(p.X*p.X+p.Z*p.Z>52){
   foreach(var c in cells){
    float v=h/c.h;
    if(v>1.3f)continue;
    float spread=S(.73f,.969f,v)*S(1.16f,1.01f,v)*S(7,10,c.h);
    float ax=(p.X-c.x-c.lean*v-1.83f*spread)/(c.radius*(1+.78f*spread));
    float az=(p.Z-c.z+.37f*v+.72f*spread)/(c.radius*(1+.42f*spread));
    float r=ax*ax+az*az;if(r>2.8f)continue;
    float a=Min(.608f-.688f*r,3.4f*(1.01f-v));
    d=Max(d,a-.57f*S(1.91f,1.09f,h));
   }
  }
  if(d<-.53f)return 0;
  float val=d+.525f*Fr(p*1.04f,shadow?3:6,.56f);
  return S(-.01f,.36f,val)*S(1.06f,1.52f,h);
 }
 static V Trace(V ray,float jitter){
  float y=ray.Y;
  if(y<=0)return V.Zero;
  float trans=1,light=0;
  float end=Min(34,13.8f/y);
  for(float t=1.12f/y+jitter*.091f;t<end && trans>.009f;){
   V p=t*ray;
   float d=Density(p);
   float step=Min(.126f,.055f+t*.0037f);
   t+=d>.0f?step:step*1.48f;
   if(d<=0)continue;
   float shadow=0;
   float s=.06f;
   for(int j=0;j<8;j++){
    float ds=.103f+s*.595f;
    shadow+=Density(p+sun*s,true)*ds;
    if(shadow>3)break;
    s+=ds;
   }
   float direct=.68f*Exp(-2.17f*shadow)+.32f*Exp(-.48f*shadow);
   float amount=trans*(1-Exp(-d*step*4.65f));
   light+=amount*(.08f+.126f*Sat(p.Y*.104f)+.88f*direct);
   trans-=amount;
  }
  if(y<.064f){
   var sheet=ray*42;
   float bank=Fr(new V(sheet.X,137*y,sheet.Z),5);
   float fringe=S(-.57f,.57f,bank)*S(.06f,.012f,y)*S(.002f,.021f,y)*.51f;
   light+=trans*fringe*(.59f+.23f*bank);
   trans*=1-fringe;
  }
  if(y<.128f){
   float streak=Fr(new V(ray.X*105f,2+y*3,ray.Z*105f),4);
   foreach(var c in cells){
    if(c.h<6)continue;
    float depth=c.x*ray.X+c.z*ray.Z;if(depth<0)continue;
    float height=y*depth;
    float wind=c.x*ray.Z-c.z*ray.X+.46f*height;
    float drench=S(c.radius*1.15f,c.radius*.35f,Abs(wind+.18f*streak))
       *S(2.38f,1.63f,height)*S(-.39f,.73f,height+.32f*streak)
       *(.6f+.254f*streak);
    float amount=trans*Sat(drench);
    trans-=amount;light+=amount*.12f;
   }
  }
  var q=ray*11.6f/Max(.12f,y);
  float bend=Fr(q*.069f,4);
  float silk=Fr(new V(q.X*.068f,q.Y*.14f,q.Z*.39f+bend*1.45f),6,.588f);
  float cirrus=S(-.03f,.63f,silk)*S(-.26f,.43f,bend+.18f)*S(.042f,.23f,y);
  return new V(1-trans,light,cirrus);
 }
 static byte B(float x)=>(byte)(255*Sat(x)+.5f);
 static void Sky(int w,int aa){
  int h=w/4;var rgb=new byte[w*h*3];
  Parallel.For(0,h,opt,j=>{
   var rng=new Random(j+741);
   for(int i=0;i<w;i++){
    V result=V.Zero;
    for(int a=0;a<aa;a++){
     float u=(i+(aa==1?.5f:rng.NextSingle()))/w,v=(j+(aa==1?.5f:rng.NextSingle()))/h;
     float phi=(2*u-1)*PI,theta=v*(PI/2);
     var ray=new V(Sin(phi)*Cos(theta),Sin(theta),Cos(phi)*Cos(theta));
     result+=Trace(ray,rng.NextSingle());
    }
    result/=aa;int k=(j*w+i)*3;
    rgb[k]=B(result.X);rgb[k+1]=B(result.Y);rgb[k+2]=B(result.Z);
   }
  });
  File.WriteAllBytes("Output/Front.rgb",rgb);
 }
 static void Moon(){
  const int n=512;
  float[] h=new float[n*n],tone=new float[n*n];
  var rnd=new Random(835);
  for(int j=0;j<n;j++)for(int i=0;i<n;i++){
   float x=2*(i+.5f)/n-1,y=2*(j+.5f)/n-1;
   var p=new V(x,y,Sqrt(Max(0,1-x*x-y*y)));
   float fault=Fr(p*3.25f,7,.57f);
   float basalt=S(-.1f,.13f,fault+Fr(p*7,4)*.31f+.12f);
   float dust=Fr(p*23,5,.63f);
   tone[j*n+i]=.402f+.302f*basalt+.148f*dust+.116f*Fr(p*10,5);
   h[j*n+i]=dust*.64f+basalt*1.24f;
   float ax=x-.27f,ay=y+.36f;
   float a=Atan2(ax,ay),r=Sqrt(ax*ax+ay*ay);
   float ray=Fr(new V(39*Sin(a),39*Cos(a),r*.79f),4);
   tone[j*n+i]+=.325f*(S(-.085f,.61f,ray)+.26f)*Exp(-r*2.55f);
  }
  for(int k=0;k<3210;k++){
   float u=rnd.NextSingle(),r=k==0?16:1+37*Pow(u,18);
   float cx=k==0?.635f*n:rnd.NextSingle()*n,cy=k==0?.32f*n:rnd.NextSingle()*n;
   if(k>0&&r>5&&Abs(cx-.635f*n)<39&&Abs(cy-.32f*n)<40)continue;
   float strength=k==0?1:rnd.NextSingle()*.71f;
   for(int j=MaxI(0,(int)(cy-r*1.7f));j<n&&j<cy+r*1.7f;j++)
   for(int i=MaxI(0,(int)(cx-r*1.7f));i<n&&i<cx+r*1.7f;i++){
    float d=Sqrt((i-cx)*(i-cx)+(j-cy)*(j-cy))/r;
    float lip=Exp(-62*(d-1)*(d-1));
    h[j*n+i]+=strength*Sqrt(r)*(lip*.92f-S(.98f,.67f,d)+.32f*S(.32f,0,d));
    tone[j*n+i]+=strength*(lip*.219f+.10f*S(1.42f,1,d));
   }
  }
  var rgb=new byte[n*n*3];
  for(int i=0;i<n*n;i++){
   rgb[3*i]=B(tone[i]);
   rgb[3*i+1]=B(.5f+.27f*(h[(i+n*n-1)%(n*n)]-h[(i+1)%(n*n)]));
   rgb[3*i+2]=B(.5f+.27f*(h[(i+n*n-n)%(n*n)]-h[(i+n)%(n*n)]));
  }
  File.WriteAllBytes("Output/Chalk.rgb",rgb);
  static int MaxI(int a,int b)=>Math.Max(a,b);
 }
 static void Main(string[] args){
  var rng=new Random(5129);
  for(int i=0;i<lattice.Length;i++)lattice[i]=2*rng.NextSingle()-1;
  var t=System.Diagnostics.Stopwatch.StartNew();
  Moon();
  Sky(int.Parse(args[0]),int.Parse(args[1]));
  Console.WriteLine(t.Elapsed);
 }
}
