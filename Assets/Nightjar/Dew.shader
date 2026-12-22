Shader "Nightjar/Dew collector"{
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
 float lightMap(float2 uv,float y){return smoothstep(-.61,-.065,y-(tex2D(_Field,uv).r*82+43));}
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
    float2 st=(p.xz+float2(.42,.295)*p.y+float2(208,-1712))/float2(393,112);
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
    }else if(k<3.5){
        bool screen=k<2.5;
        float2 meshUV=screen?i.uv.xy:i.uv.xy*float2(1,.88);
        float2 warp=float2(meshUV.x+meshUV.y,meshUV.x-meshUV.y)*(screen?7.6:14);
        float2 grid=abs(frac(warp)-.5);
        float cell=min(grid.x,grid.y);
        float focus=1-smoothstep(.11,.68,max(fwidth(warp.x),fwidth(warp.y)));
        if(screen){
            float stripe=.5+.5*cos(i.uv.x*8.98);
            color*=.83+.27*stripe+.14*cos(i.uv.y*56)*focus;
            float holes=smoothstep(.09,.245,cell);
            color*=1-.79*holes*focus;
            color*=1+(.25-cell)*1.67*focus;
            color*=.36+tex2D(_Linen,i.uv.xy*.22).r*2.46;
            transmission=.32+.38*saturate(dot(-v,L));spec=.24;
            lambert=abs(dot(n,L));
        }else{
            // Fade the thin wire silhouette with distance as individual gaps go subpixel.
            clip(.043-cell-.07*smoothstep(12,32,d));
            color*=1.2;spec=.33;
        }
    }else if(k<4.5){
        float across=abs(i.uv.x);
        float vein=abs(frac(i.uv.y*12-across*1.79)-.5);
        float tint=1-smoothstep(.012,.073,vein);
        float middle=1-smoothstep(.034,.11,across);
        float detail=saturate(1-fwidth(i.uv.y)*17);
        color*=.64+tex2D(_Linen,q*.19).r*1.91;
        color*=1+(.28*tint+.51*middle)*detail+.34*pow(saturate(across),6);
        lambert=.18+.74*abs(dot(n,L));
        spec=.12;transmission=.59*saturate(dot(-v,L))+.13;
    }else if(k<5.5){
        color*=.47+2.32*tex2D(_Stone,q*.47).r;
    }else if(k<6.5){
        spec=.15;
    }else{
        color*=.69+tex2D(_Linen,q*.39).r*3.19;
        if(k>7.5){
            float wet=frac(1.73*p.y+_Time.y*.915+sin(p.z*4));
            color+=float3(.17,.36,.42)*pow(saturate(1-wet),8);
        }
        spec=.08;
    }
    float3 light=lerp(float3(.12,.19,.224),float3(.51,.649,.744),sky)*(.58+.42*sun);
    light+=float3(1.27,1,.642)*(sun*lambert+transmission);
    if(d<42)light+=YardLocal(min(.66,LightVolumeAdditiveSH_L0(p,n*.021,n,2))*saturate(1-d/42));
    float3 rgb=color*light;
    // Lamps on the two shaded worktables have short pools of reflected light.
    if(d<24){
        float3 nearBench=float3(p.x+37.4,p.y-83.51,abs(p.z-1726)-3.32);
        float3 nearSink=float3(abs(p.x+163.4)-4.23,p.y-59.84,p.z-1768.15);
        float3 loc=dot(nearSink,nearSink)<dot(nearBench,nearBench)?nearSink:nearBench;
        rgb+=color*float3(1.05,.54,.18)*(.21+.79*saturate(dot(n,-normalize(loc))))/(.43+dot(loc,loc))*saturate(1-d/24);
    }
    rgb+=spec*(sun*float3(1.25,.85,.59)*pow(saturate(dot(n,h)),48)+float3(.21,.25,.28)*pow(1-saturate(dot(n,v)),4));
    if(abs(k-6)<.1&&i.col.r>.58)rgb+=YardLocal(color*float3(2.18,1.39,.64));
    rgb=lerp(rgb,float3(.23,.39,.48),1-exp(-d*.00029));
    rgb=YardLit(rgb);
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return half4(rgb,1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
