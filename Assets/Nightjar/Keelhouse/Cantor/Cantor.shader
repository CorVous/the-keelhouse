Shader "Nightjar/Reed and wire" {
 Properties {
  [NoScaleOffset] _Roll ("Score",2D)="black"{}
  [HideInInspector] _Measure ("Performance",Float)=0
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" }
  Pass {
   Tags { "LightMode"="ForwardBase" }
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.5
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   sampler2D _Roll;
   float _Measure;
   struct inputData {float4 p:POSITION;float3 n:NORMAL;half4 c:COLOR;float4 travel:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct varyings {float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float3 v:TEXCOORD2;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   varyings vert(inputData a){
    UNITY_SETUP_INSTANCE_ID(a);
    varyings o;UNITY_INITIALIZE_OUTPUT(varyings,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=a.p.xyz;
    if(a.travel.w>=0){
     int k=(int)a.travel.w;
     float4 value=tex2Dlod(_Roll,float4(_Measure+.5/4096.0,((k>>2)+.5)/12.0,0,0));
     a.p.xyz+=a.travel.xyz*value[k&3];
    }
    o.clip=UnityObjectToClipPos(a.p);
    o.n=UnityObjectToWorldNormal(a.n);
    o.v=WorldSpaceViewDir(a.p);
    o.c=half4(GammaToLinearSpace(a.c.rgb),a.c.a);
    return o;
   }
   half4 frag(varyings i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 v=normalize(i.v);
    float3 n=normalize(i.n);
    n=dot(v,n)<0?-n:n;
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 r=reflect(-v,n);
    float fres=pow(1-saturate(dot(v,n)),3);
    float3 c=i.c.rgb;
    float metal=i.c.a;
    float3 sky=lerp(float3(.12,.084,.06),float3(.53,.76,1.03),smoothstep(-.12,.38,r.y));
    float highlight=pow(saturate(dot(sun,r)),46);
    float gloss=pow(saturate(dot(r,normalize(float3(.52,.67,.52)))),15);
    float3 l=lerp(float3(.35,.245,.18),float3(.72,.86,1),n.y*.5+.5);
    l+=float3(1.58,1.21,.85)*saturate(dot(n,sun));
    if(metal>.94){
     float phase=12*dot(n,v)+2.3*i.p.y+1.2*sin(4.2*i.p.x+5*i.p.z+i.p.y);
     c*=.99+.24*cos(phase+float3(0,2.094,4.189));
     metal=.37;
    }
    float3 finish=c*l+metal*sky*(.15+c)*(.41+fres*.61);
    finish+=(.032+metal*metal)*(.33+1.2*c)*(2.4*highlight+.55*gloss);
    return half4(YardLit(finish),1);
   }
   ENDCG
  }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
}
