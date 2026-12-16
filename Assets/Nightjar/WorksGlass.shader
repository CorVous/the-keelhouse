Shader "Nightjar/Inspection glass" {
 SubShader{
 Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Pass{
 ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 struct a{float4 p:POSITION;float3 n:NORMAL;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct b{float4 pos:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 b vert(a i){UNITY_SETUP_INSTANCE_ID(i);b o;UNITY_INITIALIZE_OUTPUT(b,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(i.p);o.n=UnityObjectToWorldNormal(i.n);o.p=mul(unity_ObjectToWorld,i.p).xyz;return o;}
 half4 frag(b i):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 v=normalize(_WorldSpaceCameraPos-i.p);
 float f=pow(1-saturate(abs(dot(v,normalize(i.n)))),3);
 float glint=pow(saturate(.5+.5*sin(i.p.z*2.7+i.p.y+v.z*4.3)),25);
 return half4(YardLit(float3(.21+.16*glint,.54,.52)),.092+.39*f+.071*glint);}
 ENDCG
 }
 }
}
