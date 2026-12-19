Shader "Nightjar/Pageant" {
 Properties {
 _MainTex ("Grain",2D)="white"{}
 _Bench ("Rafters",2D)="black"{}
 _Feet ("Contacts",2D)="black"{}
 _Map ("Grain and gloss",Vector)=(1,1,1,0)
 _Finish ("Surface",Float)=0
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
 sampler2D _MainTex,_Bench,_Feet;
 float4 _Map;
 float _Finish;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float4 board:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 u:TEXCOORD1;half3 n:TEXCOORD2;half3 local:TEXCOORD3;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.u=v.p.xyz/_Map.x;
    f.n=UnityObjectToWorldNormal(v.n);f.local=v.n;f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    // Mode 41 carries lengths in metres and a per-board offset. Leave lighting normals intact.
    bool mapped=_Finish==0 && v.board.w==41;
    if(mapped){
        float2 uv=v.board.xy/_Map.x+frac(v.board.z*float2(.618034,.414214));
        f.u=float3(uv.x,0,uv.y);
        f.local=half3(0,1,0);
    }
    f.clip=UnityObjectToClipPos(v.p);return f;
 }
 float shadeAt(float2 uv,float h){return smoothstep(.062,.142,tex2D(_Bench,uv).r*15-4-h);}
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.p-float3(320,617,105);
    float3 v=_WorldSpaceCameraPos-f.p;
    float dist=length(v);v/=max(dist,.001);
    float3 n=normalize(f.n);n*=dot(v,n)<0?-1:1;
    float3 w=pow(abs(f.local),6);w/=max(.001,w.x+w.y+w.z);
    float3 a=f.u;if(_Finish==0)a.x*=.47;
    float3 g=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    float grain=dot(g,float3(.299,.587,.114))*_Map.y;
    float3 base=f.c.rgb*lerp(1,clamp(grain,.22,2.1),_Map.z);
    if(_Finish==0){
        float fiber=tex2D(_MainTex,(a.xz+float2(.41,.89)*a.y)*float2(2.2,5)).r;
        base*=clamp(.39+2.78*fiber,.43,1.91)*float3(1,1.025,1.11);
    }
    float2 uv=(float2(18,17)+p.xz+p.y*float2(.42,.295))/36;
    float2 d=float2(.00075,.00075);
    float shade=0;
    if(all(uv>0)&&all(uv<1)&&p.y>=-3.3&&p.y<10.9){
        shade=(2*shadeAt(uv,p.y)+shadeAt(uv+d,p.y)+shadeAt(uv-d,p.y)+shadeAt(uv+float2(d.x,-d.y),p.y)+shadeAt(uv+float2(-d.x,d.y),p.y))/6;
    }
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 irr=lerp(float3(.23,.24,.24),float3(.59,.72,.94),.5+.5*n.y)*(1-.46*shade);
    irr+=float3(2.31,1.53,.83)*(1-shade)*saturate(dot(sun,n));
    float3 bulb=p-float3(0,1.73,-4.65);
    irr+=float3(4.15,1.7,.53)*(.65-.35*dot(n,normalize(bulb)))/(.16+dot(bulb,bulb));
    float3 pool=float3(max(0,abs(p.x)-2.44),p.y-1.71,p.z);
    irr+=float3(5.6,2.15,.42)*(.62-.36*dot(n,normalize(pool)))/(.67+dot(pool,pool));
    if(abs(p.x)<23&&abs(p.z)<23&&abs(p.y)<1.4){
        float2 ao=tex2D(_Feet,p.xz/48+.5).rg;
        irr*=1-.69*saturate(dot(ao,1-smoothstep(.024,.24,abs(p.y-float2(0,.396)))));
    }
    float rim=pow(1-saturate(dot(v,n)),4);
    float glint=pow(saturate(dot(n,normalize(v+sun))),49)*(1-shade);
    float3 c=base*irr+_Map.w*(glint*2.4+rim*.43);
    if(_Finish==4){
        float2 st=float2(p.x*.79,p.y);
        float2 cloth=float2(st.x+st.y,st.x-st.y)*.68;
        float2 seam=abs(frac(cloth)-.5);
        float2 stitches=smoothstep(.44,.495,seam)*step(.32,frac(cloth.yx*24));
        float edge=max(seam.x,seam.y);
        float2 cell=floor(cloth);
        float dye=frac(dot(cell,float2(.311,.714)));
        float3 silk=lerp(float3(1,.53,.14),float3(1,.244,.072),smoothstep(.65,1,dye)*.68);
        float fall=4.3/(1+.25*p.x*p.x+.46*(p.y-1.73)*(p.y-1.73));
        c=silk*(.51+fall)*(.65+.35*grain)*(1-.25*smoothstep(.476,.49,edge))*(1-.37*max(stitches.x,stitches.y));
        c*=1-.38*smoothstep(3.34,3.62,abs(p.x));
    }
    if(f.c.a<.12)c=YardLocal(f.c.rgb*5.42);
    c=c/(1+.67*c);
    c=lerp(c,float3(.23,.39,.48),1-exp(-dist*.00154));
    c=YardLit(c);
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
