Shader "Nightjar/Sheltered mist" {
 Properties{
  _Drift("Water eddies",2D)="gray"{}
  _Tint("Scattered light",Color)=(.65,.77,.79,1)
  _Sigma("Extinction per metre",Float)=.002
  _Rate("Inverse length",Float)=.02
 }
 SubShader{
  Tags{"Queue"="Transparent+70" "RenderType"="Transparent" "DisableBatching"="True" "IgnoreProjector"="True"}
  Pass{
   Cull Front ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha ColorMask RGB
   CGPROGRAM
   #pragma multi_compile_instancing
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
   sampler2D _Drift;
   float _Sigma,_Rate;
   float4 _Tint;
   struct Vertex{float4 pos:POSITION;float3 local:TEXCOORD0;float4 sides:TEXCOORD2;float invY:TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Vary{
     float4 pos:SV_POSITION;float4 uv:TEXCOORD0;
     float3 relative:TEXCOORD1;float3 local:TEXCOORD2;
     float3 eye:TEXCOORD3;UNITY_VERTEX_OUTPUT_STEREO
   };
   Vary vert(Vertex v){
     Vary o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_OUTPUT(Vary,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
     o.pos=UnityObjectToClipPos(v.pos);
     o.uv=ComputeScreenPos(o.pos);
     o.relative=mul(unity_ObjectToWorld,v.pos).xyz-_WorldSpaceCameraPos;
     o.local=v.local;
     o.eye=o.local-float3(dot(o.relative.xz,v.sides.xy),o.relative.y*v.invY,dot(o.relative.xz,v.sides.zw));
     return o;
   }
   // Soft half ellipsoid, cut at the receiving water. Moving detail only,
   // with one common draught toward the open end of the Sound.
   float eddy(float3 p,float len){
     float2 a=(p.xz+p.y*float2(.71,1.14)-float2(-.108,.362)*_Time.y)*_Rate;
     float lod=clamp(log2(max(len*_Rate*7,1)),0,6);
     return tex2Dlod(_Drift,float4(a,0,lod)).r;
   }
   float4 frag(Vary i):SV_Target{
     UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
     if(unity_OrthoParams.w>.5 || abs(UNITY_MATRIX_P._m20)+abs(UNITY_MATRIX_P._m21)>.0001) discard;
     float len=length(i.relative);
     float3 ray=i.relative/max(len,1e-4);
     float3 dr=(i.local-i.eye)/max(len,1e-4);
     // Closest approach in local space, anchored to the exit face to avoid
     // subtracting two kilometre-scale squared distances for tiny spills.
     float inv=rcp(max(dot(dr,dr),1e-12));
     float fromExit=dot(dr,i.local)*inv;
     float3 mid=i.local-dr*fromExit;
     float peak=1-dot(mid,mid);clip(peak);
     float radius=sqrt(max(peak*inv,0));
     float center=len-fromExit;
     float a=max(0,center-radius),b=center+radius;
     float dz=dot(ray,-UNITY_MATRIX_V[2].xyz);
     float raw=SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.uv));
     b=min(b,LinearEyeDepth(raw)/max(.00001,dz));
     float plane=len-i.local.y/(abs(dr.y)<1e-8?1e-8:dr.y);
     if(dr.y>1e-8)a=max(a,plane);
     else if(dr.y< -1e-8)b=min(b,plane);
     else if(i.local.y<0)discard;
     clip(b-a);
     // Integral of (1-r^2)^2 over the clipped chord, exact even inside.
     float t=(a+b)*.5, halfspan=(b-a)*.5;
     float u=(t-center)/max(radius,.0001),s=halfspan/max(radius,.0001);
     float r=1-u*u;
     float weight=peak*peak*(b-a)*max(0,r*r+(2*u*u-.666667)*s*s+.2*s*s*s*s);
     float3 p=_WorldSpaceCameraPos+t*ray;
     float3 v=ray*(halfspan*.59);
     float f=.5*eddy(p,halfspan)+.25*(eddy(p-v,halfspan)+eddy(p+v,halfspan));
     float tau=weight*_Sigma*clamp(.98+1.65*(f-.5),.34,1.64);
     float glint=pow(saturate(dot(ray,normalize(float3(-.42,1,-.295)))),6);
     return float4(YardLit(_Tint.rgb*(.96+.11*f)+float3(.14,.111,.061)*glint),1-exp(-tau));
   }
   ENDCG
  }
 }
}
