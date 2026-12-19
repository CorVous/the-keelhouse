Shader "Nightjar/Swifts" {
 Properties{
  _Boughs("Courtyard sun",2D)="black"{}
  _Oak("Salt oak",2D)="white"{}
  _MainTex("Surface",2D)="white"{}
  _Material("Clay, bedding and fittings",Float)=0
  _Dyed("Source pigmentation",Float)=0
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
   sampler2D _MainTex,_Boughs,_Oak;
   float SunAccess(float2 uv,float h){
    float depth=tex2Dlod(_Boughs,float4(uv,0,0)).r*32.-4.;
    return 1.-smoothstep(.024,.085,depth-h);
   }
   float _Material,_Dyed;
   struct A{float4 v:POSITION;float3 n:NORMAL;half4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct B{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float3 local:TEXCOORD2;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   B vert(A a){
    UNITY_SETUP_INSTANCE_ID(a);B b;UNITY_INITIALIZE_OUTPUT(B,b);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(b);
    b.clip=UnityObjectToClipPos(a.v);b.p=mul(unity_ObjectToWorld,a.v).xyz;b.n=UnityObjectToWorldNormal(a.n);b.c=a.c;
    b.local=b.p-float3(230,348.41824,-808);
    b.c.rgb=GammaToLinearSpace(b.c.rgb);
    return b;
   }
   half4 frag(B i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 v=_WorldSpaceCameraPos-i.p;float dist=max(.0001,length(v));v/=dist;
    float3 n=normalize(i.n);if(dot(v,n)<0)n=-n;
    float3 p=i.local,l=normalize(float3(-.54,1,-.68));
    float k=_Material;
    float scale=k==0?2.5:k==1?1:k==2?.35:k==6?.5:k==7?.8:1;
    float3 w=pow(abs(n),5);w/=max(dot(w,1.),.0001);
    float3 q=p/scale;
    float3 t=tex2D(_MainTex,q.zy).rgb*w.x+tex2D(_MainTex,q.xz).rgb*w.y+tex2D(_MainTex,q.xy).rgb*w.z;
    float3 albedo=i.c.rgb;
    float val=dot(t,float3(.33,.56,.11));
    float gain=k==1||k==5?9:k==4?3.1:k==6||k==7?2.34:2.57;
    if(_Dyed>.5)gain=k==6?15:k==4?4.2:k==7?2.64:k==1?6.8:k==5?3.2:gain;
    albedo*=lerp(1.,clamp(gain*val,.3,1.76),.8);
    if(_Dyed>.5&&((k==4&&i.c.g<.34)||k==5||k==6||(k==7&&i.c.r>.48&&i.c.b<.13)))albedo=lerp(albedo,t,.73);
    if(k==0){
        float2 board=(abs(n.y)>.51?p.xz:abs(n.x)>.51?p.zy:p.xy);
        float plank=board.y*4.12;
        float2 oakuv=board*float2(.376,.52);
        float shade=frac(floor(plank)*.71114);
        float3 oak=tex2Dgrad(_Oak,oakuv+shade,ddx(oakuv),ddy(oakuv)).rgb;
        float joint=1-smoothstep(.003,.027+fwidth(plank),min(frac(plank),1-frac(plank)));
        albedo=i.c.rgb*(.22+oak*1.76)*(.87+.26*shade);
        albedo*=1.-.57*joint*(1-smoothstep(.036,.41,fwidth(plank)));
    }
    float metal=k==1||k==2||k==5?1.:0.;
    float glaze=k==4?smoothstep(.33,.61,i.c.g):0;
    float luminous=max(glaze,metal);
    float x=p.x+4.3;
    float3 bed=float3(x-4.2*clamp(round(x/4.2),-1.,1.)-.13,p.y-3.8*step(3.78,p.y),p.z);
    float nest=(1-smoothstep(5.92,6.55,abs(x)))*smoothstep(1.44,3.7,p.z)*(1-smoothstep(7,8,p.z))*step(p.y,7.61);
    float tea=smoothstep(1.5,2.4,p.x)*(1-smoothstep(8.74,9.76,p.x))*smoothstep(-.14,2.46,p.z)*(1-smoothstep(7.21,8.34,p.z))*step(p.y,4.1);
    float awning=saturate(tea+nest+.47*(1-smoothstep(2.87,3.93,p.y))*smoothstep(-1.42,1.35,p.z)*(1-smoothstep(5.59,6.45,abs(x))));
    float2 sunUV=(p.xz+float2(.54,.68)*p.y+float2(21.,4.))/float2(45.,28.);
    float2 px=float2(2048.,1280.),uv=sunUV*px-.5,st=frac(uv),b=(floor(uv)+.5)/px,d=1./px;
    float shadow=lerp(lerp(SunAccess(b,p.y),SunAccess(b+float2(d.x,0),p.y),st.x),
                       lerp(SunAccess(b+float2(0,d.y),p.y),SunAccess(b+d,p.y),st.x),st.y);
    if(p.y< -3 || any(sunUV<0.)||any(sunUV>1.))shadow=.28;
    float exposure=(1-.73*awning)*shadow;
    float floorAO=1-.45*(1-smoothstep(.016,.47,abs(bed.y)))*(1-abs(n.y));
    float3 env=lerp(float3(.18,.159,.172),float3(.49,.63,.73),.5+.5*n.y);
    float3 lamplight=0;
    float3 lamp=float3(-1.19,2.26,4.22)-bed;
    float3 stove=float3(7.57,1.16,2.13)-p;
    float3 lantern=float3(5.15,2.73,4.71)-p;
    float local=nest*3.2/(.44+dot(lamp,lamp))+5.8/(.6+dot(stove,stove))+7.8/(.68+dot(lantern,lantern));
    lamplight=float3(.8,.43,.183)*local;
    float3 light=env*(.38+.62*exposure)+exposure*float3(1.93,1.54,1.15)*saturate(dot(n,l))+lamplight;
    float rim=pow(1-saturate(dot(n,v)),4);
    float spec=pow(saturate(dot(n,normalize(l+v))),42);
    float3 refl=reflect(-v,n);
    float3 c=albedo*light*floorAO;
    c+=luminous*(env*(.09+.53*rim+.18*pow(saturate(refl.y),4))+light*spec*.58);
    if(dist<46)c+=YardLocal(min(1.6,LightVolumeAdditiveSH_L0(i.p,n*.026,n,2))*(albedo+.04)*saturate(1-dist/46));
    if(i.c.a<.12)c=YardLocal(i.c.rgb*4);
    c=c/(1+.42*c);
    c=lerp(c,float3(.40,.57,.67),1-exp(-dist*.00051));
    c=YardLit(c);
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return half4(c,1);
   }
   ENDCG
  }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack Off
}
