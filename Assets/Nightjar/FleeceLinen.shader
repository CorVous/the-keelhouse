Shader "Nightjar/Fleece linen" {
 Properties{ _MainTex("Twine",2D)="white"{} }
 SubShader{
 Tags{"RenderType"="Transparent" "Queue"="Transparent+3" "IgnoreProjector"="True"}
 Pass{
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 sampler2D _MainTex;
 struct Input{float4 pos:POSITION;float3 norm:NORMAL;float4 color:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.pos).xyz;o.n=UnityObjectToWorldNormal(a.norm);
    o.clip=UnityWorldToClipPos(o.p);o.uv=a.uv;return o;
 }
 // Integrate the repeating warp and weft over the pixel footprint before mixing them.
 float2 integral(float2 p,float width){return floor(p)*width+min(frac(p),width);}
 float threads(float2 p,float width){
    float2 span=max(fwidth(p),.0001);
    float2 a=(integral(p+span*.5,width)-integral(p-span*.5,width))/span;
    a=lerp(a,width,smoothstep(.6,1.6,span));
    return saturate(a.x+a.y-a.x*a.y);
 }
 half4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 v=_WorldSpaceCameraPos-i.p;float d=length(v);v/=max(d,.001);
    float2 t=i.uv;
    float2 bias=float2(t.x+t.y,t.x-t.y);
    float inner=threads(bias*4.1,.178);
    float seam=threads(t*.285,.029);
    float yarn=tex2D(_MainTex,t*.25).r;
    float mu=abs(dot(normalize(i.n),v));
    float alpha=saturate(inner*.94+seam*.86+.077+.086*(1-mu));
    float3 rgb=lerp(float3(1.34,1.062,.74),float3(.41,.21,.092),seam*.78)*(.93+.22*yarn);
    rgb=lerp(rgb,float3(.38,.51,.64),1-exp(-d*.00064));
    rgb=YardLit(rgb);
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return half4(rgb,alpha);
 }
 ENDCG
 }
 }
}
