from pathlib import Path
root=Path('Tools/Syzygy')
src=Path('Tools/Landfall/Air.cs').read_text()
out=root/'Output'
out.mkdir(exist_ok=True)
cpp=src[:src.index(' static void Moon()')]+''' static void Main(){
  const int n=512;
  var rgb=new byte[n*n*6];
  var r=new Random(7176);
  for(int b=0;b<lattice.Length;b++)lattice[b]=r.NextSingle()*2-1;
  for(int moon=0;moon<2;moon++){
   var albedo=new float[n*n];var h=new float[n*n];
   for(int j=0;j<n;j++)for(int i=0;i<n;i++){
    float x=2*(i+.5f)/n-1,y=2*(j+.5f)/n-1;
    var p=new V(x,y,Sqrt(Max(0,1-x*x-y*y)));
    int k=j*n+i;
    float grit=Fr(p*31,5,.59f),f=Fr(p*5,6,.52f);
    if(moon==0){
     float X=(x+.19f)*.96f,Y=y-.22f;
     float a=Atan2(X,Y);
     float d=Sqrt(X*X+Y*Y)+.065f*f+.022f*grit;
     float rays=Fr(new V(46*Sin(a),46*Cos(a),d*1.72f),5);
     float rim=Exp(-1280*(d-.48f)*(d-.48f));
     float basalt=S(.395f,.465f,d);
     float terraces=Sin(48*d+f*4)*Exp(-13*Abs(d-.494f));
     albedo[k]=.218f+.465f*basalt+.168f*rim+.126f*terraces+.21f*grit+.27f*f+.219f*rays*basalt;
     h[k]=1.1f*grit+.87f*f+1.1f*terraces+1.4f*rim+2.18f*basalt;
    }else{
     float frost=Fr(p*13,5);
     float groove=0,bank=0;
     for(int m=0;m<17;m++){
      float angle=m*2.41f;
      float cut=Dot(p,V.Normalize(new V(Sin(angle),Cos(angle),.37f*Sin(m*3.54f))))+.62f*Cos(m*4.255f);
      float d=Abs(cut+.042f*f+.018f*frost+.005f*grit+.063f*Sin(5*p.X+7*p.Y+m));
      float scale=1+m*.072f;
      groove=Max(groove,Exp(-85*d*scale));
      bank=Max(bank,Exp(-79*Abs(d*scale-.024f)));
     }
     h[k]=.31f*grit+.55f*f+.91f*bank-1.65f*groove;
     albedo[k]=.7f+.113f*grit+.25f*f+.16f*bank-.616f*groove+.08f*frost;
    }
   }
   if(moon==0)for(int c=0;c<1450;c++){
    float x=r.NextSingle()*n,y=r.NextSingle()*n,radius=1+17*Pow(r.NextSingle(),9);
    for(int j=Math.Max(0,(int)(y-radius*1.4f));j<Math.Min(n,y+radius*1.4f);j++)for(int i=Math.Max(0,(int)(x-radius*1.4f));i<Math.Min(n,x+radius*1.4f);i++){
     float d=Sqrt((x-i)*(x-i)+(y-j)*(y-j))/radius;
     float ring=Exp(-64*(d-1)*(d-1));
     h[j*n+i]+=.42f*Sqrt(radius)*(ring-S(.96f,.56f,d));albedo[j*n+i]+=.148f*ring;
    }
   }
   for(int i=0;i<n*n;i++){
    int k=(i/n*2*n+moon*n+i%n)*3;
    rgb[k]=B(albedo[i]);rgb[k+1]=B(.5f+.285f*(h[MaxInt(i-1)]-h[MaxInt(i+1)]));
    rgb[k+2]=B(.5f+.285f*(h[MaxInt(i-n)]-h[MaxInt(i+n)]));
   }
  }
  File.WriteAllBytes("Output/Companions.rgb",rgb);
  static int MaxInt(int i)=>Math.Clamp(i,0,n*n-1);
  static float Dot(V a,V b)=>V.Dot(a,b);
 }
}
'''
(out/'Phase.cs').write_text(cpp)
