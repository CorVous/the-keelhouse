Shader "Nightjar/Wet pane" {
 Properties {
 _MainTex("Wear",2D)="white"{}
 _Scale("Detail",Vector)=(1,1,1,0)
 _SeaDepth("Write water surface depth",Float)=0
 _Kind("Use",Float)=6
 _SampleTime("Camera time",Float)=-1
 }
 SubShader {
 Tags {"RenderType"="Transparent" "Queue"="Transparent"}
 Pass {
 Tags{"LightMode"="ForwardBase"}
 // Water-column colour for rays that end in the open sky beyond the seabed.
 // Use the exact far depth. Every opaque surface, including distant architecture, wins the depth test.
 ZWrite Off
 Cull Back
 CGPROGRAM
 #pragma vertex OceanVert
 #pragma fragment OceanFrag
 #pragma target 4.5
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 float _Kind;
 struct aOcean{float4 p:POSITION;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct bOcean{float4 clip:SV_POSITION;float3 d:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
 bOcean OceanVert(aOcean i){
    UNITY_SETUP_INSTANCE_ID(i); bOcean o; UNITY_INITIALIZE_OUTPUT(bOcean,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.clip=UnityObjectToClipPos(i.p);
    #if defined(UNITY_REVERSED_Z)
    o.clip.z=0;
    #else
    o.clip.z=o.clip.w;
    #endif
    o.d=mul(unity_ObjectToWorld,i.p).xyz-_WorldSpaceCameraPos;
    return o;
 }
 half4 OceanFrag(bOcean f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    clip(_Kind-6.5);
    clip(-.608-_WorldSpaceCameraPos.y);
    float3 d=normalize(f.d);
    clip(d.z);
    float3 c=lerp(float3(.009,.073,.113),float3(.024,.289,.36),saturate(.64+2.3*d.y));
    c=YardLit(c);
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return half4(c,1);
 }
 ENDCG
 }
 Pass{
 Tags{"LightMode"="Always"}
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite [_SeaDepth]
 Cull Back
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 4.5
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 float _Kind,_SampleTime;
 sampler2D _MainTex;
 struct vi{float4 p:POSITION;float3 n:NORMAL;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.clip=UnityObjectToClipPos(v.p);f.n=UnityObjectToWorldNormal(v.n);return f;
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.p-float3(530,0,3212);
    float t=_SampleTime<0?_Time.y:_SampleTime;
    float3 eye=_WorldSpaceCameraPos-f.p;float dist=length(eye);eye/=max(.001,dist);
    float rim=pow(1-abs(dot(normalize(f.n),eye)),4);
    float3 rgb;float alpha;
    float a=sin(.76*p.x+1.37*p.z+t*1.06)+sin(2.06*p.x-.61*p.z-t);
    float b=sin(4.37*p.x+3.8*p.z+.85*t+1.3*a);
    float detail=sin(p.x*11.6+4.16*p.z+t+a*1.4)+cos(p.x*6.17-7.61*p.z-t+b*1.3);
    float noise=tex2D(_MainTex,p.xz*.13+float2(t*.016,-t*.011)).g*1.84-1;
    float flash=pow(saturate(1-abs(a+b*.61+.64*detail+1.64*noise)),8);
    if(_Kind<6.5){
        float edge=smoothstep(0,25,min(82-abs(p.x),72-abs(p.z-18)));
        float glitter=pow(saturate(.4*a+.33*b),10);
        float3 foam=float3(.82,.93,.81)*(glitter+.31*flash);
        rgb=lerp(float3(.059,.242,.254),float3(.027,.35,.36),edge)*(.99+.055*a)+foam+rim*.27;
        alpha=lerp(1,.45+.51*rim,edge);
        if(eye.y<0){
            rgb=lerp(float3(.014,.178,.245),float3(.11,.54,.59),smoothstep(.24,.91,-eye.y))*(.95+.057*a+.064*b+.052*detail)+foam*.48*smoothstep(.22,.63,-eye.y)+glitter*flash*.33;
            rgb=lerp(rgb,float3(.023,.275,.38),smoothstep(19,94,dist));
            alpha=1;
        }
        if(eye.y>0)rgb=lerp(rgb,float3(.4,.57,.67),1-exp(-.000115*dist));
    }else{
        float wash=tex2D(_MainTex,float2(.4*p.x,.089*p.y)).r;
        float tide=1-smoothstep(.01,.094,abs(p.y+.608+.051*a));
        rgb=float3(.061,.353,.364)+.31*rim+tide*.47;
        alpha=saturate(.034+.089*wash+.44*rim+.41*tide);
    }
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
