Shader "Nightjar/Galleries" {
 Properties{
 _MainTex("Oak",2D)="white"{}
 _Bronze("Copper",2D)="white"{}
 _Stone("Kiln",2D)="gray"{}
 _Salt("Weather",2D)="gray"{}
 _Contact("Contact",2D)="black"{}
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 sampler2D _MainTex,_Bronze,_Salt,_Stone,_Contact;
 struct Input{float4 pos:POSITION;float3 norm:NORMAL;float4 color:COLOR;float4 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half4 col:COLOR;float3 local:TEXCOORD3;float4 uv:TEXCOORD2;UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.pos).xyz;o.n=UnityObjectToWorldNormal(a.norm);
    o.clip=UnityWorldToClipPos(o.p);o.uv=a.uv;o.local=a.pos.xyz;o.col=half4(GammaToLinearSpace(a.color.rgb),a.color.a);return o;
 }

 half4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p;
    float3 V=_WorldSpaceCameraPos-p;
    float d=max(length(V),.001);V/=d;
    float3 N=normalize(i.n);N*=dot(V,N)<0?-1:1;
    float3 q=float3(i.local.x,i.uv.z,i.local.z);
    float3 a=abs(N);
    float2 st=a.y>max(a.x,a.z)?q.xz:a.x>a.z?q.zy:q.xy;
    float type=round(i.col.a*255);
    float3 base=i.col.rgb;
    float salt=tex2D(_Salt,st*.773).r;
    float metal=tex2D(_Bronze,st*.48).g;
    float rock=tex2D(_Stone,st*.41).r;
    float glossy=.04;
    float edge=pow(saturate(1-dot(V,N)),3);
    if(type==1){
        float2 woodCoord=st;
        if(abs(N.y)<.45&&abs(N.x)>.6)woodCoord=st.yx;
        float3 pat=tex2D(_MainTex,woodCoord*float2(.39,.64)).rgb;
        base*=clamp(pat*2.86,.37,1.48);glossy=.056;
    }else if(type==2){
        base*=clamp(.51+metal*2.33,.55,1.58);glossy=.56;
        base=lerp(base,float3(.036,.17,.163),smoothstep(.17,.58,salt)*.45);
    }else if(type==4){
        glossy=.91;base*=.9+edge*.31;
    }else if(type==5){
        float2 cell=st*float2(1.95,4.23);cell.x+=floor(cell.y)*.5;
        float2 border=abs(frac(cell)-.5);
        float seam=1-smoothstep(.43,.49,max(border.x,border.y));
        base*=clamp(.86+rock*1.63,.8,1.42)*lerp(.48,1,seam);
    }else if(type==6){
        base*=clamp(.55+rock*1.75+metal*.2,.52,1.67);glossy=.14;
    }else if(type==7){
        float fibre=sin(st.x*165+sin(st.y*41));
        base*=(.89+.34*salt+.079*fibre*saturate(1-d/9));glossy=.1;
     }else if(type==8){
        float2 slab=st*float2(3/i.uv.w,.687);
        float2 b=abs(frac(slab+float2(0,.5))-.5);
        float joint=smoothstep(.482,.50,max(b.x,b.y));
        base*=clamp(.61+rock*1.86+salt*.32,.59,1.47)*(1-.38*joint);
        glossy=.17;
    }else base*=.917+.22*salt+.19*metal;
    float3 light=float3(.24,.325,.42)*(.81+.26*N.y);
    float3 r=float3(sign(q.x)*(i.uv.w-.66),4.486,sign(q.z)*2.82)-q;
    float3 L=r/max(length(r),.01);
    float lamp=1/(1+.082*dot(r,r));
    float3 warm=float3(1.344,.856,.428);
    light+=lamp*warm*(.41+.99*saturate(dot(N,L)));
    float3 side=float3(.15,.944,-.30*sign(q.z));
    light+=float3(.36,.30,.237)*saturate(dot(N,side));
    light+=float3(.102,.064,.028)*saturate(dot(N,-side));
    if(d<38)light+=YardLocal(min(.76,LightVolumeAdditiveSH_L0(p,N*.025,N,2))*saturate(1-d/38));
    float occlusion=lerp(tex2Dlod(_Contact,float4(i.uv.xy,0,0)).r,tex2Dlod(_Contact,float4(i.uv.xy,0,1.85)).r,.49);
    float shadow=1-.915*occlusion*saturate(1-q.y*2.7);
    float edgeLight=pow(saturate(1-abs(q.z)/7),2);
    light*=.72+.41*edgeLight;
    light+=warm*.34*max(0,N.y+.33)*exp(-.6*abs(q.y-1.47))*saturate(abs(q.z)*.3);
    float3 rgb=light*base*shadow;
    float3 H=normalize(L+V);
    rgb+=glossy*(warm*lamp*pow(saturate(dot(N,H)),40)+float3(.25,.35,.39)*edge+float3(.56,.61,.72)*pow(saturate(dot(reflect(-V,N),normalize(float3(.14,1,.41)))),22));
    if(type==3)rgb+=YardLocal(base*float3(2.57,1.95,1.62));
    if(type==4)rgb+=base*(.315+.53*edge);
    rgb=lerp(rgb,float3(.274,.36,.412),1-exp(-d*.00059));
    rgb=YardLit(rgb);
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
