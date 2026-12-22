Shader "Nightjar/Causeways"
{
 Properties
 {
 [NoScaleOffset] _VaultSkin("Lime and shell",2D)="white"{}
 [NoScaleOffset] _PaintSkin("Marine paint",2D)="white"{}
 [NoScaleOffset] _GripSkin("Polished bronze",2D)="white"{}
 [NoScaleOffset] _SaltSkin("Salt bloom",2D)="black"{}
 _FinishKind("Structure",Float)=0
 _NewSkins("Pigment set",Float)=0
  _MainTex("Cement",2D)="white"{}
  _Cast("Weathered steel",2D)="white"{}
  _Shore("Shore",Float)=0
  [NoScaleOffset] _SunHeights("Sun study",2D)="black"{}
  _Projection("Light projection",Vector)=(0,0,0,0)
  [NoScaleOffset] _SpanSun("Local sun study",2D)="black"{}
  _SpanBox("Local projection",Vector)=(0,0,0,0)
  _SpanAxis("Local axis and height",Vector)=(1,0,0,0)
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
   #pragma target 4.5
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
   #include "Assets/Nightjar/KeelSurface.cginc"
   float _Shore;
   sampler2D _MainTex,_Cast;
   float Breadth(float z){
     return 655+375*smoothstep(-3320,-560,z)+132*smoothstep(-410,1270,z)-580*smoothstep(1770,3020,z);
   }
   float AxisX(float z){
     const float stops[9]={-3272,-2588,-1338,-832,-103,640,890,1748,2846};
     float x=Breadth(z);
     [unroll] for(int k=0;k<9;k++){
        float radius=(k==5||k==6)?123:262;
        x=lerp(Breadth(stops[k]),x,smoothstep(66,radius,abs(z-stops[k])));
     }
     return 827+x;
   }
   float LineAt(float dv,float width,float pixel){
     return 1-smoothstep(max(0,width-pixel*.57),width+pixel*.57,abs(dv));
   }
   float Period(float t,float len){return abs(frac(t/len+.5)-.5)*len;}
   sampler2D _SunHeights;
   sampler2D _SpanSun;
   float4 _SpanSun_TexelSize;
   float4 _SpanBox,_SpanAxis;
   float4 _SunHeights_TexelSize;
   float4 _Projection;
   struct In {
     float4 vertex:POSITION;
     float4 path:TEXCOORD0;
     float3 normal:NORMAL;
     float4 color:COLOR;
     UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct Out {
     float4 vertex:SV_POSITION;
     float3 world:TEXCOORD0;
     float3 normal:TEXCOORD1;
     half3 tint:COLOR;
     float4 course:TEXCOORD2;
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
     o.course=v.path;
     if(_Shore>.5){
        o.course=0;
        float3 diff=abs(v.color.rgb*255-float3(155,149,133));
        if(max(diff.x,max(diff.y,diff.z))<1&&o.normal.y>.9){
           float z=o.world.z;
           float slope=.5*(AxisX(z+1)-AxisX(z-1));
           float x=(o.world.x-AxisX(z))*rsqrt(1+slope*slope);
           o.course=float4(x,z+3312,15,4);
        }
     }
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
     if(_SpanAxis.z>0){
        float2 q=i.world.xz+float2(.42,.295)*i.world.y;
        float2 coord=(float2(dot(q,_SpanAxis.xy),dot(q,float2(-_SpanAxis.y,_SpanAxis.x)))+_SpanBox.xy)/_SpanBox.zw;
        if(all(abs(coord-.5)<.5)){
           // Compare each depth before filtering. A high truss otherwise bleeds
           // across the road and leaves sharp stair steps at grazing angles.
           float2 pixel=coord*_SpanSun_TexelSize.zw;
           float2 baseUV=floor(pixel)+.5;
           float2 f=pixel-baseUV;
           float3 wx=float3(.5*(.5-f.x)*(.5-f.x),.75-f.x*f.x,.5*(.5+f.x)*(.5+f.x));
           float3 wy=float3(.5*(.5-f.y)*(.5-f.y),.75-f.y*f.y,.5*(.5+f.y)*(.5+f.y));
           float cover=0;
           [unroll] for(int sy=0;sy<3;sy++) [unroll] for(int sx=0;sx<3;sx++){
              float2 tap=(baseUV+float2(sx-1,sy-1))*_SpanSun_TexelSize.xy;
              float depth=tex2Dlod(_SpanSun,float4(tap,0,0)).r*_SpanAxis.z-4;
              cover+=wx[sx]*wy[sy]*smoothstep(.071,.31,depth-i.world.y);
           }
           open*=1-cover;
        }
     }
     half sky=saturate(n.y*.49+.51);
     half lit=saturate(dot(n,sun));
     half3 ambient=lerp(half3(.105,.155,.165),half3(.44,.58,.7),sky);
     half3 color=i.tint*(ambient*(.61+.39*open)+half3(1.04,.85,.61)*lit*open);
     color*=lerp(.65,1,smoothstep(-3,45,i.world.y)+saturate(n.y)*.16);
     half fresnel=pow(1-saturate(dot(eye,n)),4);
     color+=half3(.10,.14,.16)*fresnel*(.15+.85*sky)*(.5+.5*open);
     if(i.course.z>0){
        float2 road=i.course.xy;
        float2 footprint=max(fwidth(road),.00035);
        float edge=i.course.z-abs(road.x);
        float detail=1-smoothstep(42,163,range);
        float salt=saturate(1-abs(i.course.w-3));
        float tow=saturate(1-abs(i.course.w-2));
        float shore=saturate(i.course.w-3);
        float start=shore>.5?5.08:i.course.z*.51;
        float offset=abs(road.x)-start;
        float stepX=footprint.x,stepZ=footprint.y;
        float2 panel=float2(road.x/1.72+.5,road.y/3.28);
        float stagger=fmod(abs(floor(panel.x)),2)*.5;
        panel.y+=stagger;
        float2 tile=floor(panel);
        float hash=frac(52.982*frac(dot(tile,float2(.06711056,.00583715))));
        float2 joint=abs(frac(panel+.5)-.5)*float2(1.72,3.28);
        float seams=max(LineAt(joint.x,.011,stepX),LineAt(joint.y,.012,stepZ));
        float3 aggregate=tex2D(_MainTex,road/3.65).rgb;
        float dust=tex2D(_MainTex,road.yx/9.82).g;
        float steel=tex2D(_Cast,road/1.61).g;
        float grit=dot(aggregate,float3(.32,.57,.11));
        float3 slab=lerp(float3(.345,.346,.319),float3(.51,.43,.327),salt);
        slab=lerp(slab,float3(.251,.298,.30),shore);
        slab=lerp(slab,float3(.306,.273,.238),tow);
        float pigment=clamp(.47+grit*1.77+dust*.61,.45,1.39);
        slab*=pigment*lerp(1,.854+.245*hash,detail);
        float worn=1-smoothstep(.02,.29,abs(abs(offset)-.451));
        slab*=1-.22*worn;
        slab*=1-.59*seams*(1-smoothstep(.019,.12,max(stepX,stepZ)));
        // Recessed side gutter, slot plates and a flush inspection strip.
        float drain=LineAt(edge-.76,.224,stepX);
        float grate=LineAt(edge-.76,.153,stepX)*LineAt(Period(road.y,.129),.037,stepZ);
        float bolt=length(float2(abs(edge-.76)-.176,Period(road.y,.516)));
        float3 cover=float3(.09,.123,.136)*clamp(.38+steel*7,.54,1.5);
        cover*=1-.87*grate*(1-smoothstep(.076,.17,stepZ));
        cover+=float3(.24,.141,.05)*LineAt(bolt,.015,max(stepX,stepZ))*detail;
        slab=lerp(slab,cover,drain);
        slab*=lerp(.61,1,smoothstep(.91,1.55,edge));
        float inset=LineAt(offset,.146,stepX);
        float lip=LineAt(offset,.179,stepX);
        float ribbon=LineAt(offset,.088,stepX);
        float3 paint=lerp(float3(.061,.266,.27),float3(.621,.183,.041),tow);
        paint=lerp(paint,float3(.209,.327,.442),salt);
        paint=lerp(paint,road.x>0?float3(.89,.495,.115):float3(.79,.782,.648),shore);
        float patina=smoothstep(.023,.176,steel+grit*.38);
        slab=lerp(slab,cover*.55,lip);
        slab=lerp(slab,float3(.39,.268,.148)*pigment,inset);
        slab=lerp(slab,paint,.87*ribbon*patina);
        // Expansion plates fastened through the wider structural slabs.
        float span=Period(road.y+1.64,19.68);
        float strap=LineAt(span,.153,stepZ);
        float stud=length(float2(Period(road.x,.37),span-.092));
        float pin=LineAt(stud,.024,max(stepX,stepZ))*detail;
        float3 bar=cover*1.27+float3(.46,.284,.107)*pin;
        bar*=1-.82*LineAt(span,.026,stepZ);
        slab=lerp(slab,bar,strap);
        // Ivory tick marks alongside the gutters indicate whole and half metres.
        float tape=LineAt(edge-1.19,.045+.065*step(Period(road.y,1),.20),stepX)*LineAt(Period(road.y,.5),.029,stepZ);
        slab=lerp(slab,float3(.76,.654,.47),tape*detail*patina);
        float3 light=ambient*(.64+.43*open)+half3(.99,.86,.65)*lit*open;
        float gleam=pow(saturate(dot(n,normalize(sun+eye))),28);
        color=slab*light+float3(.215,.176,.128)*gleam*open*(.21+max(max(lip,drain),strap));
        color+=half3(.11,.143,.17)*fresnel*(.45+.42*open);
     }
     if(_FinishKind>.5&&range<218&&i.course.z<=0)color*=KeelFinish(i.world,n,i.tint,range,eye);
     half air=1-exp(-range*lerp(.000115,.000029,smoothstep(210,2000,_WorldSpaceCameraPos.y)));
     color=lerp(color,half3(.40,.57,.67),air);
     color=YardLit(BasinSightline(color,i.world));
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
