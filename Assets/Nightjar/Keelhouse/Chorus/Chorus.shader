Shader "Nightjar/Chorus" {
 Properties {
 [HideInInspector] _KeelSolidCull ("Checked faces", Float) = 0
 _MainTex ("Surface",2D)="white"{}
 _Center ("Deck",Vector)=(0,0,0,0)
 _Tint ("Reflected light",Color)=(.3,.6,.55,1)
 _Map ("Texture",Vector)=(1,1,.6,.2)
 _Tunnel ("Duct axis and grade",Vector)=(0,0,0,0)
 }
 SubShader {
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass {
 Tags{"LightMode"="ForwardBase"}
 Cull [_KeelSolidCull]
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 4.5
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Assets/Nightjar/DeckGrain.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 sampler2D _MainTex;
 float4 _Center,_Map,_Tunnel;
 half4 _Tint;
 struct app {float4 pos:POSITION;float3 n:NORMAL;half4 color:COLOR;float4 deck:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct fragIn {float4 clip:SV_POSITION;float3 pos:TEXCOORD0;half3 n:TEXCOORD1;half4 color:COLOR;float4 deck:TEXCOORD6;float acrossBoard:TEXCOORD7;UNITY_VERTEX_OUTPUT_STEREO};
 fragIn vert(app v){
    UNITY_SETUP_INSTANCE_ID(v);fragIn f;UNITY_INITIALIZE_OUTPUT(fragIn,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.clip=UnityObjectToClipPos(v.pos);f.pos=mul(unity_ObjectToWorld,v.pos).xyz;
    f.n=UnityObjectToWorldNormal(v.n);f.color=half4(GammaToLinearSpace(v.color.rgb),v.color.a);f.deck=v.deck;f.acrossBoard=frac(v.deck.y/64)*64;return f;
 }
 half4 frag(fragIn f):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos-_Center.xyz;
    float3 v=_WorldSpaceCameraPos-f.pos;float dist=length(v);v/=max(.001,dist);
    float3 n=normalize(f.n);n*=dot(n,v)<0?-1:1;
    float3 w=pow(abs(n),6);w/=max(.001,w.x+w.y+w.z);
    float3 a=f.pos/_Map.x;
    half3 tex=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    if(f.deck.w>40)tex=DeckGrain(_MainTex,f.deck,f.acrossBoard);
    half3 albedo=f.color.rgb*lerp(1,clamp(tex*_Map.y,.32,1.96),_Map.z);
    float r=length(p.xz);
    float3 lamp=0;
    float3 air=lerp(float3(.052,.115,.15),_Tint.rgb,.26);
    float sky=1-smoothstep(15,56,r);
    float3 wash=(.16+_Tint.rgb*.41)*(.54+.37*n.y);
    float haze=.007;
    float3 l=YardBeam(normalize(float3(-.33,1,-.29)));
    if(_Tunnel.w>.5){
        float z=dot(p.xz,_Tunnel.xz);float h=p.y-z*_Tunnel.y;
        float x=dot(p.xz,float2(_Tunnel.z,-_Tunnel.x));
        float rim=min(z,_Tunnel.w-z);
        float d=abs(frac((z-7)/14+.5)-.5)*14;
        lamp=float3(1,.57,.214)*(5.5/(.62+d*d+(abs(x)-2.02)*(abs(x)-2.02)+(h-1.72)*(h-1.72)));
        sky=1-smoothstep(25,61,rim);
        wash*=.47+.25*saturate(1-abs(x)/5.3);
        haze=.011;
    }else{
        float s=length(float2(p.x-_Center.w,p.z));
        lamp=float3(1,.48,.19)*(3.5/(.8+(s-1.7)*(s-1.7)+(p.y-1.63)*(p.y-1.63)));
        wash+=_Tint.rgb*.36*(.6-.4*n.y)*saturate(1-abs(f.pos.y)*.047);
        sky=.21+.85*sky+.43*smoothstep(4,37,p.y);
        wash*=.63+.37*saturate(abs(p.y)*1.2);
    }
    float spec=pow(saturate(dot(n,normalize(l+v))),27);
    float3 light=wash+sky*float3(.47,.64,.79)*(.23+.87*saturate(dot(n,l)))+lamp;
    float3 col=light*albedo+sky*spec*_Map.w*.48+_Tint.rgb*pow(1-saturate(dot(n,v)),4)*.16;
    if(dist<36)col+=YardLocal(min(1.5,LightVolumeAdditiveSH_L0(f.pos,n*.025,n,2))*(albedo+.07)*saturate(1-dist/36));
    if(f.color.a<.12)col=YardLocal(f.color.rgb*3);
    col=lerp(col,air,saturate(1-exp(-dist*haze)));
    col=YardLit(BasinSightline(col,f.pos));
    #ifdef UNITY_COLORSPACE_GAMMA
    col=LinearToGammaSpace(col);
    #endif
    return half4(col,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Solid Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
