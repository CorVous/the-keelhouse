Shader "Nightjar/Cast silk" {
 Properties {_MainTex("Grain",2D)="white"{}}
 SubShader {
 Tags{"RenderType"="Opaque" "Queue"="Geometry+2"}
 CGINCLUDE
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 sampler2D _MainTex;
 struct vi{float4 p:POSITION;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float2 at:TEXCOORD0;float dist:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    float3 paper=mul(unity_ObjectToWorld,v.p).xyz;
    // The two stages face opposite directions. Use the near surface of
    // the 15 cm Trials board as the image plane, not its central pivot.
    bool trial=paper.z<0;
    float3 base=trial?float3(67.304,-.002,-47.545):float3(320,617,105);
    float direction=trial?-1:1;
    float3 lamp=base+float3(0,1.73,-4.65*direction);
    float3 ray=paper-lamp;
    float3 p=lamp+ray*(4.65/max(.1,ray.z*direction));
    f.at=p.xy-base.xy;f.dist=length(_WorldSpaceCameraPos-p);
    p.z=base.z+(_WorldSpaceCameraPos.z>base.z?.004:-.004);
    f.clip=mul(UNITY_MATRIX_VP,float4(p,1));return f;
 }
 ENDCG
 Pass{
 Cull Off
 Offset -1,-1
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 4.5
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    clip(min(3.595-abs(f.at.x),min(f.at.y-.143,3.555-f.at.y)));
    float grain=tex2D(_MainTex,f.at/1.09).r;
    float3 c=float3(.041,.013,.009)*(.64+grain);
    c=lerp(c,float3(.23,.39,.48),1-exp(-f.dist*.00154));
    c=lerp(YardLit(c),c,.72);
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return half4(c,1);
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
  float4 depthFrag(vf i):SV_Target {
   UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
   clip(min(3.595-abs(i.at.x),min(i.at.y-.143,3.555-i.at.y)));
   return 0;
  }
  ENDCG
 }
 }
}

