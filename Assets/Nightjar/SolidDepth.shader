Shader "Hidden/Nightjar/Solid Depth" {
 Properties { [HideInInspector] _KeelSolidCull ("Checked faces", Float) = 0 }
 SubShader {
  // The built-in forward camera uses the shadow caster pass for its depth
  // texture. Match the visible two-sided faces even on thin roofs and signs.
  Pass {
   Name "ShadowCaster"
   Tags { "LightMode"="ShadowCaster" }
   Cull [_KeelSolidCull] ZWrite On ZTest LEqual
   CGPROGRAM
   #pragma vertex depthVert
   #pragma fragment depthFrag
   #pragma multi_compile_shadowcaster
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   struct DepthOutput {
    V2F_SHADOW_CASTER;
    UNITY_VERTEX_OUTPUT_STEREO
   };
   DepthOutput depthVert(appdata_base v) {
    UNITY_SETUP_INSTANCE_ID(v);
    DepthOutput o;
    UNITY_INITIALIZE_OUTPUT(DepthOutput,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
    return o;
   }
   float4 depthFrag(DepthOutput i):SV_Target {
    SHADOW_CASTER_FRAGMENT(i)
   }
   ENDCG
  }
 }
 Fallback Off
}
