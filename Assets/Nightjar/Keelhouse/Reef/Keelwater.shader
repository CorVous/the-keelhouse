Shader "Nightjar/Keelwater"
{
 Properties
 {
  _Field ("Outgoing reef",2D)="black"{}
  _Water("Water",Float)=0
  [NoScaleOffset] _SunHeights("Sun study",2D)="black"{}
  _Projection("Light projection",Vector)=(0,0,0,0)
 }
 SubShader
 {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass
  {
   Tags { "LightMode"="ForwardBase" }
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #pragma target 3.0
   #include "UnityCG.cginc"
   float _Water;
   sampler2D _SunHeights,_Field;
   float4 _SunHeights_TexelSize;
   float4 _Projection;
   struct In {
     float4 vertex:POSITION;
     float3 normal:NORMAL;
     float4 color:COLOR;
     UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct Out {
     float4 vertex:SV_POSITION;
     float3 world:TEXCOORD0;
     float3 normal:TEXCOORD1;
     half3 tint:COLOR;
     UNITY_VERTEX_OUTPUT_STEREO
   };
   Out vert(In v)
   {
     UNITY_SETUP_INSTANCE_ID(v);
     Out o;
     UNITY_INITIALIZE_OUTPUT(Out,o);
     UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
     o.vertex=UnityObjectToClipPos(v.vertex);
     o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
     o.normal=UnityObjectToWorldNormal(v.normal);
     o.tint=GammaToLinearSpace(v.color.rgb);
     return o;
   }
   half4 frag(Out i):SV_Target
   {
     UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
     float3 n=normalize(i.normal);
     float3 delta=_WorldSpaceCameraPos-i.world;
     float range=length(delta);
     float3 eye=delta/max(range,.0001);
     n*=dot(eye,n)<0?-1:1;
     float3 sun=normalize(float3(-_Projection.x,1,-_Projection.y));
     float2 uv=((i.world.xz+_Projection.xy*i.world.y)/3+_Projection.zw)*_SunHeights_TexelSize.xy;
     float caster=tex2D(_SunHeights,uv).r*1530;
     half open=1-smoothstep(4,15,caster-i.world.y);
     if(any(abs(uv-.5)>.5))open=1;
     half sky=saturate(n.y*.49+.51);
     half lit=saturate(dot(n,sun));
     half3 ambient=lerp(half3(.105,.155,.165),half3(.44,.58,.7),sky);
     half3 color=i.tint*(ambient*(.61+.39*open)+half3(1.04,.85,.61)*lit*open);
     color*=lerp(.65,1,smoothstep(-3,45,i.world.y)+saturate(n.y)*.16);
     half fresnel=pow(1-saturate(dot(eye,n)),4);
     color+=half3(.10,.14,.16)*fresnel*(.15+.85*sky)*(.5+.5*open);
     if(_Water>.5){
        float2 p=i.world.xz;
        float t=_Time.y;
        float phase=.11*p.x-.43*p.y+1.17*t;
        half wave=sin(.031*p.x+.21*p.y+1.7*sin(.013*p.x)-.77*t)+sin(phase)+sin(.55*p.y+.017*p.x+.83*t);
        float2 local=p-float2(1958.79,-832);
        float wisp=sin(phase*2.77+wave)*cos(p.y*2.13+p.x*1.94+2.39*t+wave);
        float reach=abs(abs(local.y)-(48-.39*local.x));
        float swell=(.43+.57*sin(phase+sin(p.y*1.1+t)))*saturate(1-.18*reach)*step(0,local.x)*step(local.x,115);
        float w=(wave+wisp*1.3*saturate(1-range*.0018))/(1+range*.00095);
        float3 r=reflect(-eye,normalize(float3(.014*w,1,.04*w)));
        color=lerp(half3(.014,.06,.075),half3(.059,.242,.254),open)*(.96+.094*w);
        color+=float3(.28,.45,.48)*(.42*pow(saturate(.6+.42*wisp),10)*saturate(1-range*.0027)+.47*saturate(swell));
        color+=pow(saturate(dot(r,sun)),64)*half3(1,.82,.52)*(open*.55+.09);
        color+=half3(.28,.43,.49)*pow(1-saturate(abs(eye.y)+w*.02),5)*(.28+.59*open);
     }
     float2 loc=i.world.xz-float2(530,-2856);
     if(abs(loc.x)<218&&abs(loc.y)<256){
        float2 shine=(i.world.xz+float2(.42,.295)*i.world.y+float2(-302,3116))/float2(480,552);
        float light=1-smoothstep(.58,1.71,tex2D(_Field,shine).r*247-48-i.world.y);
        float s=sin(1.61*loc.x+2.21*loc.y+1.11*_Time.y)+sin(3.58*loc.y-.55*_Time.y+sin(loc.x*3.7));
        float net=sin(.53*loc.x+.86*s)+cos(.82*loc.y+sin(loc.x+_Time.y*.47));
        float3 sea=lerp(float3(.013,.14,.155),float3(.022,.56,.52),light)*(.86+.15*s);
        sea+=float3(.3,.61,.52)*pow(saturate(1-abs(net)),8)*(.24+.61*light);
        sea+=float3(.94,.81,.54)*pow(saturate(.49*s),9)*light;
        sea+=float3(.28,.38,.37)*fresnel;
        color=lerp(color,sea,.88*(1-smoothstep(174,217,abs(loc.x)))*(1-smoothstep(220,255,abs(loc.y))));
     }
     half air=1-exp(-range*lerp(.000115,.000029,smoothstep(210,2000,_WorldSpaceCameraPos.y)));
     color=lerp(color,half3(.40,.57,.67),air);
     #ifdef UNITY_COLORSPACE_GAMMA
     color=LinearToGammaSpace(color);
     #endif
     return half4(color,1);
   }
   ENDCG
  }
  UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
