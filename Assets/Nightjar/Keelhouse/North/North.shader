Shader "Nightjar/Rookery" {
 Properties {
 _Stain ("Stain",2D)="white"{}
 _MainTex ("Material",2D)="white"{}
 _Bench ("Bench",2D)="black"{}
 _Field ("Yard",2D)="black"{}
 _Feet ("Contact",2D)="black"{}
 _Map ("Grain and gloss",Vector)=(1,1,1,0)
 _Dock ("Origin",Vector)=(0,0,0,0)
 _Finish ("Finish",Float)=0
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
 sampler2D _Stain,_MainTex,_Bench,_Field,_Feet;
 float4 _Map,_Dock;
 float _Finish;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 u:TEXCOORD1;half3 n:TEXCOORD2;half3 local:TEXCOORD3;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    if(_Finish==10){
        float sway=sin(_Time.y*.73+v.p.x*.75+v.p.z*.4+v.p.y*.55);
        v.p.x+=.28*v.c.a*sway;v.p.z+=.14*v.c.a*cos(_Time.y*.77+v.p.y*.64+v.p.z*.57);
    }
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.u=v.p.xyz/_Map.x;
    f.n=UnityObjectToWorldNormal(v.n);f.local=v.n;f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    f.clip=UnityObjectToClipPos(v.p);return f;
 }
 float obscured(float2 uv,float h){return smoothstep(.085,.207,tex2D(_Bench,uv).r*24-7-h);}
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.p-_Dock.xyz;
    float3 v=_WorldSpaceCameraPos-f.p;
    float dist=length(v);v/=max(dist,.001);
    float3 n=normalize(f.n);n*=dot(v,n)<0?-1:1;
    float3 w=pow(abs(f.local),6);w/=max(.001,w.x+w.y+w.z);
    float3 a=f.u;
    if(_Finish==0)a.z*=.46;
    half3 g=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    float grain=dot(g,float3(.299,.587,.114))*_Map.y;
    float3 base=f.c.rgb*lerp(1,clamp(grain,.28,2.15),_Map.z);
    float2 q=p.xz+float2(.42,.295)*p.y;
    float2 uv=(q-float2(68,-32))/48;
    float2 d=float2(.00092,.00092);
    float shadow=smoothstep(.42,1.06,tex2D(_Field,(q+float2(-16,96))/192).r*100-24-p.y);
    if(all(uv>0)&&all(uv<1)&&p.y>=-6&&p.y<13)
        shadow=(2*obscured(uv,p.y)+obscured(uv+d,p.y)+obscured(uv-d,p.y)+obscured(uv+float2(d.x,-d.y),p.y)+obscured(uv+float2(-d.x,d.y),p.y))/6;
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 light=lerp(float3(.11,.157,.192),float3(.52,.64,.74),.5+.5*n.y)*(1-.48*shadow);
    light+=float3(1.96,1.64,1.17)*(1-shadow)*saturate(dot(sun,n));
    float3 lamp=p-float3(93,-1.33,-13);
    light+=float3(7.9,3.28,.68)/(1+.22*dot(lamp,lamp));
    lamp=p-float3(84,-1.64,-18);
    light+=float3(6.6,2.49,.51)/(1+.18*dot(lamp,lamp));
    lamp=p-float3(98.5,-2.34,-4.5);
    light+=float3(4.47,2.4,.83)/(1+.81*dot(lamp,lamp));
    if(abs(p.y+5)<1.52&&abs(p.z+8)<23.98&&abs(p.x-96)<23.98){
        float2 feet=tex2D(_Feet,(p.xz+float2(-96,8))/48+.5).rg;
        light*=1-.83*saturate(dot(feet,1-smoothstep(.031,.29,abs(p.y+5-float2(0,.92)))));
    }
    float wet=1-smoothstep(-3,3,p.y+grain*.18);
    float2 caust=p.xz+float2(.46,.33)*p.y;
    float t=_Time.y;
    float strip=sin(dot(caust,float2(.76,1.67))+.71*t);
    float c1=sin(3.9*caust.x+.71*t+2*strip)+sin(3*caust.y-.91*t+sin(caust.x*.87));
    float c2=sin(3.89*caust.x+.79*t+2.1*strip)+sin(3.02*caust.y-.93*t+sin(caust.x*.88));
    float beads=pow(saturate(1-.98*abs(c1)),7)+pow(saturate(1-.97*abs(c2)),8);
    light+=float3(.53,2.38,2.61)*wet*beads*(1-.64*shadow)*smoothstep(83,104,p.x);
    float rim=pow(1-saturate(dot(n,v)),4);
    float3 r=reflect(-v,n);
    base*=1-.31*wet;
    float3 spec=float3(1.42,1.24,.89)*pow(saturate(dot(n,normalize(v+sun))),57)*(1-shadow);
    spec+=float3(.24,.52,.66)*(.61*rim+.31*smoothstep(-.1,.3,r.y)+.26*pow(1-saturate(abs(r.y)),6));
    if(_Finish==7&&p.y< -4.93&&p.y> -5.13)base*=.43+.33*saturate(grain);
    float3 c=base*light+spec*(_Map.w+.18*wet);
    if(_Finish==3)c+=base*(.22+.76*rim)+pow(saturate(dot(n,normalize(v+sun))),18)*.51;
    if(_Finish==6)c+=YardLocal(float3(3.3,1.54,.36));
    if(_Finish==10)c+=base*float3(.47,1.36,.72);
    float shore=124-17*(1-smoothstep(7,32,abs(p.z)))-.81*sin(.31*p.z)*(1-smoothstep(8,30,abs(p.z)));
    bool sea=(p.z< -32||p.z>36||p.x<72||p.x>shore)&&p.y< -.56;
    if(sea){
        c*=float3(.33,.88,1.09);
        float depth=max(0,-.6-p.y);
        c=lerp(c,float3(.004,.204,.24),1-exp(-.078*depth-.025*dist));
    }
    c=c/(1+.62*c);
    if(f.c.a<.12&&_Finish!=10)c=YardLocal(f.c.rgb*3.44);
    c=lerp(c,float3(.19,.286,.339),1-exp(-dist*.00165));
    c=YardLit(BasinSightline(c,f.p));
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
