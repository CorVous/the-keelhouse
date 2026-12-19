Shader "Nightjar/Catchment" {
 Properties{
 [HideInInspector] _KeelSolidCull ("Checked faces", Float) = 0
 _MainTex ("Material",2D)="white"{}
 _Feet ("House ambient",2D)="black"{}
 _Field ("Net shadow",2D)="black"{}
 _Map ("Scale gain amount metal",Vector)=(1,1,1,0)
 _Kind ("Surface",Float)=0
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull [_KeelSolidCull]
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma target 4.5
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Assets/Nightjar/DeckGrain.cginc"
 #include "Assets/Nightjar/KeelLocal.cginc"
 sampler2D _MainTex,_Field,_Feet;
 float _Kind;
 float4 _Map;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 pos:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;float4 deck:TEXCOORD6;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.clip=UnityObjectToClipPos(v.p);f.pos=mul(unity_ObjectToWorld,v.p).xyz;
    f.n=UnityObjectToWorldNormal(v.n);f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);f.deck=v.deck;return f;
 }
 float cover(float2 uv,float h){
    return smoothstep(.48,1.12,tex2D(_Field,uv).r*190-8-h);
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos,n=normalize(f.n),v=_WorldSpaceCameraPos-f.pos;
    float dist=length(v);v/=max(.001,dist);n*=dot(n,v)<0?-1:1;
    float3 w=pow(abs(n),9);w/=max(.001,w.x+w.y+w.z);
    float3 a=p/_Map.x;
    half3 grain=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    if(f.deck.w>40)grain=DeckGrain(_MainTex,f.deck);
    half3 base=f.c.rgb*lerp(1,clamp(grain*_Map.y,.24,2.17),_Map.z);
    if(_Kind==3)base*=float3(.75,.88,1.49);
    float2 uv=(p.xz+float2(.42,.295)*p.y-float2(884,600))/float2(760,380);
    float2 px=float2(.00049,.00098);
    float shade=(cover(uv,p.y)*2+cover(uv+px,p.y)+cover(uv-px,p.y)+cover(uv+float2(-px.x,px.y),p.y)+cover(uv+float2(px.x,-px.y),p.y))/6;
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 sky=lerp(float3(.068,.12,.16),float3(.38,.52,.64),.5+.5*n.y);
    float3 light=sky*(1-.53*shade)+float3(1.18,1.02,.69)*saturate(dot(n,sun))*(1-shade);
    float3 q=p-float3(1160,18.4,765);
    float glow=2.5/(1+dot(q,q)*.38);
    q-=float3(-4,3.35,-1);
    glow+=3/(1+dot(q,q)*.43);
    q=p-float3(1165.2,18.5,769);
    glow+=2.15/(1+dot(q,q)*.41);
    float interior=(1-smoothstep(4.64,5.41,abs(p.z-762.5)))*(1-smoothstep(5.15,6.32,abs(p.x-1157.35)))*(1-smoothstep(22.9,23.45,p.y));
    light*=1-interior*.77;
    light+=YardLocal(glow*float3(1.15,.52,.21));
    if(abs(p.x-1160)<23&&abs(p.z-765)<23){
        float2 feet=tex2D(_Feet,(p.xz-float2(1160,765))/48+.5).rg;
        light*=1-.81*saturate(dot(feet,1-smoothstep(.05,.89,abs(p.y-float2(16.5,20)))));
    }
    float rim=pow(1-saturate(dot(n,v)),4);
    float wet=(1-smoothstep(15.48,16.88,p.y+grain.g))*.75;
    if(_Kind<4.5){
        float meander=789+(10*sin((p.x-986)*.033)+6*sin((p.x-974)*.068))*smoothstep(27,63,abs(p.x-1160))*smoothstep(28,58,abs(p.x-1240));
        float edge=1-smoothstep(.4,2.45,abs(abs(p.z-meander)-14)+grain.r*2.6);
        if(_Kind==2)base*=lerp(float3(.38,.50,.33),float3(.98,.95,.93),edge);
        if(_Kind==3)base*=.61+.39*smoothstep(16.43,17.2,p.y+grain.g*1.65);
        light*=.75+.23*sin(p.x*.31+sin(p.z*.56))*cos(p.z*.35+grain.b*6.4)+grain.g*.47;
    }
    float3 c=light*base*(1-.38*wet)+sky*(.04+_Map.w*.3+wet)*rim;
    c+=float3(.92,.78,.61)*_Map.w*pow(saturate(dot(n,normalize(sun+v))),29)*(1-shade)*.57;
    if(_Kind>6.5)c+=base*(_Kind>7.5?.51:.13);
    if(_Kind>8.5){
       float t=_Time.y;
       float2 rip=p.xz*float2(.18,.48);
       float2 offset=tex2D(_MainTex,rip*.63-float2(t*.047,0)).rb;
       float2 waves=tex2D(_MainTex,rip+offset*.33-float2(t*.031,t*.009)).rg;
       float r=sin(23*waves.x+offset.y*9+sin(3*p.x+t*.48))*sin(22*waves.y+offset.x*18);
       float flake=.63*pow(saturate(.35+.65*r),13);
       if(f.c.a<.7){
          flake=.43+.22*cos(p.y*5+t*10+sin(32*p.x+13*p.z)*8);
          rim=.15;
       }
       c=base*(.43+.37*r+.43*rim)+float3(.27,.54,.71)*(flake+.39*rim)*(.9-.58*shade);
    }
    if(dist<35)c+=YardLocal(min(1.6,KeelLocalL0(f.pos,n*.025,n,2))*(base+.1)*saturate(1-dist/35));
    c=c/(1+.44*c);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*3.18);
    float mist=.0021+.0017*(1-smoothstep(22,89,p.y));
    c=lerp(c,float3(.16,.26,.324),1-exp(-dist*mist));
    c=YardLit(BasinSightline(c,f.pos));
    #ifdef UNITY_COLORSPACE_GAMMA
    c=LinearToGammaSpace(c);
    #endif
    return half4(c,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Solid Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
