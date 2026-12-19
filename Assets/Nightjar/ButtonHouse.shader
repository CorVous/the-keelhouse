Shader "Nightjar/Button House" {
 Properties{
  _MainTex("Material",2D)="white"{}
  _Contact("Oak contact",2D)="black"{}
  _ScreenMap("Workshop sunlight",2D)="black"{}
  _Origin("Pier",Vector)=(0,0,0,0)
  _Craft("Scale Gain Polish Kind",Vector)=(1,1,0,0)
 }
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Pass{
   Tags{"LightMode"="ForwardBase"}
   Cull Off
   CGPROGRAM
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.5
   #pragma multi_compile_instancing
   sampler2D _Contact,_MainTex,_ScreenMap;
   float4 _Origin,_Craft;
   struct A{float4 v:POSITION;float3 n:NORMAL;half4 c:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct B{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   B vert(A a){
    UNITY_SETUP_INSTANCE_ID(a);B b;UNITY_INITIALIZE_OUTPUT(B,b);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(b);
    b.clip=UnityObjectToClipPos(a.v);b.p=mul(unity_ObjectToWorld,a.v).xyz;b.n=UnityObjectToWorldNormal(a.n);b.c=a.c;b.uv=a.uv;
    #ifndef UNITY_COLORSPACE_GAMMA
    b.c.rgb=GammaToLinearSpace(b.c.rgb);
    #endif
    return b;
   }
   float litAt(float2 uv,float y){
    float top=tex2Dlod(_ScreenMap,float4(uv,0,0)).r*8-2;
    return 1-smoothstep(.014,.036,top-y);
   }
   float shade(float3 p){
    float2 uv=(p.xz-p.y*float2(1.48,.41)+float2(8,-1.5))/float2(15,11);
    if(any(uv<0)||any(uv>1)||p.y< -1.65)return 1;
    float2 px=float2(2048,1536),a=uv*px-.5,t=frac(a),b=(floor(a)+.5)/px,d=1/px;
    return lerp(lerp(litAt(b,p.y),litAt(b+float2(d.x,0),p.y),t.x),lerp(litAt(b+float2(0,d.y),p.y),litAt(b+d,p.y),t.x),t.y);
   }
   half4 frag(B i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p-_Origin.xyz,ray=_WorldSpaceCameraPos-i.p;
    float dist=length(ray);float3 v=ray/max(.00001,dist);
    float3 n=normalize(i.n);if(dot(v,n)<0)n=-n;
    float3 l=YardBeam(normalize(float3(1.48,1,.41))),h=normalize(v+l);
    float3 a=abs(n);float2 uv=(a.y>max(a.x,a.z)?p.xz:a.x>a.z?p.zy:p.xy)/_Craft.x;
    float kind=_Craft.w;
    if(kind==1)uv=i.uv;
    float g=clamp(dot(tex2D(_MainTex,uv).rgb,float3(.3,.59,.11))*_Craft.y,.17,2.1);
    float3 base=i.c.rgb*lerp(1,g,.72);
    float nl=saturate(dot(n,l)),light=shade(p);
    float rim=pow(1-saturate(dot(n,v)),4);
    float3 amb=lerp(float3(.19,.175,.132),float3(.38,.54,.68),.54+.46*n.y);
    amb+=float3(.22,.12,.05)*saturate(-n.x)+float3(.05,.13,.16)*abs(n.z);
    float3 beam=float3(3.7,2.28,1.37)*light;
    float3 col=base*(amb+beam*nl);
    col+=_Craft.z*(rim*float3(.43,.59,.61)+beam*pow(saturate(dot(n,h)),56));
    if(kind==1){
     float2 floorUV=float2(p.x/11+.5,(p.z-4.32)*.6875/7.45);
     float2 topUV=float2(p.x/4+.5,.6875+(p.z-5.01)*.3125/1.24);
     float floorMask=tex2D(_Contact,floorUV).r;
     float topMask=tex2D(_Contact,topUV).r;
     float contact=abs(p.y)<.002?floorMask:abs(p.y-.936)<.0015?topMask:0;
     col*=1-.84*contact*saturate(n.y);
     col*=.91+.09*saturate(p.y*3.7);
    }
    if(kind==2){
     float pat=smoothstep(.8,1.65,g);
     float3 ref=reflect(-v,n);
     float roll=pow(saturate(.5+.5*cos(ref.x*8+ref.y*5)),5);
     col+=pat*float3(.16,.078,.032)+(.09+.43*roll)*base*float3(1.4,1,.72);
     col+=float3(.12,.15,.18)*roll*saturate(ref.y+.48);
     col*=.72+.28*saturate(p.y*5);
     col+=base*pow(saturate(reflect(-v,n).y),4)*.58;
    }
    if(kind==3){
     float2 st=i.uv;
     float r=length(st*float2(1.07,.91)+float2(0,.107));
     float growth=r*260+sin(st.x*114)*.49+sin(st.y*71)*.77;
     float th=dot(n,v);
     float3 sky=reflect(-v,n);
     float wave=sin(growth)*.33+sin(growth*.28)*.84+sin(st.x*32+st.y*19)*.72;
     float3 irid=.54+.44*cos(12*th+wave+sky.x*2+float3(.25,2.3,4.38));
     float3 tint=lerp(float3(1,.81,.64),irid,.58);
     float film=.47+.82*smoothstep(-.72,.51,sky.y)+.65*saturate(sin(sky.z*9+wave*.31));
     col=tint*(film*.87+.32*light+.44*rim)*(.8+.2*g)*i.c.rgb;
     col+=float3(1,.86,.68)*pow(saturate(dot(sky,l)),39)*2.6;
    }
    if(kind==4)col+=base*(.29+.78*abs(dot(n,l)))*float3(1,.72,.42);
    if(dist<34)col+=YardLocal(min(1.5,LightVolumeAdditiveSH_L0(i.p,n*.018,n,2))*(base+.052)*saturate(1-dist/34));
    col=col/(1+.58*col);
    col=lerp(col,float3(.267,.457,.488),1-exp(-dist*.00161));
    col=YardLit(col);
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
