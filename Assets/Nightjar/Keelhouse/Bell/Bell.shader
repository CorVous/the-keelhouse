Shader "Nightjar/Chandler" {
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
 #include "Assets/Nightjar/DeckGrain.cginc"
 sampler2D _Stain,_MainTex,_Bench,_Field,_Feet;
 float4 _Map,_Dock;
 float _Finish;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 u:TEXCOORD1;half3 n:TEXCOORD2;half3 local:TEXCOORD3;half4 c:COLOR;float4 deck:TEXCOORD6;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.u=v.p.xyz/_Map.x;
    f.n=UnityObjectToWorldNormal(v.n);f.local=v.n;f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    f.clip=UnityObjectToClipPos(v.p);f.deck=v.deck;return f;
 }
 float obscured(float2 uv,float h){return smoothstep(.085,.207,tex2D(_Bench,uv).r*21+12-h);}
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
    if(f.deck.w>40)g=DeckGrain(_MainTex,f.deck);
    float grain=dot(g,float3(.299,.587,.114))*_Map.y;
    float3 base=f.c.rgb*lerp(1,clamp(grain,.28,2.15),_Map.z);
    if(_Finish==3){
        float3 skygrain=float3(p.x*.18,p.y*.037,p.z*.18);
        if(p.x<62)skygrain*=5;
        float wear=tex2D(_Stain,skygrain.zy).r*w.x+tex2D(_Stain,skygrain.xz).r*w.y+tex2D(_Stain,skygrain.xy).r*w.z;
        float stain=tex2D(_Stain,p.xz*.041+float2(0,p.y*.13)).g;
        float green=smoothstep(.105,.224,wear*.79+.58*stain);
        float cast=saturate(.27*grain+1.66*wear);
        base=lerp(f.c.rgb*float3(.86,.57,.33),float3(.021,.153,.116),green*.79);
        base*=.345+1.21*cast;
        base+=float3(.062,.026,.005)*smoothstep(1.1,1.72,grain);
        grain=cast;
    }
    float2 q=p.xz+float2(.42,.295)*p.y;
    float2 uv=(q-float2(30,-84)-float2(.42,.295)*16)/float2(40,30);
    float2 d=float2(.00091,.00119);
    float shadow=smoothstep(.391,.943,tex2D(_Field,(q+float2(-6,89))/float2(152,304)).r*85-17-p.y);
    if(all(uv>0)&&all(uv<1)&&p.y>12&&p.y<32){
        shadow=(2*obscured(uv,p.y)+obscured(uv+d,p.y)+obscured(uv-d,p.y)+obscured(uv+float2(d.x,-d.y),p.y)+obscured(uv+float2(-d.x,d.y),p.y))/6;
    }
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 light=lerp(float3(.16,.135,.113),float3(.59,.71,.78),.5+.5*n.y)*(1-.46*shadow);
    light+=float3(2.02,1.54,.99)*(1-shadow)*saturate(dot(sun,n));
    float3 lamp=p-float3(54.7,18.07,-65.08);
    light+=float3(5.72,2.31,.64)/(1+.62*dot(lamp,lamp));
    lamp=p-float3(43.22,1.93,-15);
    light+=float3(12.13,2.37,.24)/(1+.33*dot(lamp,lamp));
    lamp=p-float3(55,2.92,19);
    light+=float3(3.06,1.79,.55)/(1+.19*dot(lamp,lamp));
    if(abs(p.y-16)<1.51&&abs(p.z+68)<10&&abs(p.x-51)<19){
        float2 feet=tex2D(_Feet,(p.xz+float2(-51,68))/48+.5).rg;
        light*=1-.79*saturate(dot(feet,1-smoothstep(.035,.58,abs(p.y-16-float2(0,.94)))));
    }
    float rim=pow(1-saturate(dot(n,v)),4);
    float3 r=reflect(-v,n);
    float wet=1-smoothstep(.2,3.1,f.p.y+.36*grain);
    base*=1-.38*wet;
    float3 spec=float3(1.36,1.03,.53)*pow(saturate(dot(n,normalize(v+sun))),44)*(1-shadow);
    spec+=float3(.14,.2,.25)*(.31*rim+.38*smoothstep(.01,.21,r.y)+.26*pow(1-saturate(abs(r.y)),6));
    if(_Finish==3){
        float band=pow(saturate(1-abs(r.y+.12)),13);
        spec*=float3(.63,.42,.31);
        float sweeps=pow(saturate(1-abs(r.z*.63+r.x*.56-.11*grain)),8);
        spec+=float3(.72,.414,.064)*sweeps*grain*grain*(1-.79*shadow);
        spec+=float3(.28,.072,.012)*smoothstep(.32,.99,r.y)*grain;
        spec+=float3(.81,.42,.136)*band*(.146+.74*rim)*(.49+.51*grain);
        spec+=float3(.32,.18,.06)*pow(saturate(dot(n,normalize(v+sun))),7)*(1-.67*shadow);
    }
    float3 c=base*light+spec*(_Map.w+.32*wet);
    if(_Finish==6)c+=float3(3.75,.431,.026)*(.61+.35*grain);
    c=c/(1+.62*c);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*3.44);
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
