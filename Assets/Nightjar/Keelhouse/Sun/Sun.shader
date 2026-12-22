Shader "Nightjar/Borrowed daylight" {
 Properties {
  _MainTex("Grain",2D)="white"{}
  _Boughs("Light through the canopy",2D)="black"{}
  _Lime("Length Gain Lustre Material",Vector)=(1,1,0,0)
 }
 SubShader {
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Pass {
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
   sampler2D _MainTex, _Boughs;
   float4 _Lime;
   struct A {float4 v:POSITION;float3 n:NORMAL;half4 c:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct B {float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   B vert(A a){
    UNITY_SETUP_INSTANCE_ID(a);B b;UNITY_INITIALIZE_OUTPUT(B,b);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(b);
    b.clip=UnityObjectToClipPos(a.v);b.p=mul(unity_ObjectToWorld,a.v).xyz;b.n=UnityObjectToWorldNormal(a.n);b.c=a.c;b.uv=a.uv;
    #ifndef UNITY_COLORSPACE_GAMMA
    b.c.rgb=GammaToLinearSpace(b.c.rgb);
    #endif
    return b;
   }
   float2 jitter(float2 v){
     float3 k=frac(v.xyx*float3(.1211,.1136,.1573));k+=dot(k,k.yzx+33.33);return frac((k.xx+k.yz)*k.zy);
   }
   float3 Mirror(float2 uv,float3 v,float3 n,float g){
     float2 cell=floor(uv),p=frac(uv);
     float a=8,b=8;float2 id=0;
     [unroll]for(int i=-1;i<=1;i++)[unroll]for(int j=-1;j<=1;j++){
      float2 k=float2(i,j), r=jitter(cell+k);
      float2 delta=k+.13+.74*r-p;
      float d=dot(delta,delta);
      if(d<a){b=a;a=d;id=r;}else b=min(b,d);
     }
     float3 m=normalize(n+float3(id.x-.5,id.y-.5,id.y*id.x-.25)*.232);
     float3 sky=reflect(-v,m);
     float t=dot(m,v);
     float phase=t*16+id.y*1.7+.53*sin(uv.y*.91+id.x)+.65*sin(uv.x*.49-uv.y*.23);
     float3 colour=.59+.44*cos(phase+float3(-.8,1.4,3.3));
     float soft=.11+.77*smoothstep(-.59,.76,sky.y);
     float band=pow(saturate(.53+.47*sin(sky.x*10+sky.y*8+uv.y*.13)),3);
     float3 glaze=lerp(colour,float3(.97,.84,.63),.264)*(.322+soft+band*.69)*(.708+.43*g);
     glaze+=float3(1,.89,.71)*pow(saturate(dot(normalize(float3(.47,.77,.42)),sky)),58)*5;
     float dw=min(.17,length(fwidth(uv))*.51);
     return lerp(float3(.53,.29,.156),glaze,smoothstep(.012,.033+dw,b-a));
   }
   float Sampling(float2 st,float h){
     float f=tex2Dlod(_Boughs,float4(st,0,0)).r*24-12;
     return 1-smoothstep(.047,.14,f-h);
   }
   float Shadow(float3 p){
     float2 uv=(p.xz-p.y*float2(.72,.21)+float2(15,39))/float2(54,78);
     if(any(uv<.001)||any(uv>.999)||p.y>11||p.y< -11)return 1;
     float2 size=float2(1536,2048);
     float2 q=uv*size-.5, t=frac(q);
     float2 a=(floor(q)+.5)/size;
     float2 d=1/size;
     return lerp(lerp(Sampling(a,p.y),Sampling(a+float2(d.x,0),p.y),t.x),
       lerp(Sampling(a+float2(0,d.y),p.y),Sampling(a+d,p.y),t.x),t.y);
   }
   half4 frag(B i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p-float3(-292,68.588,-1110),ray=_WorldSpaceCameraPos-i.p;
    float dist=length(ray);float3 v=ray/max(.00001,dist);
    float3 n=normalize(i.n);
    if(dot(v,n)<0)n=-n;
    float3 l=YardBeam(normalize(float3(.72,1,.21))),h=normalize(v+l);
    float3 wt=pow(abs(n),4);wt/=max(.0001,wt.x+wt.y+wt.z);
    float3 u=p/_Lime.x;
    float3 map=tex2D(_MainTex,u.xz).rgb*wt.y+tex2D(_MainTex,u.xy).rgb*wt.z+tex2D(_MainTex,u.zy).rgb*wt.x;
    float g=clamp(dot(map,float3(.3,.59,.11))*_Lime.y,.12,2.25);
    float kind=_Lime.w;
    float3 c=i.c.rgb*lerp(1,g,.78),s=0;
    if(kind==0){
      float wear=1-smoothstep(.23,.58,g+.1*sin(3*p.y+p.z*.8));
      c=lerp(c,float3(.38,.184,.083)*(.37+.69*g),wear*.83);
    }
    if(kind==3){
      float2 q=p.xz*float2(1.93,2.88);
      float2 fp=fwidth(q);
      float fade=smoothstep(.044,.29,max(fp.x,fp.y));
      q.x+=.5*fmod(abs(floor(q.y)),2);
      float2 ij=floor(q);
      float2 d=abs(frac(q)-.5);
      float2 v2=jitter(ij);
      float seam=smoothstep(.449,.494,max(d.x,d.y)+.006*sin(p.z*78)+.011*g);
      float old=saturate(.5+.23*cos(p.z*2.2+p.x*.2)+.11*sin(p.x*8.1)+.32*v2.x);
      float3 colour=lerp(float3(.18,.112,.076),i.c.rgb*(.43+.58*v2.y+.18*g),old);
      c=lerp(lerp(colour,float3(.064,.037,.031),seam*.82),i.c.rgb*.592,fade);
      c*=.89+.16*cos(p.x*.8+p.z*.94)+.051*sin(4*p.x-3*p.z);
    }
    if(kind==4){
      float2 q=i.uv;
      float vein=(1-smoothstep(.024,.06,abs(q.x)))*smoothstep(.02,.085,q.y);
      float r=q.y-.23*abs(q.x);
      c*=.63+.41*q.y+.16*g+.16*pow(saturate(cos(r*47)),12);
      c+=vein*float3(.086,.097,.012);
    }
    if(kind==7){
      float2 q=frac(i.uv);
      float2 a=abs(q-.5);
      float border=step(.445,max(a.x,a.y));
      float petals=1-smoothstep(.042,.063,abs(length(a-.21)-.164));
      float ring=1-smoothstep(.017,.034,abs(length(a)-.171));
      c=lerp(float3(.01,.064,.224),float3(.93,.852,.598),saturate(border+petals+ring))*(.55+.5*g);
      if(length(a)<.087)c=float3(.86,.44,.063);
    }
    float nl=dot(n,l),sky=.53+.47*n.y;
    float contact=Shadow(p);
    float3 amb=lerp(float3(.231,.172,.146),float3(.23,.344,.487),sky);
    float rim=pow(1-saturate(dot(v,n)),4);
    float spread=.84+.16*sin(p.z*.37+sin(p.x*.64));
    float3 direct=float3(2.96,2.11,1.33)*contact*spread;
    if(kind==4){
      amb*=.72;
      s+=i.c.rgb*(.17+contact*1.25)*saturate(-nl+.16)*float3(1.72,1.46,.35);
    }
    float3 col=c*(amb+direct*saturate(nl)+float3(.14,.085,.046)*saturate(n.x)) +s;
    col+=_Lime.z*(rim*float3(.32,.49,.58)+direct*pow(saturate(dot(n,h)),kind==4?23:39));
    if(kind==5)col+=float3(.24,.11,.003)*smoothstep(.41,.78,i.c.r);
    if(kind==6)col=Mirror(i.uv,v,n,g);
    if(dist<34)col+=YardLocal(min(1.7,LightVolumeAdditiveSH_L0(i.p,n*.018,n,2))*(c+.052)*saturate(1-dist/34));
    if(i.c.a<.1)col=YardLocal(i.c.rgb*3);
    col=col/(1+.606*col);
    col=lerp(col,float3(.267,.457,.488),1-exp(-dist*.00161));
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
