Shader "Nightjar/Red Fen"{
 Properties{
 _MainTex("Oak",2D)="white"{}
 _Bronze("Hand beaten",2D)="white"{}
 _Linen("Linen",2D)="white"{}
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
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 sampler2D _MainTex,_Bronze,_Linen,_Salt,_Field;
 struct Input{float4 pos:POSITION;float3 norm:NORMAL;float4 color:COLOR;float4 uv:TEXCOORD3;float4 anchor:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half3 col:COLOR;float4 uv:TEXCOORD2;float4 anchor:TEXCOORD3;UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.pos).xyz;o.n=UnityObjectToWorldNormal(a.norm);
    if(abs(a.uv.w-2)<.1){
       float gust=sin(dot(o.p.xz,float2(.25,.072))-_Time.y*1.81)+.34*sin(.8*o.p.z-_Time.y*2.43+a.uv.y*.41);
       float bend=a.uv.x*(.14+.111*gust);
       o.p.xz+=float2(1,.34)*bend;
       o.p.y-=.31*bend*bend;
    }
    o.clip=UnityWorldToClipPos(o.p);o.uv=a.uv;o.col=GammaToLinearSpace(a.color.rgb);o.anchor=a.anchor;
    return o;
 }
 float lightMap(float2 uv,float y){return smoothstep(-.23,-.035,y-(tex2D(_Field,uv).r*12-3));}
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
    float2 st=(p.xz+float2(.42,.295)*p.y+float2(280,82))/float2(244,164);
    float2 b=float2(.00043,0);
    float sun=p.z < -83?.37:(lightMap(st+b,p.y)+lightMap(st-b,p.y)+lightMap(st+b.yx,p.y)+lightMap(st-b.yx,p.y))*.25;
    float sky=n.y*.5+.5;
    float diffuse=saturate(dot(n,L));
    if(k>40){
        color*=clamp(DeckGrain(_MainTex,i.uv)*2.75,.24,1.55);
    }else if(k<.5){
        color*=clamp(tex2D(_MainTex,q*float2(.39,.84)).rgb*2.65,.38,1.45);
    }else if(k<1.5){
        color*=clamp(.48+tex2D(_Linen,q*.29).r*2.3+wear*.7,.31,1.53);
        spec=.37*(1-smoothstep(-.62,-.34,p.y+wear*.15));
    }else if(k<2.5){
        diffuse=.4+.38*abs(dot(n,L))+.33*saturate(dot(-v,L));
        float plume=step(2,i.uv.z);
        float blade=i.uv.z-4*plume;
        float fine=saturate(1-fwidth(blade)*1.7);
        float midrib=1-smoothstep(.021,.105,abs(blade));
        float grain=sin(31*blade+p.y*1.4);
        float seed=sin(p.y*108-abs(blade)*6.3);
        color*=.87+fine*lerp(.21*midrib+.086*grain,.24*seed+.063*grain,plume);
        sky=.54+.28*i.uv.x;spec=.014;
        sun=.42+.58*sun;
    }else if(k<3.5){
        color*=.66+tex2D(_Bronze,q*.79).g*2.68;spec=.62;
        color=lerp(color,float3(.061,.174,.125),smoothstep(.12,.42,wear)*.69);
    }else if(k<4.5){
        color*=clamp(.69+tex2D(_Linen,q*.824).r*1.83,.62,1.53);
        float t=p.z*173+sin(p.x*6+p.y);
        color*=1+.19*cos(t)*saturate(1-fwidth(t)*.32);
    }else if(k<5.5){
        spec=.54;color*=1-.31*wear;
    }else{spec=.138;}
    float3 light=lerp(float3(.15,.25,.273),float3(.545,.635,.74),sky)*(.71+.29*sun);
    light+=float3(1.23,1.01,.708)*sun*diffuse;
    if(d<35)light+=YardLocal(min(.66,LightVolumeAdditiveSH_L0(p,n*.021,n,2))*saturate(1-d/35));
    float3 rgb=color*light;
    rgb+=spec*(sun*float3(1.25,.85,.59)*pow(saturate(dot(n,h)),48)+float3(.21,.25,.28)*pow(1-saturate(dot(n,v)),4));
    rgb*=.59+.41*smoothstep(-.66,-.26,p.y+wear*.23);
    rgb=lerp(rgb,float3(.23,.39,.48),1-exp(-d*.000119));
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
