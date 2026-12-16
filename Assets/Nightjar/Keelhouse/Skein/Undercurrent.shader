Shader "Nightjar/Undercurrent"
{
 Properties
 {
  [NoScaleOffset] _Ground("Bed contact and depth", 2D)="black"{}
  [NoScaleOffset] _Stone("Stone", 2D)="white"{}
  [NoScaleOffset] _Salt("Salt bloom", 2D)="white"{}
  [NoScaleOffset] _Grain("Structural grain", 2D)="white"{}
  [Toggle(_SILT)] _Silt("Sediment", Float)=0
 }
 SubShader
 {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass
  {
   Tags {"LightMode"="ForwardBase"}
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #pragma shader_feature_local _SILT
   #pragma target 4.5
   #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
   sampler2D _Ground, _Stone, _Salt, _Grain;
   struct App {float4 p:POSITION; float3 n:NORMAL; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Interp {float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
   Interp vert(App v)
   {
    UNITY_SETUP_INSTANCE_ID(v);
    Interp o; UNITY_INITIALIZE_OUTPUT(Interp,o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.clip=UnityObjectToClipPos(v.p);
    o.p=mul(unity_ObjectToWorld,v.p).xyz;
    o.n=UnityObjectToWorldNormal(v.n);
    o.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    return o;
   }
   half4 frag(Interp i):SV_Target
   {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p, view=_WorldSpaceCameraPos-p;
    float dist=length(view);
    view/=max(.001,dist);
    float3 n=normalize(i.n);
    n=dot(n,view)<0?-n:n;
    float depth=max(0,-p.y-.6);
    float sun=exp2(-.071*depth);
    float3 lightDir=YardBeam(normalize(float3(-.43,1,-.17)));
    float nl=saturate(dot(n,lightDir));
    float2 uv=(p.xz+float2(384,352))/float2(768,576);
    float inside=saturate((.5-max(abs(uv.x-.5),abs(uv.y-.5)))*33);
    float2 field=tex2D(_Ground,uv).rg;
    float contact=field.r*inside;
    float above=max(0,p.y+102*field.g);
    float2 st=p.xz+p.y*float2(.43,.17);
    // Broad illumination follows waves only within reach of the surface.
    float2 drift=_Time.y*float2(.044,.074);
    float2 w=.36*st;
    float2 bent=w+float2(.19,-.16)*sin(w.yx*3+drift*4)+drift;
    float2 ca=tex2D(_Salt,bent).rg-tex2D(_Salt,w.yx*.71-drift*.53).gr;
    float caustic=pow(saturate(1-abs(ca.x+.71*ca.y)*6.2),5)*(1-smoothstep(8,35,dist))*sun*sun;
    float3 col;
    #if defined(_SILT)
     // Oblique cross-bedding and stable ripples follow the basin slope.
     float2 q=mul(float2x2(.8,.6,-.6,.8),p.xz);
     float2 patch=tex2D(_Salt,q*.021).gb;
     float2 bank=tex2D(_Stone,q*.046+patch*.174).rg;
     float3 fine=tex2D(_Stone,.52*q+bank*.31).rgb;
     float phase=q.y*7.8+p.y*3.3+2.5*sin(q.x*.83+q.y*.31)+24*bank.y+21*patch.x+3.4*sin(q.y*.57-q.x*.21);
     float limit=1-smoothstep(.85,3.5,fwidth(phase));
     float sand=.5+.44*sin(phase)*limit*saturate(.06+1.75*patch.y+.5*sin(q.x*.33-q.y*.48));
     float silt=saturate(.12+bank.g*2.6+patch.r*.86+.09*sin(p.y*1.7+q.y*.4));
     float shell=smoothstep(.39,.8,patch.g+.5*fine.g);
     float3 sediment=lerp(float3(.047,.107,.099),float3(.247,.29,.206),silt);
     sediment+=shell*float3(.108,.101,.087);
     float scour=smoothstep(.06,.41,contact)*(1-smoothstep(.41,.81,contact));
     sediment=lerp(sediment,float3(.3,.276,.159),scour*.54);
     float detail=.57+.4*sand+.91*fine.g+.57*bank.g;
     float light=(.34+nl*.76)*(1+1.3*caustic);
     float3 bounce=lerp(float3(.165,.358,.39),float3(.99,1.23,1.19),sun);
     col=sediment*detail*light*bounce*(1-.85*smoothstep(.17,.93,contact));
    #else
     float3 a=abs(n);
     float3 b=a*a*a*a;
     b/=max(.001,b.x+b.y+b.z);
     float3 grain=tex2D(_Grain,p.zy*.5).rgb*b.x+tex2D(_Grain,p.xz*.5).rgb*b.y+tex2D(_Grain,p.xy*.5).rgb*b.z;
     float3 base=i.c.rgb*lerp(1,clamp(grain*6.8,.44,1.62),.56);
     float3 ambient=lerp(float3(.026,.067,.087),float3(.39,.55,.63),sun);
     float3 direct=lerp(float3(.066,.173,.183),float3(1.18,1.19,.98),sun);
     float rim=pow(1-saturate(dot(n,view)),4);
     float spec=pow(saturate(dot(n,normalize(lightDir+view))),37);
     float3 pearl=.5+.5*cos(dot(n,view)*12+grain.g*5+float3(0,2.1,4.2));
     col=base*(ambient+direct*nl*(.85+.94*caustic));
     col+=spec*float3(.38,.56,.54)*sun+rim*(.02+sun)*(.097+.115*pearl);
     if(i.c.a<.12)col=YardLocal(i.c.rgb*3);
     col*=1-.71*inside*(1-smoothstep(.0,1.8,above));
    #endif
    if(dist<38)col+=YardLocal(min(1.,LightVolumeAdditiveSH_L0(p,n*.024,n,2))*(col+.027)*saturate(1-dist/38));
    col=col/(1+.39*col);
    // The same water column lies between either surface and the eye.
    float3 veil=lerp(float3(.008,.046,.054),float3(.022,.147,.16),sun);
    float3 transmission=exp2(-dist*float3(.048,.025,.021));
    col=lerp(veil,col,transmission);
    col=YardLit(col);
    #ifdef UNITY_COLORSPACE_GAMMA
    col=LinearToGammaSpace(col);
    #endif
    return half4(col,1);
   }
   ENDCG
  }
 }
 Fallback Off
}
