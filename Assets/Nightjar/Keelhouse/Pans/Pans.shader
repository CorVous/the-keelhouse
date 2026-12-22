Shader "Nightjar/Saltern" {
 Properties {
 _MainTex ("Grain",2D)="white"{}
 _Bench ("Rafters",2D)="black"{}
 _Field ("Sails",2D)="black"{}
 _Feet ("Contacts",2D)="black"{}
 _Map ("Grain and gloss",Vector)=(1,1,1,0)
 _Finish ("Surface",Float)=0
 [HideInInspector] _Depth("Depth",Int)=1
 [HideInInspector] _Src("Source",Int)=1
 [HideInInspector] _Dst("Destination",Int)=0
 }
 SubShader {
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 Blend [_Src] [_Dst]
 ZWrite [_Depth]
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 4.5
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 sampler2D _MainTex,_Bench,_Field,_Feet;
 float4 _Map;
 float _Finish;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float4 board:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 u:TEXCOORD1;half3 n:TEXCOORD2;half3 local:TEXCOORD3;half4 c:COLOR;float pond:TEXCOORD4;float mapped:TEXCOORD5;UNITY_VERTEX_OUTPUT_STEREO};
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
    f.mapped=mapped?1:0;
    float3 s=v.c.rgb*255;
    f.pond=(_Finish==6&&v.n.y>.96&&min(min(distance(s,float3(116,183,174)),distance(s,float3(207,144,131))),min(distance(s,float3(239,186,157)),distance(s,float3(245,215,190))))<2)?1:0;
    f.clip=UnityObjectToClipPos(v.p);return f;
 }
 float obscured(float2 uv,float h){return smoothstep(.072,.149,tex2D(_Bench,uv).r*16-5-h);}
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.p-float3(572,974,1414);
    float3 v=_WorldSpaceCameraPos-f.p;
    float dist=length(v);v/=max(dist,.001);
    float3 n=normalize(f.n);n*=dot(v,n)<0?-1:1;
    float3 w=pow(abs(f.local),6);w/=max(.001,w.x+w.y+w.z);
    float3 a=f.u;
    if(_Finish==0)a.x*=.48;
    half3 g=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    float grain=dot(g,float3(.299,.587,.114))*_Map.y;
    float3 base=f.c.rgb*lerp(1,clamp(grain,.25,2.11),_Map.z);
    if(_Finish==0){
        float fiber=tex2D(_MainTex,(a.xz+float2(.41,.89)*a.y)*float2(2.1,5)).r;
        base*=clamp(.44+2.68*fiber,.5,1.79)*float3(1,1.025,1.11);
    }
    float2 q=f.p.xz+float2(.42,.295)*f.p.y;
    float2 uv=(float2(17,19)+p.xz+p.y*float2(.42,.295))/36;
    float2 d=float2(.00067,.00067);
    float2 field=(q-float2(866,1680))/float2(216,198);
    float shade=all(field>0)&&all(field<1)?smoothstep(.42,.93,tex2D(_Field,field).r*120+924-f.p.y):0;
    if(all(uv>0)&&all(uv<1)&&p.y>=-4.61&&p.y<11){
        float details=(2*obscured(uv,p.y)+obscured(uv+d,p.y)+obscured(uv-d,p.y)+obscured(uv+float2(d.x,-d.y),p.y)+obscured(uv+float2(-d.x,d.y),p.y))/6;
        shade=max(shade,details);
    }
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 irr=lerp(float3(.24,.19,.16),float3(.63,.76,.86),.5+.5*n.y)*(1-.48*shade);
    irr+=float3(2.01,1.64,1.18)*(1-shade)*saturate(dot(sun,n));
    float3 vat=p-float3(3.1,1.27,.74);
    float3 window=p-float3(3.1,.32,3.94);
    irr+=float3(1.79,.68,.36)/(1.18+dot(vat,vat));
    irr+=float3(2.82,3.07,3.18)/(2+dot(window,window));
    float3 bulb=float3(abs(vat.x)-.99,p.y+.67,p.z-.22);
    irr+=float3(.65,.26,.089)/(.19+dot(bulb,bulb));
    if(abs(p.x)<23&&abs(p.z)<23&&abs(p.y)<1.33){
        float2 ao=tex2D(_Feet,p.xz/48+.5).rg;
        irr*=1-.73*saturate(dot(ao,1-smoothstep(.03,.36,abs(p.y-float2(0,.92)))));
    }
    float rim=pow(1-saturate(dot(v,n)),4);
    float glint=pow(saturate(dot(n,normalize(v+sun))),42)*(1-shade);
    float cove=pow(saturate(dot(n,normalize(v+float3(-.3,.67,.89)))),36);
    if(_Finish==0){
        // Alternating milled strips and end grain with lime caught at the wet foot of each board.
        float2 board=abs(n.y)>.75?p.xz:float2(dot(p.xz,w.zx),p.y);
        float width=abs(n.y)>.75?.25:.24;
        float u=abs(n.y)>.75?board.y:board.x;
        // The cut boards already have gaps. Align even the fine layer with their edges.
        float2 fineUV=f.mapped>.5?f.u.xz*_Map.x*float2(.91,2.11):board*float2(2.11,.91);
        float fine=tex2D(_MainTex,fineUV).r;
        float wash=1-smoothstep(.09,.54,abs(p.y)+.52*fine);
        float seam=f.mapped>.5?0:1-smoothstep(.009,.064,abs(frac(u/width+.013)-.5));
        float knot=saturate(.86+1.62*(fine-.22)-.43*seam);
        base*=lerp(.43,1.29,knot);
        base=lerp(base,float3(.68,.53,.42),.26*wash*saturate(4*fine));
    }
    if(_Finish==1||_Finish==4){
        float oxide=tex2D(_MainTex,(a.xz+float2(.7,.49)*a.y)*4.13).r;
        base*=clamp(.61+oxide*4,.61,1.83);
    }
    float3 c=base*irr+_Map.w*(glint*2.1+cove*.91+rim*.39);
    float alpha=1;
    if(_Finish==3)c*=1.27+.71*cove;
    if(_Finish==1||_Finish==4)c+=float3(.44,.52,.57)*pow(saturate(dot(n,normalize(v+float3(-.3,.81,.1)))),86);
    if(abs(p.x-3.1)<1.21&&abs(p.z-1.75)<1.24&&p.y<-.16){
        float2 st=p.xz+float2(.34,.61)*p.y;
        float w0=sin(st.y*16+_Time.y+sin(11*st.x))+.66*cos(st.x*12+sin(st.y*9)-_Time.y*.71);
        c+=float3(.63,.23,.14)*pow(saturate(.64*w0),3);
        c*=.73+.26*smoothstep(-1.56,-.87,p.y);
    }
    if(p.y<-.16&&abs(vat.x)<1.101&&abs(p.z-1.75)<1.243)c=c*float3(1.24,.66,.54)+float3(.061,.009,.017);
    if(_Finish==5||f.pond>.9){
        float2 st=(p.xz+p.y*float2(.21,1.06))*(f.pond>.9?1.8:8.1);
        float t=_Time.y;
        float phase=sin(st.x*1.2+.75*t)+cos(st.y*1.7+.48*t);
        float ripple=sin(st.y*2.9+phase*2-t)+cos(st.x+phase+.72*t);
        float crest=pow(saturate((ripple+1.15)*.34),6);
        if(_Finish==5&&p.y>4){c=float3(.29,.63,.72)+rim;alpha=.27+.51*rim;}
        else if(_Finish==5){
            c=float3(1.06,.176,.148)*(.73+.14*ripple)+crest*float3(.96,.64,.53)+rim*.48;
            alpha=abs(n.y)>.5?.46+.23*crest:.14+.12*crest;
            if(abs(n.y)<.5)c=c*.68+float3(.07,.084,.103);
            else c*=.9+.18*cos(19*length(st*.124-float2(4.11,2.61))-t*4);
        }else{
            c=base*float3(1.16,.84,.76)*(.91+.12*ripple)*(1-.56*shade)+float3(.42,.68,.81)*rim*.76+.83*crest;
        }
    }
    if(f.c.a<.12)c=YardLocal(f.c.rgb*4.26);
    c=c/(1+.59*c);
    c=lerp(c,float3(.23,.39,.48),1-exp(-dist*.00154));
    c=YardLit(c);
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return half4(c,alpha);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
