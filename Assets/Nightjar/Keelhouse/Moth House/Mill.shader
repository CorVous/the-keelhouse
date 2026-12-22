Shader "Nightjar/Mulberry" {
 Properties{
 _MainTex ("Material",2D)="white"{}
 _Pitch ("Pitch",Float)=62
 _Feet ("Workshop",2D)="black"{}
 _Field ("Shade",2D)="black"{}
 _Map ("Scale gain amount metal",Vector)=(1,1,1,0)
 _Kind ("Surface",Float)=0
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
 #pragma target 4.5
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 sampler2D _MainTex,_Field,_Feet;
 float _Pitch;
 float _Kind;
 float4 _Map;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 pos:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;float3 local:TEXCOORD2;half3 localN:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.clip=UnityObjectToClipPos(v.p);f.pos=mul(unity_ObjectToWorld,v.p).xyz;
    f.local=v.p.xyz;f.localN=v.n;f.n=UnityObjectToWorldNormal(v.n);f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);return f;
 }
 float cover(float2 uv,float h){
    return smoothstep(.13,.43,tex2D(_Field,uv).r*52-6-h);
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos-float3(1548,146.62,871),n=normalize(f.n),v=_WorldSpaceCameraPos-f.pos;
    float dist=length(v);v/=max(.001,dist);n*=dot(n,v)<0?-1:1;
    float3 w=pow(abs(_Kind==1?f.localN:n),9);w/=max(.001,w.x+w.y+w.z);
    float3 a=(_Kind==1?f.local:p)/_Map.x;
    if(_Kind==7)a.x*=1.39;
    if(_Kind==2){a=f.local/_Map.x;w=float3(0,1,0);}
    half3 grain=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    half3 base=f.c.rgb*lerp(1,clamp(grain*_Map.y,.24,2.17),_Map.z);
    float2 uv=(p.xz+float2(.42,.295)*p.y+63)/126;
    float2 px=float2(.000651,.000651);
    float shade=(cover(uv,p.y)*2+cover(uv+px,p.y)+cover(uv-px,p.y)+cover(uv+float2(-px.x,px.y),p.y)+cover(uv+float2(px.x,-px.y),p.y))/6;
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 sky=lerp(float3(.14,.115,.165),float3(.53,.48,.55),.5+.5*n.y);
    float3 key= float3(1.87,1.04,.48);
    float3 light=sky*(1-.5*shade)+key*saturate(dot(n,sun))*(1-shade);
    float3 lamp=p-float3(-1.45,2.67,-7);
    light+=float3(3,1.36,.58)/(1+.26*dot(lamp,lamp));
    lamp=p-float3(5,2.26,12);
    light+=float3(3,1.22,.38)/(1+.34*dot(lamp,lamp));
    light+=float3(.49,.167,.047)*exp2(-.13*abs(p.x+8))*(1-smoothstep(11,18,abs(p.z+6)));
    float rim=pow(1-saturate(dot(n,v)),4);
    float3 spec=float3(.93,.66,.37)*pow(saturate(dot(n,normalize(sun+v))),32);
    if(_Kind==7){
        float a=radians(_Pitch);
        float u=(3.0604-p.x)/(cos(a)+.42*sin(a));
        float z=p.z+6-.295*(15.62-u*sin(a));
        float inside=saturate(3*min(u,14.42-u))*saturate((13.4-abs(z)-u*.135)*3);
        float stripe=pow(saturate(abs(cos(1.047*(z-u*.29)))),35);
        float pool=exp2(-.063*abs(p.x+8))*(1-smoothstep(8,18,abs(p.z+6)));
        light+=pool*float3(.59,.236,.054);
        light*=lerp(1,float3(.665,.39,.29)*(1-.48*stripe),inside);
        float join=1-smoothstep(.003,.021,abs(frac(p.x*3.25)-.5));
        base*=1-.54*join;
        float shine=pow(saturate(dot(n,normalize(v+float3(-.14,.25,.95)))),26);
        spec+=float3(1.14,.63,.31)*(rim*.66+shine*1.5)*grain.g;
        light+=float3(.83,.42,.21)*pool*pow(saturate(sin(p.x*1.3+p.z*.14+grain.r*.37)),6);
    }
    if(abs(p.x+4)<23.9&&abs(p.z)<23.9){
        float2 feet=tex2D(_Feet,(p.xz+float2(4,0))/48+.5).rg;
        light*=1-.77*saturate(dot(feet,1-smoothstep(.05,.75,abs(p.y-float2(0,6.2)))));
    }
    float3 c=light*base+(_Map.w*spec+sky*.043*rim);
    if(_Kind==2){
        float fibre=tex2D(_MainTex,a.xz*.15+a.zz*.061).r;
        float vein=pow(abs(sin(a.z*15+grain.g*8+sin(a.x*19)*fibre)),18);
        float through=saturate(.19+.55*abs(dot(n,sun))+.29*grain.r);
        through*=.78+.24*saturate(sin(a.z*.92)*sin(a.x*.79)+.34);
        c=base*(float3(2.55,1.57,.82)*through*(.95+fibre*.56-vein*.09));
    }
    if(_Kind==6){
        float2 q=p.xz*float2(1.7,3);
        float t=_Time.y;
        float2 j=tex2D(_MainTex,q*.44).gb;
        float r=sin(18*j.x+6*q.x+t*.6)*cos(9*q.y-1.5*t+12*j.y);
        c=float3(.079,.045,.054)+float3(.9,.47,.22)*(pow(saturate(.47+.55*r),11)+rim*.41);
    }
    if(_Kind==3)c*=.59+.34*grain.r;
    if(_Kind==8)c+=base*float3(.4,.28,.08)*saturate(.51+n.y);
    if(dist<35)c+=YardLocal(min(1.6,LightVolumeAdditiveSH_L0(f.pos,n*.025,n,2))*(base+.1)*saturate(1-dist/35));
    c=c/(1+.51*c);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*3.08);
    c=lerp(c,float3(.181,.261,.318),1-exp(-dist*.0029));
    c=YardLit(BasinSightline(c,f.pos));
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return half4(c,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
