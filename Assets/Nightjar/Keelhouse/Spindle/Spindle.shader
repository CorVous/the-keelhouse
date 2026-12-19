Shader "Nightjar/Spindle" {
 Properties{
 _MainTex ("Material",2D)="white"{}
 _Field ("Town roof and sky",2D)="black"{}
 _Lamps ("Hearths",2D)="black"{}
 _Map ("Scale gain amount metal",Vector)=(1,1,1,0)
 _Deck ("Sixth gallery",Vector)=(0,0,0,0)
 _Sleeve ("Pressure chamber",Float)=0
 _Feet ("Contact shadows",2D)="black"{}
 }
 SubShader{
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
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 sampler2D _MainTex,_Field,_Lamps,_Feet;
 float4 _Deck,_Map;
 float _Sleeve;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 pos:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.clip=UnityObjectToClipPos(v.p);f.pos=mul(unity_ObjectToWorld,v.p).xyz;
    f.n=UnityObjectToWorldNormal(v.n);f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);return f;
 }
 float cover(float2 uv,float h){
    return smoothstep(.10,.42,tex2D(_Field,uv).r*36-8-h);
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos-_Deck.xyz,n=normalize(f.n),v=_WorldSpaceCameraPos-f.pos;
    float dist=length(v);v/=max(.001,dist);n*=dot(n,v)<0?-1:1;
    float3 w=pow(abs(n),9);w/=max(.001,w.x+w.y+w.z);
    float3 a=p/_Map.x;
    half3 grain=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    half3 base=f.c.rgb*lerp(1,clamp(grain*_Map.y,.24,2.17),_Map.z);
    if(_Sleeve>.5){
        float height=saturate(.38+p.y*.006);
        float rib=atan2(p.x,p.z)*5.092958;
        float strip=pow(abs(sin(rib*3.14159)),.55);
        float bands=abs(frac((p.y+.03)/7.5)-.5)*2;
        float fall=lerp(.24,1.6,height)*(.45+.55*strip)*(1-.46*bands*bands*bands);
        float3 pigment=base*float3(.63,.89,1.04)*fall*(.72+.31*n.y);
        float3 light=float3(.39,.60,.73)*pow(saturate(dot(n,normalize(float3(.35,.84,-.21)+v))),12);
        float3 air=lerp(float3(.025,.062,.087),float3(.29,.59,.76),height*height);
        float3 iron=lerp(pigment+light*.33*height,air,1-exp2(-dist*.006));
        iron=YardLit(iron);
        #ifdef UNITY_COLORSPACE_GAMMA
        iron=LinearToGammaSpace(iron);
        #endif
        return half4(iron,1);
    }
    float2 fountain=p.xz+float2(30,0);
    float basin=length(fountain);
    if(f.c.a>.48 && f.c.a<.62){
        float t=_Time.y;
        float a=atan2(fountain.y,fountain.x);
        float2 wave=float2(basin,abs(frac(a*(4/UNITY_PI)+.5)-.5)*.777);
        wave.x-=1.009;
        float r=length(wave);
        float splash=cos(r*81-t*14)*exp2(-r*7);
        float caustic=sin(a*8+t*2.51+basin*35)*.23;
        float shine=f.c.a>.55?pow(saturate(.52+.43*sin(12*sqrt(max(0,1.62-p.y))-11*t)+.28*n.z),3):pow(saturate(.45+.5*splash+caustic),5);
        float3 clear=f.c.rgb*float3(.4,.62,.72)+float3(.44,.81,1.0)*(shine+.16*splash+.55*pow(1-saturate(dot(n,v)),4));
        clear=YardLit(clear);
        #ifdef UNITY_COLORSPACE_GAMMA
        clear=LinearToGammaSpace(max(clear,0));
        #endif
        return half4(clear,1);
    }
    float2 uv=(p.xz+float2(.42,.295)*p.y+float2(132,36))/float2(144,72);
    float2 px=float2(.00067,.001);
    float shade=(cover(uv,p.y)*2+cover(uv+px,p.y)+cover(uv-px,p.y)+cover(uv+float2(-px.x,px.y),p.y)+cover(uv+float2(px.x,-px.y),p.y))/6;
    float tunnel=smoothstep(50,60,-p.x)*(1-smoothstep(80,99,-p.x));
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 sky=lerp(float3(.105,.142,.19),float3(.39,.53,.71),.5+.5*n.y);
    float3 direct=float3(1.28,.94,.66)*saturate(dot(n,sun));
    float3 wash=lerp(sky+direct,sky*.42+float3(.053,.046,.054),shade);
    wash*=1-.76*tunnel;
    float2 lightUV=(p.xz+float2(136,60))/float2(200,120);
    float4 fire=tex2D(_Lamps,lightUV);
    float glow=lerp(fire.r,fire.g,smoothstep(2.44,4.62,p.y));
    glow=lerp(glow,fire.b,smoothstep(6.75,9.4,p.y));
    glow=lerp(glow,fire.a,smoothstep(10.42,13.41,p.y));
    wash+=float3(1.42,.69,.267)*glow*(.58+.42*saturate(n.y));
    float spec=pow(saturate(dot(n,normalize(sun+v))),24);
    float metal=_Map.w;
    float wet=(1-smoothstep(1.66,2.26,basin+.39*(grain.g-.35)))*(1-smoothstep(.03,.2,abs(p.y)));
    float3 c=wash*base*(1-.51*wet)+sky*(.023+metal*.31+wet*.92)*pow(1-saturate(dot(n,v)),3);
    c+=wet*float3(.066,.111,.13)*(.35+.41*grain.r)*saturate(1-abs(n.y-.96))*saturate(.66+sin(fountain.x*13+grain.b*3.5)*.37);
    float2 feetUV=(p.xz+float2(60,24))/48;
    float2 feet=tex2D(_Feet,feetUV).rg;
    float2 floorFalloff=1-smoothstep(.03,.78,abs(p.y-float2(0,4.2)));
    c*=1-.74*saturate(dot(feet,floorFalloff));
    c+=float3(.97,.78,.59)*metal*spec*(1-shade)*.56;
    if(dist<35)c+=YardLocal(min(1.6,LightVolumeAdditiveSH_L0(f.pos,n*.025,n,2))*(base+.1)*saturate(1-dist/35));
    c=c/(1+.48*c);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*3.18);
    c=lerp(c,float3(.174,.277,.32),1-exp(-dist*.0037));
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
