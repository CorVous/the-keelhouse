Shader "Nightjar/Floatline" {
 Properties{
 _MainTex ("Material",2D)="white"{}
 _Pitch ("Pitch",Float)=62
 _Feet ("Workshop",2D)="black"{}
 _Field ("Shade",2D)="black"{}
 _Map ("Scale gain amount metal",Vector)=(1,1,1,0)
 _Kind ("Surface",Float)=0
 }
 SubShader{
 Tags{"RenderType"="Transparent" "Queue"="Transparent"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 4.5
 #include "UnityCG.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 sampler2D _MainTex,_Field,_Feet;
 float _Pitch;
 float _Kind;
 float4 _Map;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 pos:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.clip=UnityObjectToClipPos(v.p);f.pos=mul(unity_ObjectToWorld,v.p).xyz;
    f.n=UnityObjectToWorldNormal(v.n);f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);return f;
 }
 float cover(float2 uv,float h){
    return smoothstep(.13,.43,tex2D(_Field,uv).r*52-6-h);
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos-float3(1958.79,0,-832),n=normalize(f.n),v=_WorldSpaceCameraPos-f.pos;
    float dist=length(v);v/=max(.001,dist);n*=dot(n,v)<0?-1:1;
    float3 w=pow(abs(n),9);w/=max(.001,w.x+w.y+w.z);
    float3 a=p/_Map.x;
    if(_Kind==7)a.x*=1.39;
    half3 grain=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    half3 base=f.c.rgb*lerp(1,clamp(grain*_Map.y,.24,2.17),_Map.z);
    float2 q=p.xz*float2(.51,.83)+grain.rg*.18;
    float t=_Time.y;
    float2 detail=tex2D(_MainTex,q*.32+float2(t*.045,-t*.027)).gb;
    float2 r=sin(q.xy*float2(7.4,6.6)+detail*11+t*.74+cos(q.yx*2.32+t));
    float3 N=normalize(float3(.14*r.x,1,.17*r.y));
    float m=pow(1-saturate(dot(N,v)),3);
    float spec=pow(saturate(dot(N,normalize(v+float3(-.42,.84,-.295)))),110);
    float3 c=lerp(float3(.018,.37,.445),float3(.49,.82,.93),m)+spec;
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return half4(c,.29+.46*m+.24*spec);
 }
 ENDCG
 }
 }
 FallBack Off
}
