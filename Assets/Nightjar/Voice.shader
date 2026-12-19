Shader "Nightjar/First Voice" {
 Properties{
 _Plate ("Face paint",2D)="white"{}
 _Painted ("Paint applied",Float)=0
 _Study ("Clay",Float)=0
 _Center ("Pipe centre",Vector)=(0,0,0,0)
 _Metal ("Metal",Float)=0.45
 _Grain ("Shared finish",2D)="white"{}
 _TexScale ("Metres and gain",Vector)=(2,0,0,0)
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 3.5
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 float _Study,_Painted,_Metal;
 float4 _Center;
 sampler2D _Plate;
 sampler2D _Grain;
 float4 _TexScale;
 struct vi {float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf {float4 pos:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;float2 uv:TEXCOORD2;float front:TEXCOORD3;float3 local:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi a){
 UNITY_SETUP_INSTANCE_ID(a);vf o;UNITY_INITIALIZE_OUTPUT(vf,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.local=a.p.xyz;o.pos=UnityObjectToClipPos(a.p);o.p=mul(unity_ObjectToWorld,a.p).xyz;o.n=UnityObjectToWorldNormal(a.n);
 o.c=half4(GammaToLinearSpace(a.c.rgb),a.c.a);o.uv=a.uv;o.front=abs(a.n.x)*step(0,a.p.x);return o;
 }
 float vh(float2 p){
 float3 z=frac(p.xyx*float3(.1031,.103,.0973));z+=dot(z,z.yzx+33.33);return frac((z.x+z.y)*z.z);}
 float vn(float2 p){
 float2 f=frac(p);f=f*f*(3-2*f);float2 j=floor(p);
 return lerp(lerp(vh(j),vh(j+float2(1,0)),f.x),lerp(vh(j+float2(0,1)),vh(j+1),f.x),f.y);}
 half4 frag(vf i):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 v=_WorldSpaceCameraPos-i.p;float d=max(length(v),.001);v/=d;
 float3 n=normalize(i.n);n*=dot(n,v)<0?-1:1;
 if(_Study>.5){
 float lum=.32+.52*saturate(dot(n,normalize(float3(.73,.52,-.49))))+.06*n.y;
 lum*=.13+.95*sqrt(max(0,dot(i.c.rgb,float3(.21,.72,.07))));
 return half4(YardLit(BasinSightline(lum.xxx,i.p)),1);}
 float3 q=i.p-_Center.xyz;
 float r=length(q.xz);
 float chamber=1-smoothstep(47,116,r);
 float shade=smoothstep(0,36,q.y);
 float3 k=YardBeam(normalize(float3(.6,.77,-.21)));
 float3 grainPos=_TexScale.y>0?q:i.local;
 float2 tile=float2(grainPos.x*.68+grainPos.z,grainPos.y+grainPos.x*.73);
 float cast=vn(tile*.32)+.41*vn(tile*3)+.14*vn(tile*19);
 float patina=smoothstep(.77,1.37,cast);
 half3 col=i.c.rgb*(.75+.32*cast);
 if(_TexScale.y>0){
 float3 wt=pow(abs(n),6);wt/=max(.001,wt.x+wt.y+wt.z);
 float3 a=q/_TexScale.x;
 float3 micro=tex2D(_Grain,a.zy).rgb*wt.x+tex2D(_Grain,a.xz).rgb*wt.y+tex2D(_Grain,a.xy).rgb*wt.z;
 col*=lerp(1,clamp(micro*_TexScale.y,.32,2.25),_TexScale.z);}
 if(_Painted>.5) col=lerp(col,tex2D(_Plate,i.uv).rgb*1.25,smoothstep(.18,.78,i.front));
 else if(col.r>col.b*1.25)col=lerp(col,half3(.071,.235,.194),patina*.47*_Metal);
 col*=lerp(half3(.18,.38,.37),1,smoothstep(-.45,2.4,q.y+.73*cast));
 half3 diffuse=lerp(half3(.32,.47,.56),half3(.12,.25,.31),chamber);
 diffuse+=half3(.12,.21,.21)*exp(-max(q.y,0)*.078);
 float spill=lerp(.46,.19,chamber)+chamber*(1-smoothstep(3,29,abs(q.z+7)))*.66;
 diffuse+=half3(1.16,.94,.69)*(spill*saturate(dot(k,n))+.18*shade);
 float spec=pow(saturate(dot(normalize(k+v),n)),25);
 // Sun through the two open ends of the vaulted passage, lamps on alternate ribs.
 float tunnel=smoothstep(53,60,q.x)*(1-smoothstep(113,126,q.x))*(1-smoothstep(5,8,abs(q.z)));
 float rib=abs(frac((q.x-56)/8.5+.5)-.5)*8.5;
 float localLamp=length(float3(rib,abs(q.z)-2.74,q.y-7.79));
 diffuse*=lerp(1,float3(.16,.231,.31),tunnel);
 diffuse+=tunnel*float3(1,.51,.17)*1.3/(1+.66*localLamp*localLamp);
 diffuse*=1-.24*tunnel*(1-smoothstep(0,.62,rib));
 float bench=length(q-float3(30.48,7.42,1.07));
 diffuse+=float3(.92,.49,.23)/(1+2.7*bench*bench);
 diffuse*=1-.27*(1-smoothstep(.01,.33,abs(q.y-6)))*(1-smoothstep(.1,.91,abs(abs(q.z)-2.74)))*tunnel;
 if(_Painted>.5)diffuse+=float3(.22,.26,.28);
 half3 rgb=col*diffuse+half3(.93,.67,.36)*spec*_Metal*(.14+.35*spill);
 rgb+=half3(.13,.21,.25)*pow(1-saturate(dot(n,v)),4)*(.23+_Metal*.46);
 if(i.c.a<.11)rgb=YardLocal(i.c.rgb*3);
 rgb=lerp(rgb,half3(.22,.39,.46),1-exp(-d*.00145));
 rgb=YardLit(BasinSightline(rgb,i.p));
 #ifdef UNITY_COLORSPACE_GAMMA
 rgb=LinearToGammaSpace(rgb);
 #endif
 return half4(rgb,1);}
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
