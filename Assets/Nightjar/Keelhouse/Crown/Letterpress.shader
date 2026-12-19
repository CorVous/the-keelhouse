Shader "Nightjar/Station enamel"
{
 Properties { _MainTex ("Station plates",2D)="white" {} }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fog
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 view:TEXCOORD1; float3 normal:TEXCOORD2; UNITY_FOG_COORDS(3) UNITY_VERTEX_OUTPUT_STEREO };
   sampler2D _MainTex;
   v2f vert(appdata_full v){
    v2f o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(v2f,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.view=WorldSpaceViewDir(v.vertex);
    o.normal=UnityObjectToWorldNormal(v.normal);
    UNITY_TRANSFER_FOG(o,o.pos);
    return o;
   }
   fixed4 frag(v2f i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half3 v=normalize(i.view);
    half rim=pow(1-saturate(dot(normalize(i.normal),v)),4);
    half3 ink=tex2D(_MainTex,i.uv).rgb;
    half3 fade=saturate(1.05-abs(i.uv.x-.5)*.22-abs(frac(i.uv.y*4)-.5)*.025);
    half4 c=half4(ink*fade*.84 + rim*half3(.13,.17,.2),1);
    UNITY_APPLY_FOG(i.fogCoord,c);
    c.rgb=YardLit(c.rgb);
    return c;
   }
   ENDCG
  }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
