Shader "Nightjar/Keelhouse Rivetwork"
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
  _Pier("Grown bearing",Float)=0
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
   float _Water, _Pier;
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
        if(range<218)washed*=KeelFinish(i.world,n,i.tint,range,eye);
        // Match the lift size to multiples of the original 3.66 x 1.83 formwork.
        float sidewall=1-smoothstep(.72,.95,a.y);
        float2 fw=max(fwidth(wall),.0001);
        float pixel=max(fw.x,fw.y);
        if(_Pier<.5){
           float2 pitch=float2(29.28,10.98);
           float2 uv0=wall/pitch;
           uv0.x+=.375*floor(uv0.y);
           float2 id=floor(uv0);
           float2 d=abs(frac(uv0)-.5)*pitch;
           float2 gap=.5*pitch-d;
           float seed=frac(dot(frac(id*float2(.37212,.79134)),float2(5.279,6.196)));
           float joint=JointKS(min(gap.x,gap.y),.107,pixel*.64);
           float bevel=JointKS(abs(gap.y-.226),.063,fw.y*.6);
           float tie=length(gap-float2(1.44,1.24));
           float head=JointKS(tie,.256,pixel*.6);
           float ring=JointKS(abs(tie-.32),.071,pixel*.6);
           float fillet=JointKS(max(gap.x-1.06,d.y-.37),.04,pixel*.65);
           float wear=1-smoothstep(.14,.92,pixel);
           float face=sidewall*(1-smoothstep(1.2,4.6,pixel));
           // Upper ties drain down the full panel. The lower row meets the bed joint.
           // Use signed world height even though the bolt stamp mirrors the corners.
           float rowY=frac(uv0.y)*pitch.y;
           float high=step(1.24,rowY);
           float drop=lerp(1.24,pitch.y-1.24,high)-rowY;
           float left=step(uv0.x-id.x,.5);
           float age=frac(seed+.618*left+.296*high);
           float lengthM=lerp(1.20,4.2+3.1*age,high);
           float t=saturate(drop/lengthM);
           float spread=saturate(.24+stain+.35*age);
           float width=lerp(.267+.19*spread,.08,t);
           float drift=(grain-.62)*(.12+.19*t)+.125*(veil-.32);
           float weep=abs(gap.x-1.44+drift);
           float bleed=1-smoothstep(.19*width,width+.68*pixel,weep);
           float tail=bleed*smoothstep(.21,.36,drop)*(1-smoothstep(.24,1.,t));
           // The three ventilators carry brine to the inner starboard face
           // even in the lee of the roof. Keep sheltered and submerged ties dry.
           float draft=1-smoothstep(1.,1.37,max(abs(p.z+1292.)/150.,abs(p.y-111.)/44.));
           float spray=max(draft*step(1060.,p.x),1-smoothstep(6.,28.,p.y));
           float rain=max(exposed,spray)*smoothstep(-2.,2.,p.y)*step(a.y,max(a.x,a.z));
           float patina=tail*rain*(.72+.28*spread)*(1-smoothstep(.16,.84,pixel));
           float wet=saturate(exp2(-gap.x*1.34)*.58*(.36+2.1*stain+seed));
           washed*=lerp(1.,float3(.51,.72,.64),face*wet);
           // Exposed bronze washes a pale rim around a darker water track.
           float track=1-smoothstep(.018,.108+pixel,weep);
           float3 bloom=washed.g*lerp(float3(.43,1.51,1.16),float3(.19,.58,.45),track);
           washed=lerp(washed,bloom,face*patina);
           washed*=1+face*((seed-.5)*.198+wear*(.3*bevel-.65*head+.24*ring-.47*joint));
           washed=lerp(washed,float3(.16,.076,.034)*(.68+open+grain),fillet*wear*face*step(.74,seed)*smoothstep(.06,.35,i.tint.r));
        }else{
           // Accretion ridges wrap around the shaft, independent of the face projection.
           float h=p.y+1.28*sin(.091*p.x+.048*p.z)+2.8*sin(.094*p.z-.062*p.x+.055*p.y);
           float phase=h+.54*sin(.68*h+.118*p.x)+.26*sin(.44*p.z-.23*p.x);
           float dx=max(.0001,fwidth(phase));
           float ledge=abs(frac(phase/6.8)-.5)*6.8;
           float seam=JointKS(ledge,.16,dx*.68);
           float rim=JointKS(abs(ledge-.35),.13,dx*.62);
           float layers=.067*cos(phase*6.47+.64*sin(phase*2.6))*(1-smoothstep(.04,.34,dx));
           float nacre=smoothstep(.21,.5,i.tint.g);
           float band=(1-smoothstep(.34,2.1,dx))*(rim*.142-seam*.247+layers);
           float patina=.5+.5*cos(.55*h+.041*p.z+.06*p.x+1.8*stain);
           washed*=1+nacre*(band+lerp(float3(-.15,-.035,.018),float3(.107,.046,-.055),patina));
           washed+=nacre*fresnel*float3(.022,.038,.033)*patina;
        }
        float shore=1-smoothstep(-2.,12.,p.y+1.5*grain+5*stain);
        washed*=lerp(1.,float3(.42,.67,.53),shore);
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
