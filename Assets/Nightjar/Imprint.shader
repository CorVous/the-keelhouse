Shader "Nightjar/Lockwater letterpress" {
 Properties {
  _Print("House stamps",2D)="white"{}
  _Page("Account paper",2D)="white"{}
  _Linen("Linen",2D)="white"{}
  _Timber("Pine",2D)="white"{}
  _Brass("Seal",2D)="white"{}
  _Salt("Salt",2D)="black"{}
  [Toggle] _Filled("Returned sheet contains handwriting",Float)=0
 }
 SubShader {
  Tags{"RenderType"="Opaque"}
  CGINCLUDE
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
   #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
   sampler2D _Print,_Page,_Linen,_Timber,_Brass,_Salt;
   float _Filled;
   struct In {float4 pos:POSITION;float4 col:COLOR;float3 n:NORMAL;float4 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct V {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 uv:TEXCOORD2;half4 col:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   V vert(In a){
    UNITY_SETUP_INSTANCE_ID(a);V o;UNITY_INITIALIZE_OUTPUT(V,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.pos).xyz;o.n=UnityObjectToWorldNormal(a.n);o.uv=a.uv;
    o.pos=UnityWorldToClipPos(o.p);o.col=half4(GammaToLinearSpace(a.col.rgb),a.col.a);return o;
   }
 ENDCG
 Pass {
   Tags{"LightMode"="ForwardBase"}
   Cull Off
   CGPROGRAM
   #pragma target 4.5
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   half4 frag(V i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float type=round(i.col.a*255);
    float3 view=_WorldSpaceCameraPos-i.p;
    float distance=max(length(view),.0001);view/=distance;
    float3 n=normalize(i.n); n*=dot(n,view)<0?-1:1;
    float2 p=abs(n.y)>.66?i.p.xz:abs(n.x)>.66?i.p.zy:i.p.xy;
    float3 a=i.col.rgb;
    float gloss=.0;
    if(type==9){
        // Textile labels have their own UVs, mirrored on the back of the large cloth only.
        float2 t=i.uv.xy;
        float ink=tex2D(_Salt,t*9.4).r;
        float weave=tex2D(_Linen,float2(6.6,3.31)*t).r;
        a=tex2D(_Print,t).rgb*clamp(.768+weave*.81+ink*.53,.73,1.31);
        float2 edge=abs(i.uv.zw-.5);
        float hem=1-smoothstep(.002,.009,abs(edge.x-.461));
        float phase=frac(i.uv.w*58);
        float stitch=hem*smoothstep(.21,.32,phase)*(1-smoothstep(.74,.88,phase));
        a=lerp(a,float3(.84,.587,.266),.72*stitch*saturate(1-distance*.114));
        a*=.82+.19*smoothstep(0,.22,1-i.uv.w);
    }else if(type==10){
        a=tex2D(_Page,i.uv.xy).rgb*(.851+.29*tex2D(_Linen,i.uv.xy*1.27).r);
    }else if(type==11){
        clip(.5-_Filled);
    }else if(type==1){
        a*=clamp(tex2D(_Timber,p*float2(.61,1.19)).rgb*2.62,.48,1.45);
    }else if(type==2){
        a*=.6+tex2D(_Brass,p*1.18).g*2.61;gloss=.51;
    }else if(type==7){
        a*=.67+.95*tex2D(_Linen,p*1.14).r;
    }else if(type==4)gloss=.38;
    float3 lightDir=YardBeam(normalize(float3(.48,.86,-.31)));
    float3 illumination=float3(.42,.48,.53)*(.92+.18*n.y);
    illumination+=float3(.63,.502,.34)*saturate(dot(n,lightDir));
    illumination+=float3(.32,.216,.128)*saturate(dot(n,-lightDir));
    if(distance<28)illumination+=YardLocal(min(.55,LightVolumeAdditiveSH_L0(i.p,n*.015,n,2))*(1-distance/28));
    float3 col=a*illumination+gloss*pow(saturate(dot(n,normalize(view+lightDir))),29);
    col=lerp(col,float3(.27,.34,.396),1-exp(-distance*.00059));
    col=YardLit(BasinSightline(col,i.p));
    #ifdef UNITY_COLORSPACE_GAMMA
    col=LinearToGammaSpace(col);
    #endif
    return half4(col,1);
   }
   ENDCG
  }
 Pass {
  Name "ShadowCaster"
  Tags { "LightMode"="ShadowCaster" }
  Cull Off ZWrite On ZTest LEqual
  CGPROGRAM
  #pragma target 4.5
  #pragma vertex vert
  #pragma fragment depthFrag
  #pragma multi_compile_instancing
  float4 depthFrag(V i):SV_Target {
   UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
   if(round(i.col.a*255)==11) clip(.5-_Filled);
   return 0;
  }
  ENDCG
 }
 }
}
