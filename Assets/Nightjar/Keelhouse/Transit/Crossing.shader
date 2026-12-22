Shader "Nightjar/Chain ferry" {
 Properties { [NoScaleOffset] _Metal("Hammering",2D)="grey"{} [NoScaleOffset] _Oak("Oak",2D)="grey"{} }
 SubShader {
  Tags{ "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #include "UnityCG.cginc"
   #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   #pragma multi_compile_instancing
   sampler2D _Metal,_Oak;
   struct Input {float4 v:POSITION; float4 c:COLOR; float3 n:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Out {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 c:TEXCOORD2;float2 uv:TEXCOORD3; UNITY_VERTEX_OUTPUT_STEREO};
   Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=UnityObjectToClipPos(a.v);o.w=mul(unity_ObjectToWorld,a.v).xyz;
    o.n=UnityObjectToWorldNormal(a.n);o.c=a.c;
    float3 axis=abs(a.n);
    o.uv=axis.y>max(axis.x,axis.z)?a.v.xz:axis.x>axis.z?a.v.zy:a.v.xy;
    return o;
   }
   half4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 v=_WorldSpaceCameraPos-i.w;float d=max(.001,length(v));v/=d;
    float3 n=normalize(i.n);n*=dot(n,v)>0?1:-1;
    float3 beam=YardBeam(normalize(float3(.63022,.52992,-.56745)));
    float3 pigment=GammaToLinearSpace(i.c.rgb);
    float3 oxide=tex2D(_Metal,i.uv*.62).rgb;
    float3 oak=tex2D(_Oak,i.uv*float2(.33,1.8)).rgb;
    float wood=step(.51,i.c.r)*step(.32,i.c.g)*step(.11,i.c.r-i.c.g)*step(i.c.g,.62)*step(.31,i.c.b);
    float lamp=1-step(.002,abs(i.c.a-.996078));
    float3 albedo=pigment*lerp(.66+oxide.g*1.92,clamp(oak*2.95,.52,1.68),wood);
    float3 lit=albedo*(lerp(float3(.145,.211,.229),float3(.513,.631,.744),n.y*.5+.5)+float3(1.216,.948,.69)*saturate(dot(n,beam)));
    float spec=pow(saturate(dot(n,normalize(v+beam))),56);
    lit+=lerp(.36,.05,wood)*spec+float3(.082,.117,.14)*pow(1-saturate(dot(n,v)),4);
    lit=lerp(lit,float3(.018,.088,.101),saturate((-i.w.y-.55)*1.5)*.78);
    lit=lerp(YardLit(lit),pigment*float3(2.9,2.48,1.93),lamp);
    lit=lerp(lit,YardLit(float3(.26,.416,.51)),1-exp(-d*.00052));
    if (_WorldSpaceCameraPos.y < -.608) lit=YardLit(BasinSightline(YardLocal(lit),i.w));
    #ifdef UNITY_COLORSPACE_GAMMA
     lit=LinearToGammaSpace(lit);
    #endif
    return half4(lit,1);
   }
   ENDCG
  }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 Fallback Off
}
