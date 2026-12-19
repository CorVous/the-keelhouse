Shader "Nightjar/Last Fire" {
 Properties {
 _Stain ("Stain",2D)="white"{}
 _MainTex ("Material",2D)="white"{}
 _Bench ("Bench",2D)="black"{}
 _Field ("Yard",2D)="black"{}
 _Feet ("Contact",2D)="black"{}
 _Map ("Grain and gloss",Vector)=(1,1,1,0)
 _Dock ("Origin",Vector)=(0,0,0,0)
 _Finish ("Finish",Float)=0
 _Offshore ("Offshore daylight",Float)=0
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
 float _Offshore;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 u:TEXCOORD1;half3 n:TEXCOORD2;half3 local:TEXCOORD3;half4 c:COLOR;float4 deck:TEXCOORD6;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    if(_Finish==9){
        float heat=_Time.y*5+v.p.x*13-v.p.z*10;
        v.p.x+=v.c.a*.071*sin(heat);
        v.p.z+=v.c.a*.05*cos(heat*1.16);
        v.p.y+=v.c.a*(.084*sin(heat*.89)+.049*cos(heat*1.31));
    }
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.u=v.p.xyz/_Map.x;
    f.n=UnityObjectToWorldNormal(v.n);f.local=v.n;f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    f.clip=UnityObjectToClipPos(v.p);f.deck=v.deck;return f;
 }
 float obscured(float2 uv,float h){return smoothstep(.085,.207,tex2D(_Bench,uv).r*14+1-h);}
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.p-float3(416,3.13,-2851);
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
    if(_Finish==0){
        float fiber=tex2D(_MainTex,(a.xz+float2(.41,.89)*a.y)*float2(1.7,6)).r;
        base*=clamp(.47+2.6*fiber,.51,1.69)*float3(.92,1.051,1.12);
    }
    float2 q=f.p.xz+float2(.42,.295)*f.p.y;
    float2 uv=(q+float2(-402,2862))/float2(30,26);
    float2 d=float2(.0014,.0014);
    float shade=smoothstep(.69,1.92,tex2D(_Field,(q+float2(-302,3116))/float2(480,552)).r*247-48-f.p.y);
    if(all(uv>0)&&all(uv<1)&&f.p.y>=1&&f.p.y<14){
        float details=(2*obscured(uv,f.p.y)+obscured(uv+d,f.p.y)+obscured(uv-d,f.p.y)+obscured(uv+float2(d.x,-d.y),f.p.y)+obscured(uv+float2(-d.x,d.y),f.p.y))/6;
        shade=max(shade,details);
    }
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 irradiance=lerp(float3(.17,.255,.29),float3(.74,.807,.851),.5+.5*n.y)*(1-.58*shade);
    irradiance+=float3(2.72,2.18,1.42)*(1-shade)*saturate(dot(sun,n));
    // Cool reflected sky from the three wet bores. The roof breaks up the light across the raft.
    float3 inlets=abs(f.p.z-float3(-2852,-2944,-3030))/float3(24,27,15);
    float across=min(inlets.x,min(inlets.y,inlets.z));
    float through=(1-smoothstep(.58,1.53,across))*(1-smoothstep(46,102,abs(f.p.x-416)))*(1-smoothstep(23,62,f.p.y));
    float cover=1-smoothstep(3.48,4.3,abs(p.x+2.57));
    cover*=1-smoothstep(3.45,4.29,abs(p.z-1.85));
    cover*=1-smoothstep(3.7,4.8,p.y);
    irradiance*=1-.57*cover;
    irradiance+=float3(.61,.86,.98)*through*(.21+.88*saturate(dot(n,normalize(float3(-1,.51,.04)))))*(1-.84*cover);
    float t=_Time.y;
    float heat=.89+.061*cos(9*t)+.034*sin(t*15)+.047*cos(t*7.79);
    float3 hot=p-float3(-2.68,.62,.06);
    irradiance+=float3(18.2,4.83,1.07)*heat*(.49+.51*dot(-normalize(hot),n))/(.53+dot(hot,hot));
    float3 lamp=p-float3(-.06,2.25,-1.83);
    irradiance+=float3(1.18,.44,.11)/(.36+dot(lamp,lamp));
    if(abs(p.x)<23&&abs(p.z)<23&&abs(p.y)<1.17){
        float2 ao=tex2D(_Feet,p.xz/48+.5).rg;
        irradiance*=1-.76*saturate(dot(ao,1-smoothstep(.027,.37,abs(p.y-float2(0,.51)))));
    }
    float rim=pow(1-saturate(dot(v,n)),4);
    float wet=1-smoothstep(.23,3.2,f.p.y-.43*grain);
    float under=1-smoothstep(-1,73,f.p.y);
    float2 st=p.xz*.55+p.y*float2(.21,.33);
    float flow=sin(1.3*st.x+.47*t)+cos(1.12*st.y-.58*t);
    float pool=sin(1.88*st.y+.61*t+1.86*flow)+cos(2.24*st.x+.56*flow);
    float flare=pow(saturate(1-abs(pool)),10);
    irradiance+=float3(.014,.431,.464)*under*(.5+.14*flow+1.57*flare)*saturate(.5-.52*n.y);
    if(_Finish==5){
        float3 s=f.p*float3(.063,.14,.063);
        float patch=tex2D(_Stain,s.zy).g*w.x+tex2D(_Stain,s.xz).g*w.y+tex2D(_Stain,s.xy).g*w.z;
        float crust=saturate(1-smoothstep(.7,2.97,f.p.y+patch*4-.86*grain));
        base*=.68+saturate(patch*3.62);
        base=lerp(base,float3(.024,.035,.036)*(2.2*grain),crust);
        base+=float3(.14,.1,.055)*smoothstep(1.23,1.73,grain);
    }
    if(_Finish==5){
        float rock=tex2D(_MainTex,a.zy*float2(2.6,.93)).r*w.x+tex2D(_MainTex,a.xz*2.3).r*w.y+tex2D(_MainTex,a.xy*float2(2.6,.93)).r*w.z;
        float cracks=clamp(rock*4.62,.28,1.4);
        base*=lerp(1,cracks,.83);
        irradiance+=float3(.32,.38,.39)*(.74+.54*n.y);
        irradiance+=float3(1.47,1.07,.57)*through*saturate(.32-.73*n.x+.51*n.y);
    }
    base*=1-.42*wet;
    float3 glint=float3(1.42,1.21,.85)*pow(saturate(dot(n,normalize(v+sun))),38)*(1-shade);
    glint+=float3(.22,.43,.48)*(.43*rim+.32*smoothstep(-.22,.4,reflect(-v,n).y));
    glint+=float3(3.1,1.18,.25)*pow(saturate(dot(n,normalize(v-normalize(hot)))),15)/(1+dot(hot,hot)*.71);
    float3 c=base*irradiance+glint*(_Map.w+.27*wet);
    if(_Finish==3)c+=base*(.36+1.24*rim);
    if(_Finish==6)c=lerp(float3(.021,.011,.012),float3(3.7,.26,.018)*heat,saturate(.51+.52*sin(f.p.x*43+f.p.z*39)+.12*grain));
    if(_Finish==9)c=lerp(float3(5.6,.89,.073),float3(1.19,.058,.002),f.c.a)*heat;
    if(f.c.a<.12&&_Finish!=9)c=YardLocal(f.c.rgb*4.26);
    c=c/(1+.61*c);
    if(_Offshore>.5&&_Finish==5){
        // The pearl face catches the blue of the basin on the lower lip and gold on the ridges.
        float pearl=dot(n,v);
        float arc=pearl*12+f.p.y*.071+.55*sin(f.p.z*.043+f.p.x*.021);
        float3 sheen=.5+.5*cos(arc+float3(0,2.1,4.2));
        c*=float3(1.1,1.03,1.0);
        c+=(.09+.34*rim)*sheen*float3(.95,.87,1.08);
        c+=.16*float3(.92,.87,.78)*saturate(.5+.5*n.y);
    }
    if(_Offshore>.5)c=BasinAir(c,dist);
    else c=lerp(c,float3(.23,.39,.48),1-exp(-dist*.00154));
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
