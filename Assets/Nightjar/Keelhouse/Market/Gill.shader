Shader "Nightjar/Low market" {
 Properties {
 _MainTex ("Surface",2D)="white"{}
 _Feet ("Deck contacts",2D)="black"{}
 _Grade ("Size Gain Reflection Kind",Vector)=(1,1,0,0)
 _Advance ("Roll",Float)=0
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 4.5
 #pragma multi_compile_instancing
 sampler2D _MainTex,_Feet;float4 _Grade;float _Advance;
 struct A{float4 v:POSITION;float3 n:NORMAL;half4 c:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct B{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 q:TEXCOORD1;half3 n:TEXCOORD2;float2 uv:TEXCOORD3;half4 c:COLOR;half3 localN:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
 B vert(A a){
  UNITY_SETUP_INSTANCE_ID(a);B b;UNITY_INITIALIZE_OUTPUT(B,b);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(b);
  b.p=mul(unity_ObjectToWorld,a.v).xyz;b.clip=UnityObjectToClipPos(a.v);
  b.localN=a.n;b.n=UnityObjectToWorldNormal(a.n);b.q=a.v.xyz;b.c=a.c;b.uv=a.uv;
  #ifndef UNITY_COLORSPACE_GAMMA
  b.c.rgb=GammaToLinearSpace(b.c.rgb);
  #endif
  return b;
 }
 float Fan(float2 st,float seed){
  float2 uv=float2((st.x-.5)*2.06,(st.y-.153)*1.14);
  float r=length(uv),a=atan2(uv.x,uv.y)+.04*sin(seed*3+r*4);
  float rad=.802+.045*sin(8*a+seed)+.048*sin(4*a+seed*2)+.019*sin(19*a+seed);
  float dw=max(fwidth(r),.003);
  float theta=a*(52+seed*6)+sin(16*r+seed+a*6)*.48;
  float ribs=smoothstep(-.23,.4,sin(theta))*(1-smoothstep(1.2,3.1,fwidth(theta)))+.28;
  float rim=1-smoothstep(.011,.011+dw,abs(r-rad+.022));
  return saturate((ribs*.77+.21*sin(141*r+3*sin(theta)))*
    smoothstep(.012,.063,r)*smoothstep(.0,.056,rad-r)+rim)*(1-smoothstep(1.17,1.24,abs(a)));
 }
 float3 Aureole(float3 d,float3 n,float3 v,float shine){
   float len=dot(d,d)+.001;float3 l=d*rsqrt(len);
   float spec=pow(saturate(dot(normalize(v+l),n)),37);
   return float3(1,.465,.134)*(.17+saturate(dot(n,l))+.91*spec*shine)/(1+1.12*len);
 }
 half4 frag(B i):SV_Target {
  UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
  float3 p=i.p-float3(-48,46,-685),eye=_WorldSpaceCameraPos-i.p;
  float dist=length(eye);float3 v=eye/max(dist,.0001);
  float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
  float3 weights=pow(abs(i.localN),5);weights/=max(.0001,weights.x+weights.y+weights.z);
  float3 q=i.q/_Grade.x;
  float3 albedo=tex2D(_MainTex,q.zy).rgb*weights.x+tex2D(_MainTex,q.xz).rgb*weights.y+tex2D(_MainTex,q.xy).rgb*weights.z;
  float g=clamp(dot(albedo,float3(.3,.57,.13))*_Grade.y,.29,1.96);
  float kind=_Grade.w,metal=_Grade.z;
  float3 c=i.c.rgb*lerp(1,g,.71);
  float3 emit=0;
  if(kind==0||kind==2){
    float fleck=smoothstep(1.45,1.76,g);
    c=lerp(c,float3(.48,.245,.077),fleck*.37);
  }
  if(kind==3){
    // Growth rings graduate from oyster blue through rust and chalk. Thin ridges thicken as the fan opens.
    float t=i.uv.y;float a=i.uv.x;
    float wave=.012*sin(a*49+t*13)+.009*sin(a*114+sin(t*21))+.011*(g-1);
    float r=abs(t)+wave;
    float band=.5+.5*cos(44*r+.53*sin(r*28+a*6));
    c=lerp(float3(.013,.051,.081),float3(.057,.267,.277),band);
    c=lerp(c,float3(.67,.203,.048),smoothstep(.6,.72,sin(26*r+1.35)));
    c=lerp(c,float3(.98,.75,.42),smoothstep(.69,.826,sin(42*r-.65))*.81);
    c=lerp(c,float3(1,.824,.574),smoothstep(.93,.984,r));
    c*=.45+.45*g+.16*sin(r*164);
    if(t<0){
      float ribs=sin(a*302+.44*sin(r*10+a*9));
      float folds=.56+.36*cos(a*151.5)+.14*ribs;
      c=float3(.985,.528,.175)*(.57+.26*g+.21*ribs);
      emit=float3(1,.382,.078)*(.19+.76*folds+.12*g)*smoothstep(.03,.29,r)*(1-smoothstep(.86,1.03,r));
    }
  }
  if(kind==4||kind==5){
    float2 uv=i.uv;float seed=floor(uv.x);
    if(kind==5){uv.y-= _Advance;seed=2;}
    uv=frac(uv);
    float mask=Fan(uv,seed);
    float trim=(1-smoothstep(.006,.011,abs(abs(uv.x-.5)-.443)))*step(.12,uv.y)*step(uv.y,.91);
    c=lerp(float3(.019,.046,.129),float3(.995,.85,.613),saturate(mask+trim))*(.44+.6*g);
  }
  if(kind==6)c*=clamp(.76+(g-.65)*1.05,.42,1.41);
  float dock=1-smoothstep(9,17,abs(p.x));
  float3 light=lerp(float3(.212,.329,.435),float3(.486,.71,.826),.5+.5*n.y);
  light+=float3(.67,.82,.95)*saturate(dot(n,normalize(float3(1,.4,.3))))*.64;
  float falloff=saturate(1-abs(p.z)*.037)*dock;
  light*=1-.52*falloff;
  float3 l=0;
  if(abs(p.z)<29&&abs(p.x)<19){
    l+=Aureole(float3(-.34,2.38,-6.0)-p,n,v,metal)*6.4;
    l+=Aureole(float3(.39,2.65,-1.5)-p,n,v,metal)*6;
    l+=Aureole(float3(-.47,2.83,3.92)-p,n,v,metal)*6.4;
    l+=Aureole(float3(.83,2.48,10.9)-p,n,v,metal)*7;
    l+=Aureole(float3(2.98,1.12,-4.4)-p,n,v,metal)*2.35;
    l+=Aureole(float3(1.35,1.15,-.25)-p,n,v,metal)*2.35;
    if(kind==1&&abs(p.y)<.047){
      float ao=tex2D(_Feet,p.xz/48+.5).r;
      light*=1-.71*ao;l*=1-.79*ao;
    }
    if(kind==3)l*=.48;
  }
  l+=Aureole(float3(-62,2.28,2)-p,n,v,metal)*8;
  float3 h=normalize(v+normalize(float3(.7,.8,.36)));
  float glint=pow(saturate(dot(n,h)),41);
  float3 col=c*(light+l)+emit+metal*(l*.081+glint*.64+pow(1-saturate(dot(n,v)),4)*float3(.24,.32,.47));
  if(dist<30)col+=YardLocal(min(2,LightVolumeAdditiveSH_L0(i.p,n*.022,n,2))*(c+.07)*saturate(1-dist/30));
  if(i.c.a<.1)col=YardLocal(i.c.rgb*5);
  col=col/(1+.51*col);
  col=lerp(col,float3(.267,.457,.488),1-exp(-dist*.00192));
  col=YardLit(BasinSightline(col,i.p));
  #ifdef UNITY_COLORSPACE_GAMMA
  col=LinearToGammaSpace(col);
  #endif
  return half4(col,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack Off
}
