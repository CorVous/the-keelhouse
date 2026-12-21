Shader "Nightjar/Second Wash"{
 Properties{
 _MainTex("Oak",2D)="white"{}
 _Bronze("Hand beaten",2D)="white"{}
 _Linen("Sailcloth",2D)="white"{}
 _Salt("Wear",2D)="black"{}
 _Stone("Lichen",2D)="white"{}
 _Field("Sun",2D)="black"{}
 [Toggle(_SOUNDING_ROOM)] _SoundingRoom("Dry inspection room", Float)=0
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
 #pragma shader_feature_local _SOUNDING_ROOM
 sampler2D _MainTex,_Bronze,_Linen,_Salt,_Stone,_Field;
 struct Input{float4 pos:POSITION;float3 norm:NORMAL;float4 color:COLOR;float4 uv:TEXCOORD3;float4 anchor:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half3 col:COLOR;float4 uv:TEXCOORD2;float4 anchor:TEXCOORD3;float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.pos).xyz;o.n=UnityObjectToWorldNormal(a.norm);
    if(abs(a.uv.w-9)<.1){
        float t0=a.uv.x;
        float gust=.053*sin(dot(o.p.xz,float2(.43,.29))-1.25*_Time.y)+.018*sin(_Time.y*3.13+a.uv.z);
        o.p.xyz+=float3(.7,.28,.37)*gust*t0*t0;
    }
    o.clip=UnityWorldToClipPos(o.p);o.uv=a.uv;o.acrossBoard=frac(a.uv.y/64)*64;o.col=GammaToLinearSpace(a.color.rgb);o.anchor=a.anchor;
    return o;
 }
 float lightMap(float2 uv,float y){return smoothstep(-.365,-.065,y-(tex2D(_Field,uv).r*62-4));}
 half4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p,v=_WorldSpaceCameraPos-p;float d=length(v);v/=max(d,.0001);
    float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
    float3 a=abs(n),color=i.col;
    float2 q=a.y>max(a.z,a.x)?p.xz:a.x>a.z?p.zy:p.xy;
    float k=abs(i.uv.w-21)<.1?1:i.uv.w;
    float wear=tex2D(_Salt,q*.431).r;
    float spec=.044;
    float3 L=YardBeam(normalize(float3(-.42,1,-.295))),h=normalize(L+v);
    float2 st=(p.xz+float2(.42,.295)*p.y+float2(-878,1545))/float2(320,384);
    float2 b=float2(.00027,0);
    float sun=(lightMap(st+b,p.y)+lightMap(st-b,p.y)+lightMap(st+b.yx,p.y)+lightMap(st-b.yx,p.y))*.25;
    if(any(st<0)||any(st>1))sun=1;
    float sky=n.y*.5+.5;
    float lambert=saturate(dot(n,L));
    float transmission=0;
    if(k>40){
        color*=clamp(DeckGrain(_MainTex,i.uv,i.acrossBoard)*2.94,.24,1.74);
        spec=.119;
        // Flush strips of grit in pitch. Leave the fasteners and water paths clear.
        float footprint=fwidth(i.uv.y);
        if(abs(k-41)<.1 && abs(i.uv.z-3.49)<.045 && a.y<.994 && d<16){
            float along=min(i.uv.x,i.uv.z-i.uv.x);
            float across=abs(frac(i.uv.y)-.5);
            float groove=abs(across-.21);
            float aa=max(.006,.56*footprint);
            float pitch=1-smoothstep(.044-aa,.044+aa,groove);
            float runoff=smoothstep(.24,.265,along)*smoothstep(.022,.041,abs(along-.89));
            float mask=pitch*runoff*(1-smoothstep(.05,.18,footprint))*(1-smoothstep(8,16,d));
            color=lerp(color,color*.27+float3(.04,.046,.04)*wear,mask);
            spec*=1-.82*mask;
        }
    }else if(k<.5){
        color*=clamp(tex2D(_MainTex,q*float2(.39,.84)).rgb*2.65,.38,1.45);
    }else if(k<1.5){
        spec=.49;
        float3 verdigris=tex2D(_Bronze,q*.7).rgb;
        float grit=tex2D(_Stone,q*2.3).g;
        float streak=tex2D(_Salt,q*float2(2.9,.25)).r;
        color*=clamp(.24+verdigris.g*2.55+grit*.55,.35,1.45);
        float copper=smoothstep(.36,.57,streak*.49+grit*.67+.17*wear);
        color=lerp(color,float3(.214,.081,.032),copper*.58);
        color+=float3(.061,.089,.058)*smoothstep(.51,.69,grit);
        spec*=.38+.59*grit;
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
    }else if(k<4.5||abs(k-9)<.1){
        float2 weave=dot(i.uv.xy,i.uv.xy)>.00001?i.uv.xy:q;
        float flax=tex2D(_Linen,weave*.59).g;
        float clouds=tex2D(_Stone,weave*.137).r;
        float drag=tex2D(_Salt,weave*float2(.2,1.6)).r;
        color*=clamp(.03+flax*1.42+clouds*.56,.36,1.117);
        color*=lerp(1,float3(.73,.51,.39),smoothstep(.23,.47,drag+clouds*.24));
        if(i.uv.w<4.5&&dot(i.uv.xy,i.uv.xy)>.00001){
            float crossSeam=abs(frac(weave.x*.42+.13)-.5);
            float bite=step(.4,frac(weave.y*16))*(1-smoothstep(.002,.006,crossSeam));
            color*=1-.3*(1-smoothstep(.003,.013,crossSeam))-.32*bite*saturate(1-d*.032);
        }
        color*=.79+.29*tex2D(_Linen,weave*2.42).g+.13*wear;
        float seam=abs(frac(weave.y/2.75+.5)-.5);
        if(k<4.5&&dot(i.uv.xy,i.uv.xy)>.00001)color*=.8+.2*smoothstep(.005,.021,seam);
        lambert=.18+.77*abs(dot(n,L));
        spec=.06;transmission=.31*saturate(dot(-v,L))+.253;
    }else if(k<5.5){
        color*=.59+2.39*tex2D(_Stone,q*.35).r;
    }else if(k<6.5){spec=.17;}
    else if(k<7.5){spec=.32;color*=.78+wear*.81;}
    else if(abs(k-10)<.1){
        float facet=dot(n,v);
        color*=.67+.32*smoothstep(-.78,.63,sin(p.y*223+wear*7))*saturate(1-d*.13)+.23*saturate(d*.13);
        color+=.074*(.5+.5*cos(float3(.3,2.41,4.57)+facet*9+wear*4+p.y*15));
        spec=.29;
    }
    else{spec=.092;color*=.74+wear;}
    float3 light=lerp(float3(.12,.19,.224),float3(.51,.649,.744),sky)*(.58+.42*sun);
    light+=float3(1.24,.96,.62)*(sun*lambert+transmission);
    light+=float3(.33,.15,.053)*(1-sun)*smoothstep(1.7,3.5,p.y);
    light+=float3(.056,.165,.181)*saturate(.52-.5*n.y)*exp(-abs(p.y+.61)*.19);
    if(d<42)light+=YardLocal(min(.66,LightVolumeAdditiveSH_L0(p,n*.021,n,2))*saturate(1-d/42));
    float3 rgb=color*light;
    float under=saturate((-p.y-.59)*.76);
    #ifdef _SOUNDING_ROOM
    // Only the dry side of the pressure case. A swimmer still sees the
    // hull through water. Keep the long optical path through each window.
    float run=-1444.2-p.z;
    float floorY=.329-saturate(run/13.)*6.;
    float eyeRun=-1444.2-_WorldSpaceCameraPos.z;
    float eyeAbove=_WorldSpaceCameraPos.y-(.329-saturate(eyeRun/13.)*6.);
    bool inRoom=eyeRun>=-.02 && eyeRun<18.32 && eyeAbove>-.19 && eyeAbove<3.10 &&
       abs(_WorldSpaceCameraPos.x-998.)<(eyeRun<13.?1.32:2.65);
    bool interior=run>=-.12 && run<=18.28 && p.y>floorY-.15 && p.y<floorY+3.09 &&
       abs(p.x-998.)<(run<12.88?1.27:2.56);
    if (interior) {
       // The seven successive lamps along the handrail, then the two on
       // the seat wall. Nearest lamp and a soft fill for brass and wood.
       float station=clamp(round(run/2.2)*2.2,.14,12.91);
       float3 v1=float3(996.996,2.819-station*(6./13.),-1444.2-station)-p;
       float3 v2=float3(995.72,-3.801,-1444.2-(run<15.625?14.12:17.13))-p;
       float3 toLamp=dot(v1,v1)<dot(v2,v2)?v1:v2;
       float r2=dot(toLamp,toLamp);
       float bounce=(.20+.80*saturate(dot(n,toLamp)*rsqrt(.025+r2)))/(.55+r2);
       rgb=color*(light*.58+YardLocal(float3(.032,.043,.055)+float3(1.68,.87,.32)*bounce));
       under=0.;
    }
    #endif
    rgb=lerp(rgb,float3(.023,.092,.085),under*.82);
    rgb+=spec*(sun*float3(1.25,.85,.59)*pow(saturate(dot(n,h)),48)+float3(.21,.25,.28)*pow(1-saturate(dot(n,v)),4));
    // Wet-trade bronze carries a static pool from its nearest real lamp.
    // Keep this term local to the substrate, before sightline extinction.
    if(abs(i.uv.w-21)<.1)
       rgb+=YardLocal((color+.064)*float3(.94,.78,.52)*i.uv.y);

    if(abs(k-6)<.1&&i.col.r>.58)rgb+=YardLocal(color*float3(2.18,1.39,.64));
    rgb=lerp(rgb,float3(.23,.39,.48),1-exp(-d*.00046));
    #ifdef _SOUNDING_ROOM
    if(inRoom&&interior)rgb=YardLit(rgb);
    else
    #endif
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
