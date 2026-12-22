Shader "Nightjar/Keelhouse Clay"
{
 Properties
 {
 [HideInInspector] _KeelSolidCull ("Checked faces", Float) = 0
 [NoScaleOffset] _VaultSkin("Lime and shell",2D)="white"{}
 [NoScaleOffset] _PaintSkin("Marine paint",2D)="white"{}
 [NoScaleOffset] _GripSkin("Polished bronze",2D)="white"{}
 [NoScaleOffset] _SaltSkin("Salt bloom",2D)="black"{}
 _FinishKind("Structure",Float)=0
 _NewSkins("Pigment set",Float)=0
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
   Cull [_KeelSolidCull]
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #pragma target 4.5
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
   #include "Assets/Nightjar/KeelSurface.cginc"
   float _Water;
   sampler2D _SunHeights;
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
        half wave=sin(.031*p.x+.21*p.y+1.7*sin(.013*p.x))+sin(.11*p.x-.43*p.y)+sin(.55*p.y+.017*p.x);
        float w=wave/(1+range*.00095);
        float3 r=reflect(-eye,normalize(float3(.014*w,1,.04*w)));
        color=lerp(half3(.014,.06,.075),half3(.059,.242,.254),open)*(.96+.094*w);
        color+=pow(saturate(dot(r,sun)),64)*half3(1,.82,.52)*(open*.55+.09);
        color+=half3(.28,.43,.49)*pow(1-saturate(abs(eye.y)+w*.02),5)*(.28+.59*open);
     }
     if(_FinishKind>.5&&_Water<.5){
        // Long exposure to rain and brine. The two scales stay visible across the hall.
        float3 p=i.world,a=abs(n);
        float2 wall=a.y>max(a.x,a.z)?p.xz:a.x>a.z?p.zy:p.xy;
        float grain=tex2D(_VaultSkin,wall/21.4).g;
        float patch=tex2D(_PaintSkin,(wall+wall.yx*.16)/139.).g;
        float stain=tex2D(_SaltSkin,wall/float2(72,108)+.022*sin(wall.yx*.11)).r;
        float veil=tex2D(_SaltSkin,wall/float2(14,31)+patch).r;
        float scale=clamp(.914+3.67*(patch-.036)+(grain-.73)*1.63,.54,1.39);
        float lower=1-smoothstep(4.,49.,p.y+46*stain+11*grain);
        float shell=smoothstep(.18,.47,i.tint.r)*smoothstep(.2,.5,i.tint.g);
        float3 deposit=lerp(float3(.21,.105,.041),float3(.58,.45,.32),shell)*saturate(stain*2.+veil*.49);
        float pewter=saturate(1.-i.tint.r*4);
        float3 washed=lerp(color*scale,color*float3(.49,.74,.59),lower);
        washed+=deposit*(.29+.72*open);
        float grooves=.31*smoothstep(.16,.56,veil)*shell;
        washed*=1-grooves;
        float lift=saturate(1-p.y/282.);
        washed+=i.tint*float3(.046,.156,.155)*lift*(1-saturate(n.y))*(.64+stain);
        float exposed=smoothstep(.12,.85,open);
        washed*=lerp(float3(.81,.86,.98),float3(1.12,1.014,.86),exposed);
        float3 clean=lerp(float3(.12,.109,.075),float3(.52,.36,.13),open);
        washed+=pewter*pow(saturate(dot(normalize(sun+eye),n)),15)*clean;
        washed*=KeelFinish(i.world,n,i.tint,range,eye);
        color=washed;
     }
     color=BasinColumn(color,range,i.world.y);
     color=YardLit(color);
     #ifdef UNITY_COLORSPACE_GAMMA
     color=LinearToGammaSpace(color);
     #endif
     return half4(color,1);
   }
   ENDCG
  }
  UsePass "Hidden/Nightjar/Solid Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
