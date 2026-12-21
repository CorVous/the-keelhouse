Shader "Nightjar/Low Road"{
 Properties{
 _MainTex("Oak",2D)="white"{}
 _Bronze("Rollers",2D)="white"{}
 _Enamel("Float paint",2D)="white"{}
 _Salt("Salt",2D)="black"{}
 _Indigo("Twill",2D)="white"{}
 _Coral("Earthenware",2D)="white"{}
 _Field("Sun",2D)="black"{}
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Assets/Nightjar/DeckGrain.cginc"
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 sampler2D _MainTex,_Bronze,_Enamel,_Salt,_Indigo,_Coral,_Field;
 struct Input{float4 position:POSITION;float3 normal:NORMAL;float4 color:COLOR;float4 uv:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Varying{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half3 pigment:COLOR;float4 uv:TEXCOORD2;float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO};
 Varying vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Varying o;UNITY_INITIALIZE_OUTPUT(Varying,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.position).xyz;o.n=UnityObjectToWorldNormal(a.normal);
    o.uv=a.uv;o.acrossBoard=frac(a.uv.y/64)*64;o.pigment=GammaToLinearSpace(a.color.rgb);
    o.clip=UnityObjectToClipPos(a.position);return o;
 }
 float exposed(float2 uv,float y){return 1-smoothstep(.052,.17,tex2D(_Field,uv).r*10-3-y);}
 half4 frag(Varying i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p,v=_WorldSpaceCameraPos-p;float d=length(v);v/=max(d,.0001);
    float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
    float3 a=abs(n),col=i.pigment;
    float2 q=a.y>max(a.z,a.x)?p.xz:a.x>a.z?p.zy:p.xy;
    float kind=i.uv.w;
    if(kind>6.5&&kind<7.5){
        float2 weave=float2(p.x+p.z,p.x-p.z)*5.5;
        float2 thread=abs(frac(weave)-.5);
        clip(.063-min(thread.x,thread.y));
    }
    float salt=tex2D(_Salt,(q+q.yx*.061)/float2(.96,1.87)).r;
    float wet=1-smoothstep(-.54,.074,p.y+.17*salt);
    float shine=.076+.32*wet;
    float rough=tex2D(_Enamel,q*.72).g;
    if(kind>40){
        float3 wood=DeckGrain(_MainTex,i.uv,i.acrossBoard);
        col*=clamp(wood*2.91,.33,1.55);
    }else if(kind<.5){
        col*=clamp(.84+3.61*rough,.6,1.31);
        col=lerp(col,float3(.36,.104,.035),smoothstep(.24,.5,salt)*.68);
    }else if(kind<1.5){
        float metal=tex2D(_Bronze,q*.93).g;
        col*=.65+metal*2.4;
        float bloom=smoothstep(.07,.42,salt+wet*.085);
        col=lerp(col,float3(.027,.183,.127),bloom);
        shine+=.72*(1-bloom);
    }else if(kind<2.5){
        float2 u=(q-float2(336,-2850));
        float twist=dot(u,float2(78,59));
        col*=.87+.13*sin(twist*6.28)*saturate(.27/max(.0001,fwidth(twist)));
    }else if(kind<3.5){
        col*=.84+.22*tex2D(_Coral,q*1.7).r;
        shine+=.6;
    }else if(kind<4.5){
        col*=clamp(.64+tex2D(_Indigo,q*.57).g*3,.49,1.67);
    }else if(kind<5.5){
        col*=.68+tex2D(_Coral,q*.8).r;
    }
    float3 light=YardBeam(normalize(float3(-.42,1,-.295)));
    float2 st=(p.xz+float2(.42,.295)*p.y+float2(-315,2960))/float2(90,128);
    float2 j=float2(.00036,0);
    float sun=(exposed(st-j,p.y)+exposed(st+j,p.y)+exposed(st-j.yx,p.y)+exposed(st+j.yx,p.y))*.25;
    float sky=saturate(n.y*.5+.5);
    float3 ambient=lerp(float3(.06,.20,.19),float3(.44,.56,.68),sky);
    float2 c=(p.xz+float2(0,2850))*.61+p.y*float2(.84,.56);
    float time=_Time.y*.63;
    float wave=sin(4*c.x+sin(3*c.y+time)+time)+.86*sin(c.y*5.1+.7*cos(c.x*4.2+time)-time);
    float bounce=pow(saturate(1-abs(wave)),6)*saturate(1-p.y*.4);
    float3 l=ambient*(.75+.25*sun)+float3(1.38,1.02,.67)*sun*saturate(dot(n,light));
    l+=float3(.04,.48,.46)*bounce*(1-sky*.56)*saturate(1-d*.023);
    float3 h=normalize(v+light);
    float3 rgb=col*l*(1-.38*wet);
    rgb+=shine*(.36+.64*sun)*(pow(saturate(dot(n,h)),42)*float3(1.72,1.24,.76)+pow(1-saturate(dot(n,v)),4)*float3(.33,.53,.59));
    if(kind>5.5&&kind<6.5)rgb+=col*1.75;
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
 FallBack "Diffuse"
}
