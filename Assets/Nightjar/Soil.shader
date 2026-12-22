Shader "Nightjar/First Soil"{
 Properties{
 _MainTex("Oak",2D)="white"{}
 _Bronze("Hand beaten",2D)="white"{}
 _Linen("Leaf litter",2D)="white"{}
 _Salt("Wear",2D)="black"{}
 _Stone("Lichen",2D)="white"{}
 _Field("Sun",2D)="black"{}
 }
 SubShader{
 Tags{"RenderType"="Opaque"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Assets/Nightjar/DeckGrain.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 sampler2D _MainTex,_Bronze,_Linen,_Salt,_Stone,_Field;
 struct Input{float4 pos:POSITION;float3 norm:NORMAL;float4 color:COLOR;float4 uv:TEXCOORD3;float4 anchor:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half3 col:COLOR;float4 uv:TEXCOORD2;float4 anchor:TEXCOORD3;float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.pos).xyz;o.n=UnityObjectToWorldNormal(a.norm);
    if(abs(a.uv.w-4)<.1){
        float t0=a.uv.y;
        float gust=.053*sin(dot(o.p.xz,float2(.43,.29))-1.25*_Time.y)+.018*sin(_Time.y*3.13+a.uv.z);
        o.p.xyz+=float3(.7,.28,.37)*gust*t0*t0;
    }
    o.clip=UnityWorldToClipPos(o.p);o.uv=a.uv;o.acrossBoard=frac(a.uv.y/64)*64;o.col=GammaToLinearSpace(a.color.rgb);o.anchor=a.anchor;
    return o;
 }
 float lightMap(float2 uv,float y){return smoothstep(-.147,-.013,y-(tex2D(_Field,uv).r*22-3));}
 half4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p,v=_WorldSpaceCameraPos-p;float d=length(v);v/=max(d,.0001);
    float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
    float3 a=abs(n),color=i.col;
    float2 q=a.y>max(a.z,a.x)?p.xz:a.x>a.z?p.zy:p.xy;
    float k=i.uv.w;
    float wear=tex2D(_Salt,q*.431).r;
    float spec=.044;
    float3 L=YardBeam(normalize(float3(-.42,1,-.295))),h=normalize(L+v);
    float2 st=(p.xz+float2(.42,.295)*p.y+float2(-638,618))/float2(144,144);
    float2 b=float2(.00027,0);
    float sun=(lightMap(st+b,p.y)+lightMap(st-b,p.y)+lightMap(st+b.yx,p.y)+lightMap(st-b.yx,p.y))*.25;
    float sky=n.y*.5+.5;
    float lambert=saturate(dot(n,L));
    float transmission=0;
    if(k>40){
        color*=clamp(DeckGrain(_MainTex,i.uv,i.acrossBoard)*2.94,.24,1.74);
        spec=.119;
    }else if(k<.5){
        color*=clamp(tex2D(_MainTex,q*float2(.39,.84)).rgb*2.65,.38,1.45);
    }else if(k<1.5){
        spec=.49;
        color*=.63+tex2D(_Bronze,q*.69).g*2.47;
        color=lerp(color,float3(.061,.174,.125),smoothstep(.11,.46,wear)*.7);
    }else if(k<2.5){
        float grit=tex2D(_Stone,q*.83).g;
        float bands=tex2D(_Salt,p.xz*.14+float2(.08,.03)*grit).r;
        color*=.49+grit*1.68+bands*.52;
        float wet=1-smoothstep(-.52,.09,p.y+grit*.21);
        color*=lerp(1,.68,wet);spec=.027+.54*wet;
        float sediment=sin(38*p.y+bands*6+grit*3);
        color*=1+.063*sediment;
        n=normalize(n+float3(grit-.34,0,bands-.37)*.23);
        lambert=saturate(dot(n,L));
    }else if(k<3.5){
        spec=.23;
        color*=.66+tex2D(_Bronze,q*.51).g*2.99;
        float edge=1-smoothstep(.012,.048,min(i.uv.x,1-i.uv.x));
        color+=edge*float3(.079,.031,.004);
        color=lerp(color,float3(.027,.189,.148),.34*smoothstep(.41,.71,wear));
    }else if(k<4.5){
        color*=.65+tex2D(_Linen,q*.58).r*2.46;
        lambert=.18+.77*abs(dot(n,L));
        spec=.18;transmission=.48*saturate(dot(-v,L))+.11;
    }else if(k<5.5){
        color*=.59+2.39*tex2D(_Stone,q*.35).r;
    }else if(k<6.5){spec=.17;}
    else if(k<7.5){spec=.32;color*=.78+wear*.81;}
    else{spec=.092;color*=.74+wear;}
    float3 light=lerp(float3(.12,.19,.224),float3(.51,.649,.744),sky)*(.58+.42*sun);
    light+=float3(1.27,1,.642)*(sun*lambert+transmission);
    if(d<42)light+=YardLocal(min(.66,LightVolumeAdditiveSH_L0(p,n*.021,n,2))*saturate(1-d/42));
    float3 rgb=color*light;
    float under=saturate((-p.y-.59)*.76);
    rgb=lerp(rgb,float3(.023,.092,.085),under*.82);
    rgb+=spec*(sun*float3(1.25,.85,.59)*pow(saturate(dot(n,h)),48)+float3(.21,.25,.28)*pow(1-saturate(dot(n,v)),4));
    if(abs(k-6)<.1&&i.col.r>.58)rgb+=YardLocal(color*float3(2.18,1.39,.64));
    // A colony follows wet stone and the pale feeding rims in the Gills.
    // Reuse the artist's vertex pigments and the salt texture at both LODs.
    float cold = _Udon_KeelWatch.y * smoothstep(1410,1520,p.z) * (1-smoothstep(2570,2650,p.z));
    float mineral = smoothstep(.092,.25,i.col.g) * saturate(n.y * 1.6) * (1-step(.1,abs(k-2)));
    float lips = smoothstep(.39,.61,i.col.g) * (1-step(.1,abs(k-4)));
    float fleck = smoothstep(.13,.56,wear);
    float3 spoor = mineral*float3(.014,.042,.046)*(.52+.85*fleck);
    spoor += lips*lerp(float3(.042,.23,.29),float3(.29,.13,.036),smoothstep(.61,.84,i.col.r))*(.56+fleck);
    rgb+=YardLocal(spoor*cold*(1-smoothstep(60,358,d)));
    rgb=lerp(rgb,float3(.23,.39,.48),1-exp(-d*.00046));
    rgb=YardLit(BasinSightline(rgb,p));
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return half4(rgb,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
}
