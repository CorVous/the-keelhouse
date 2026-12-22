Shader "Nightjar/Cloth district"{
 Properties{
 _Return("Existing finish",Float)=0
 _Base("Original colour",Color)=(1,1,1,1)
 _MainTex("Oak",2D)="white"{}
 _Bronze("Hand beaten",2D)="white"{}
 _Linen("Linen",2D)="white"{}
 _Plaster("Chalk",2D)="white"{}
 _Salt("Wear",2D)="black"{}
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
 float _Return;
 float4 _Base;
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 sampler2D _MainTex,_Bronze,_Linen,_Plaster,_Salt,_Field;
 struct Input{float4 pos:POSITION;float3 norm:NORMAL;float4 color:COLOR;float4 uv:TEXCOORD3;float4 anchor:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half3 col:COLOR;float4 uv:TEXCOORD2;float4 anchor:TEXCOORD3;float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.pos).xyz;o.n=UnityObjectToWorldNormal(a.norm);
    o.clip=UnityObjectToClipPos(a.pos);o.uv=a.uv;o.acrossBoard=frac(a.uv.y/64)*64;o.col=GammaToLinearSpace(a.color.rgb);o.anchor=a.anchor;
    return o;
 }
 float lightMap(float2 uv,float y){return smoothstep(-.23,-.035,y-(tex2D(_Field,uv).r*13+3));}
 half4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p,v=_WorldSpaceCameraPos-p;float d=length(v);v/=max(d,.0001);
    float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
    float3 a=abs(n),color=i.col;
    float2 q=a.y>max(a.z,a.x)?p.xz:a.x>a.z?p.zy:p.xy;
    float k=i.uv.w;
    if(_Return>.5){k=_Return-1;color=_Base.rgb;}
    float wear=tex2D(_Salt,q*.431).r;
    float spec=.046;
    if(k>40){
        color*=clamp(DeckGrain(_MainTex,i.uv,i.acrossBoard)*2.75,.24,1.55);
    }else if(k>7.5){
        color*=clamp(tex2D(_MainTex,q*float2(.39,.84)).rgb*2.6,.38,1.41);
    }else if(k<.5){
        float plaster=tex2D(_Plaster,q*.445).r;
        color*=clamp(.34+plaster*1.4,.45,1.35);
    }else if(k<1.5){
        float alloy=tex2D(_Bronze,q*.79).g;
        color*=.56+alloy*2.68;spec=.78;
        color=lerp(color,float3(.061,.174,.125),smoothstep(.12,.42,wear)*.85);
    }else if(k<2.5){
        float cloth=tex2D(_Linen,q*.824).r;
        color*=clamp(.69+cloth*1.83,.62,1.53);
        float2 fibre=q*float2(163,137);
        color*=1+.107*cos(fibre.x*6.283)*cos(fibre.y*6.283)*saturate(1-3*fwidth(fibre.x));
    }else if(k<3.5){
        spec=.42;color*=1-.36*wear;
    }else if(k<4.5){
        float2 weave=float2(q.x+q.y,q.x-q.y)*10;
        float2 net=abs(frac(weave)-.5);
        clip(.057-min(net.x,net.y));
    }else if(k<5.5){
        color*=clamp(.69+tex2D(_Linen,q*.61).r*1.62,.62,1.5);
        float2 pt=abs(frac(q*float2(5.4,3.75))-.5);
        float ring=abs(length(pt)-.29);
        float ikat=abs(abs(pt.x*.7+pt.y)-.422);
        float needle=min(abs(pt.x-.149),abs(pt.y-.27));
        float style=fmod(abs(floor(i.anchor.x*.133)),3);
        float motif=1-smoothstep(.034,.059,style<.5?min(ring,abs(pt.x+pt.y-.22)):style<1.5?ikat:needle);
        color=lerp(color,float3(.94,.78,.52),motif*.82*saturate(1-fwidth(q.x)*15));
    }else if(k<6.5){spec=.05;}else{spec=.28;}
    float3 L=YardBeam(normalize(float3(-.42,1,-.295))),h=normalize(L+v);
    float2 st=(p.xz+float2(.42,.295)*p.y+float2(55,-75))/float2(139,92);
    float2 b=float2(.00038,0);
    float sun=(lightMap(st+b,p.y)+lightMap(st-b,p.y)+lightMap(st+b.yx,p.y)+lightMap(st-b.yx,p.y))*.25;
    float sky=n.y*.5+.5;
    float3 delta=i.anchor.xyz-p;
    float3 toLamp=normalize(delta);
    float power=_Return>.5?0:i.anchor.w/(.31+dot(delta,delta));
    float3 lit=float3(1,.49,.164)*power;
    float3 light=lerp(float3(.15,.25,.273),float3(.545,.635,.74),sky)*(.64+.36*sun);
    light+=lit*(.18+.84*saturate(dot(n,toLamp)));
    light+=float3(1.23,1.01,.708)*sun*saturate(dot(n,L));
    if(_Return>.5){
        float3 bounce=LightVolumeSH_L0(p,n*.021,n,2);
        light=max(min(bounce,1.48),lerp(float3(.14,.21,.23),float3(.61,.67,.74),sky))+.18*saturate(dot(n,L));
    }else if(d<35)light+=YardLocal(min(.66,LightVolumeAdditiveSH_L0(p,n*.021,n,2))*saturate(1-d/35));
    float3 rgb=color*light;
    rgb+=spec*(lit*.53*pow(saturate(dot(n,normalize(v+toLamp))),35)+sun*float3(1.25,.85,.59)*pow(saturate(dot(n,h)),48)+float3(.21,.25,.28)*pow(1-saturate(dot(n,v)),4));
    if(k>5.5&&k<6.5)rgb+=color*1.65;
    rgb*=.69+.31*smoothstep(5,5.4,p.y+wear*.19);
    rgb=lerp(rgb,float3(.23,.39,.48),1-exp(-d*.000119));
    rgb=YardLit(BasinSightline(rgb,p));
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
