Shader "Nightjar/Open Lock Study"
{
 Properties
 {
  [NoScaleOffset] _SunHeights("Sun study",2D)="black"{}
  _Projection("Light projection",Vector)=(0,0,0,0)
 }
 SubShader
 {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass
  {
   Tags { "LightMode"="ForwardBase" }
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #pragma target 3.0
   #include "UnityCG.cginc"
   sampler2D _SunHeights;
   float4 _SunHeights_TexelSize;
   float4 _Projection;
   struct In {
     float4 vertex:POSITION;
     float3 normal:NORMAL;
     float4 color:COLOR;
     UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct Out {
     float4 vertex:SV_POSITION;
     float3 world:TEXCOORD0;
     float3 normal:TEXCOORD1;
     half3 tint:COLOR;
     UNITY_VERTEX_OUTPUT_STEREO
   };
   Out vert(In v)
   {
     UNITY_SETUP_INSTANCE_ID(v);
     Out o;
     UNITY_INITIALIZE_OUTPUT(Out,o);
     UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
     o.vertex=UnityObjectToClipPos(v.vertex);
     o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
     o.normal=UnityObjectToWorldNormal(v.normal);
     o.tint=GammaToLinearSpace(v.color.rgb);
     return o;
   }
   half4 frag(Out i):SV_Target
   {
     UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
     float3 n=normalize(i.normal);
     float3 delta=_WorldSpaceCameraPos-i.world;
     float range=length(delta);
     float3 eye=delta/max(range,.0001);
     float3 sun=normalize(_WorldSpaceLightPos0.xyz);
     half lit=saturate(dot(n,sun));
     half sky=saturate(n.y*.48+.52);
     half3 ambient=lerp(half3(.14,.19,.23),half3(.54,.67,.74),sky);
     float2 uv=((i.world.xz+_Projection.xy*i.world.y)*.5+_Projection.zw)*_SunHeights_TexelSize.xy;
     float caster=tex2D(_SunHeights,uv).r*510;
     float gap=caster-i.world.y;
     half occlusion=smoothstep(3,10,gap)*smoothstep(.2,.64,lit);
     half3 color=i.tint*(ambient*(1-.36*occlusion)+half3(.86,.72,.53)*lit*(1-occlusion));
     // Gently separate the low-water datum from the dry concrete above.
     color*=lerp(.72,1,smoothstep(-2,21,i.world.y)+saturate(n.y)*.14);
     half fresnel=pow(1-saturate(dot(eye,n)),4);
     color+=half3(.10,.14,.16)*fresnel*(.15+.85*sky)*(1-.55*occlusion);
     half air=1-exp(-range*.000094);
     color=lerp(color,half3(.38,.51,.56),air);
     #ifdef UNITY_COLORSPACE_GAMMA
     color=LinearToGammaSpace(color);
     #endif
     return half4(color,1);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
