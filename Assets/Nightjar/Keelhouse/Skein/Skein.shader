Shader "Nightjar/Skein" {
 Properties{
  _Stone ("Mossy concrete",2D)="white"{}
  _Salt ("Salt bloom",2D)="black"{}
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass {
   Tags { "LightMode"="ForwardBase" }
   Cull Off
   CGPROGRAM
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
   #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
   #pragma target 4.5
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   sampler2D _Stone, _Salt;
   struct V {float4 p:POSITION;float3 n:NORMAL;half4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct F {float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   F vert(V v){
    UNITY_SETUP_INSTANCE_ID(v);
    F o; UNITY_INITIALIZE_OUTPUT(F,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.clip=UnityObjectToClipPos(v.p);o.p=mul(unity_ObjectToWorld,v.p).xyz;
    o.n=UnityObjectToWorldNormal(v.n);o.c=v.c;o.c.rgb=GammaToLinearSpace(o.c.rgb);return o;
   }
   half4 frag(F i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p,ray=_WorldSpaceCameraPos-p;
    float d=length(ray);float3 v=ray/max(.001,d);
    float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
    float3 a=abs(n);
    float2 uv=a.y>max(a.x,a.z)?p.xz:(a.x>a.z?p.zy:p.xy);
    float2 q=p.xz+p.y*float2(.43,.17);
    float3 L=YardBeam(normalize(float3(-.43,1,-.17)));
    float nl=saturate(dot(n,L));float depth=max(0,-p.y-.6);
    float3 grain=tex2D(_Stone,uv*.476).rgb;
    float mottling=tex2D(_Salt,uv*.099+grain.r*.039).g;
    float sand=sin(q.y*19+q.x*4+8*sin(q.x*1.3+q.y*.24)+grain.g*6);
    float grit=.59+1.46*grain.g+.68*mottling+.08*sand;
    float2 drift=_Time.y*float2(.044,.074);
    float2 st=q*.36;
    float2 w=st+float2(.19,-.16)*sin(st.yx*3+drift*4)+drift;
    float2 ca=tex2D(_Salt,w).rg-tex2D(_Salt,st.yx*.71-drift*.53).gr;
    float hot=pow(saturate(1-abs(ca.x+ca.y*.71)*6.2),5);
    hot*=1-smoothstep(5,30,d);
    float glow=exp2(-.16*depth);
    float3 col=i.c.rgb*grit*(float3(.085,.23,.25)+glow*nl*(1+hot*1.56)*float3(1.73,2.34,2.28));
    col+=pow(saturate(i.c.r-i.c.b),2)*i.c.rgb*float3(2.67,2.83,1.53);
    float rim=pow(1-saturate(dot(v,n)),4);
    float3 pearl=.5+.5*cos(dot(v,n)*11+grain.r*7+float3(0,2.1,4.2));
    col+=rim*glow*(float3(.035,.145,.13)+pearl*.21)*saturate(i.c.r*4);
    if(d<35)col+=YardLocal(min(1.,LightVolumeAdditiveSH_L0(p,n*.024,n,2))*(col+.027)*saturate(1-d/35));
    col=col/(1+.6*col);
    col=BasinBedLight(col,d,p.y,glow,float3(.065,.032,.027));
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
 Fallback Off
}
