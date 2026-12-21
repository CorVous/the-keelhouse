Shader "Nightjar/Last Mat"{
 Properties{
 _MainTex("Oak",2D)="white"{}
 _Bronze("Hand beaten",2D)="white"{}
 _Linen("Sailcloth",2D)="white"{}
 _Salt("Wear",2D)="black"{}
 _Stone("Lichen",2D)="white"{}
 _Rush("Dried rush screen",2D)="white"{}
 _UseRush("Use reference weave",Float)=0
 _Field("Sun",2D)="black"{}
 _SunBounds("Sun offset and span",Vector)=(248,101,54,108)
 _SunHeight("Sun field vertical range",Float)=26
 _SunAxis("Projection axis",Vector)=(1,0,0,0)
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
 #include "Assets/Nightjar/KeelLocal.cginc"
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 float _UseRush;
 float4 _SunBounds;
 float _SunHeight;
 float4 _SunAxis;
 sampler2D _Rush,_MainTex,_Bronze,_Linen,_Salt,_Stone,_Field;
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
 float lightMap(float2 uv,float y,float2 gx,float2 gy){return smoothstep(-.175,-.043,y-(tex2Dgrad(_Field,uv,gx,gy).r*_SunHeight-4));}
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
    float2 cast=p.xz+float2(.42,.295)*p.y;
    float2 st=(float2(dot(cast,_SunAxis.xy),dot(cast,float2(-_SunAxis.y,_SunAxis.x)))+_SunBounds.xy)/_SunBounds.zw;
    float2 b=float2(.00027,0);
    float sun=1;
    float2 gx=ddx(st),gy=ddy(st);
    [branch] if(all(st>=0)&&all(st<=1))sun=(lightMap(st+b,p.y,gx,gy)+lightMap(st-b,p.y,gx,gy)+lightMap(st+b.yx,p.y,gx,gy)+lightMap(st-b.yx,p.y,gx,gy))*.25;
    float sky=n.y*.5+.5;
    float lambert=saturate(dot(n,L));
    float transmission=0;
    if(k>13.5&&k<14.5){
        float2 w=i.uv.xy;
        float bend=sin(11*w.y+w.x*5)*.185+wear*.31;
        float split=w.x*48+bend;
        float strand=floor(split);
        float variation=frac(sin(strand*31.176)*339.83);
        float ridge=sin(3.14159*frac(split));
        float join=w.y*8+.097*sin(w.x*18)+.036*cos(w.x*34);
        float t=smoothstep(.013,.054,abs(frac(join)-.5));
        float flax=tex2D(_Linen,w*float2(.33,.73)).g;
        float bleach=tex2D(_Stone,w*float2(1.83,.57)).r;
        float wgt=1-smoothstep(.22,.76,fwidth(split));
        float3 tint=lerp(float3(.76,.42,.25),float3(1,.98,.90),.29+.48*flax+.19*wear);
        float ao=.60+.38*flax+.47*bleach+.12*wear;
        float detail=(.61+.34*ridge+.26*variation-.22*(1-smoothstep(.015,.119,ridge)))*lerp(.54,1,t);
        if(_UseRush>.5){
           float3 rush=tex2D(_Rush,w).rgb;
           color*=clamp(.20+1.8*dot(rush,float3(.28,.62,.10)),.28,1.74)*(.69+.6*flax);
        }else color*=tint*ao*lerp(.93,detail,wgt);
        spec=.048;lambert=.115+.65*abs(dot(n,L));transmission=.139;
    }else if(k>11.5&&k<13.5){ spec=k>12.5?.17:.024; color*=.90+.10*sky; }else if(k>40){
        color*=clamp(DeckGrain(_MainTex,i.uv,i.acrossBoard)*2.94,.24,1.74);
        spec=.119;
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
    [branch] if(d<42)light+=YardLocal(min(.66,KeelLocalL0(p,n*.021,n,2))*saturate(1-d/42));
    // Bounce off the honey-coloured ceiling and contact under the feet and bench.
    if(p.x<-226.9 && p.x>-230.6 && abs(p.z+44)<3.08 && p.y>1.46){
        float shade=1-sun;
        light+=float3(.275,.19,.076)*shade*saturate(1.25-abs(p.y-2.61)*.78);
        if(p.y<1.6){
            float2 loom=abs(p.xz+float2(229.19,43.52))-float2(.52,.91);
            float2 bench=abs(p.xz+float2(229.16,45.39))-float2(.37,.86);
            float dist=min(length(max(loom,0)),length(max(bench,0)));
            dist=min(dist,max(0,length(p.xz+float2(227.9,44.48))-.106));
            light*=.53+.47*smoothstep(0,.25,dist);
        }
        if(abs(p.y-2.443)<.006){
           float2 tin=abs(p.xz+float2(229.06,45.42))-float2(.092,.16);
           light*=.42+.58*smoothstep(.0,.072,length(max(tin,0)));
        }
    }
    float3 rgb=color*light;
    float under=saturate((-p.y-.59)*.76);
    rgb=lerp(rgb,float3(.023,.092,.085),under*.82);
    rgb+=spec*(sun*float3(1.25,.85,.59)*pow(saturate(dot(n,h)),48)+float3(.21,.25,.28)*pow(1-saturate(dot(n,v)),4));
    if(abs(k-6)<.1&&i.col.r>.58)rgb+=YardLocal(color*float3(2.18,1.39,.64));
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
