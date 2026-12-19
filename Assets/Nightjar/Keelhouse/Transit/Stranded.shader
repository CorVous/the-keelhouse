Shader "Nightjar/Stranded pearl" {
 Properties { [NoScaleOffset] _Growth("Laminae",2D)="gray"{} }
 SubShader {
 Tags { "RenderType"="Opaque" }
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
 sampler2D _Growth;
 struct Input {float4 v:POSITION; float4 c:COLOR; float3 n:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out {float4 p:SV_POSITION;float3 w:TEXCOORD0;half3 n:TEXCOORD1;half4 c:TEXCOORD2;float3 q:TEXCOORD3;half3 b:TEXCOORD4; UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
  UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  o.p=UnityObjectToClipPos(a.v);o.w=mul(unity_ObjectToWorld,a.v).xyz;
  o.n=UnityObjectToWorldNormal(a.n);o.c=half4(GammaToLinearSpace(a.c.rgb),a.c.a);
  o.q=a.v.xyz;o.b=a.n;return o;
 }
 half4 frag(Out i):SV_Target{
  UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
  float3 v=_WorldSpaceCameraPos-i.w;float d=max(.001,length(v));v/=d;
  float3 n=normalize(i.n);n*=dot(n,v)>0?1:-1;
  float3 beam=YardBeam(normalize(float3(.63022,.52992,-.56745)));
  float3 w=pow(abs(i.b),4);w/=max(.0001,w.x+w.y+w.z);
  float3 q=i.q*.152;
  float4 g=tex2D(_Growth,q.zy)*w.x+tex2D(_Growth,q.xz)*w.y+tex2D(_Growth,q.xy)*w.z;
  float bed=i.q.y+.18*i.q.x+.3*sin(i.q.z*.7+i.q.x*.13)+.24*g.y;
  float ridge=sin(8*bed+.7*sin(bed*3))*saturate(1-d*.008);
  float facing=saturate(dot(n,v));
  float3 film=.5+.5*cos(8.5*facing+g.b*2.9+.77*bed+float3(.2,2.5,4.4));
  float light=saturate(dot(n,beam));
  float3 sky=lerp(float3(.14,.24,.26),float3(.55,.68,.79),n.y*.5+.5);
  float gleam=pow(saturate(dot(normalize(v+beam),n)),38);
  float3 diffuse=i.c.rgb*float3(1.11,1.04,.97)*(.72+.36*g.g+.22*g.a+.046*ridge)*(sky+float3(1.04,.8,.57)*light);
  float3 sheen=(.28+film*film)*(.038+.095*(1-facing)+.075*g.a+.092*light)*i.c.a;
  float3 col=(diffuse+sheen+.47*gleam)*(.29+.71*i.c.a);
  col*=lerp(float3(.34,.57,.52),1,smoothstep(-.35,2.9,i.w.y));
  col=col/(1+.4*col);
  col=YardLit(BasinSightline(lerp(col,float3(.26,.416,.51),1-exp(-d*.00019)),i.w));
  #ifdef UNITY_COLORSPACE_GAMMA
   col=LinearToGammaSpace(col);
  #endif
  return half4(col,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 Fallback Off
}
