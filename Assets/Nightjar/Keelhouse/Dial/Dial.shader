Shader "Nightjar/Almanac" {
 Properties {
 _MainTex("Finish",2D)="white"{}
 _Weather("Elevation",2D)="black"{}
 _Room("Workshop",2D)="black"{}
 _Finish("Surface",Float)=0
 _Grain("Metres, texture gain, blend and polish",Vector)=(1,1,1,0)
 }
 SubShader {
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 4.5
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 sampler2D _MainTex,_Weather,_Room;
 float4 _Grain; float _Finish;
 struct IN{float4 p:POSITION;float3 n:NORMAL;half4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct OUT{float4 clip:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;float3 local:TEXCOORD2;half4 c:COLOR;half3 localN:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
 OUT vert(IN v){
   UNITY_SETUP_INSTANCE_ID(v);OUT o;UNITY_INITIALIZE_OUTPUT(OUT,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
   o.p=mul(unity_ObjectToWorld,v.p).xyz;o.clip=UnityObjectToClipPos(v.p);
   o.localN=v.n;o.n=UnityObjectToWorldNormal(v.n);o.local=v.p;o.c=v.c;
   #ifndef UNITY_COLORSPACE_GAMMA
   o.c.rgb=GammaToLinearSpace(o.c.rgb);
   #endif
   return o;
 }
 half4 frag(OUT i):SV_Target{
   UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
   float3 p=i.p-float3(530,150,3112),eye=_WorldSpaceCameraPos-i.p;
   float d=length(eye);float3 v=eye/max(.001,d);
   float3 n=normalize(i.n);if(dot(v,n)<0)n=-n;
   float3 sun=YardBeam(normalize(float3(.56,.81,1)));
   float3 w=pow(abs(i.localN),5);w/=max(.001,w.x+w.y+w.z);
   float3 q=i.local/_Grain.x;
   float3 tex=tex2D(_MainTex,q.zy).rgb*w.x+tex2D(_MainTex,q.xz).rgb*w.y+tex2D(_MainTex,q.xy).rgb*w.z;
   float g=dot(tex,float3(.299,.587,.114))*_Grain.y;
   float3 c=i.c.rgb*lerp(1,clamp(g,.23,2.1),_Grain.z);
   float2 proj=p.xy-p.z*float2(.56,.81);
   float2 uv=(proj+float2(675,207))/float2(1350,675);
   float2 detail=(proj+float2(32,22))/float2(48,24);
   float mask=tex2D(_Weather,uv).r;
   float shadow=1-smoothstep(.6,3.1,mask*305-173-p.z);
   if(all(detail>0)&&all(detail<1)){
       float m=tex2D(_Room,detail).r;
       shadow=1-smoothstep(.025,.135,m*46-18-p.z);
   }
   float expo=smoothstep(-146,-52,p.z);
   float up=.5+.5*n.y;
   float3 light=lerp(float3(.19,.23,.235),float3(.65,.8,.94),up)*lerp(.47,1,expo);
   light+=float3(1.59,1.27,.855)*saturate(dot(n,sun))*shadow*expo;
   float3 h=normalize(v+sun);
   float fres=pow(1-saturate(dot(n,v)),4);
   float gloss=pow(saturate(dot(n,h)),43)*shadow;
   float3 rgb=c*light+_Grain.w*(gloss*float3(1.6,1.29,.84)+fres*float3(.24,.34,.46)+.11*pow(saturate(reflect(-v,n).y),4))*expo;
   if(_Finish==2||_Finish==4){
      float2 grid=(_Finish==2?i.p.xy*float2(.091,.219):i.p.xz*float2(.72,.99));
      float2 seam=abs(frac(grid+.5)-.5);
      float2 stripes=(1-smoothstep(.001,.012+.4*fwidth(grid),seam))*saturate(.12/max(.00001,fwidth(grid)));
      rgb*=1-.39*max(stripes.x,stripes.y);
   }
   if(p.y<-105){
      float tide=smoothstep(-146,-130,p.y+g*3);
      rgb*=lerp(float3(.14,.29,.32),float3(1,1,1),tide);
      rgb+=float3(.035,.083,.068)*(1-tide)*saturate(g);
   }
   if(abs(p.x+10)<10&&abs(p.z-10)<9&&abs(p.y)<6){
      float3 a=p-float3(-8,2.36,10.28);
      float3 b=p-float3(-12.62,2.19,10.31);
      float warm=(.58-.42*dot(n,normalize(a)))/(.184+dot(a,a))+.58/(.186+dot(b,b));
      rgb+=YardLocal(c*warm*float3(2.9,1.49,.57)+_Grain.w*.23*warm);
   }
   if(i.c.a<.1)rgb=YardLocal(i.c.rgb*6);
   rgb=rgb/(1+.53*rgb);
   rgb=lerp(rgb,float3(.28,.408,.465),1-exp(-d*.00064));
   rgb=YardLit(BasinSightline(rgb,i.p));
   #ifdef UNITY_COLORSPACE_GAMMA
   rgb=LinearToGammaSpace(rgb);
   #endif
   return half4(rgb,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack Off
}
