Shader "Nightjar/Lido" {
 Properties{
 _MainTex ("Material",2D)="white"{}
 _Pitch ("Pitch",Float)=62
 _Feet ("Workshop",2D)="black"{}
 _Field ("Shade",2D)="black"{}
 _Map ("Scale gain amount metal",Vector)=(1,1,1,0)
 _Kind ("Surface",Float)=0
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
   #include "Assets/Nightjar/BasinAir.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 sampler2D _MainTex,_Field,_Feet;
 float _Pitch;
 float _Kind;
 float4 _Map;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 pos:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.clip=UnityObjectToClipPos(v.p);f.pos=mul(unity_ObjectToWorld,v.p).xyz;
    f.n=UnityObjectToWorldNormal(v.n);f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);return f;
 }
 float cover(float2 uv,float h){
    return smoothstep(.13,.43,tex2D(_Field,uv).r*97-7-h);
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos-float3(1958.79,0,-832),n=normalize(f.n),v=_WorldSpaceCameraPos-f.pos;
    float dist=length(v);v/=max(.001,dist);n*=dot(n,v)<0?-1:1;
    float3 w=pow(abs(n),9);w/=max(.001,w.x+w.y+w.z);
    float3 a=p/_Map.x;
    if(_Kind==7)a.x*=1.39;
    half3 grain=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    half3 base=f.c.rgb*lerp(1,clamp(grain*_Map.y,.24,2.17),_Map.z);
    float2 uv=(p.xz+float2(.42,.295)*p.y+float2(109,64))/float2(240,128);
    float2 px=float2(.00049,.000976);
    float shade=(cover(uv,p.y)*2+cover(uv+px,p.y)+cover(uv-px,p.y)+cover(uv+float2(-px.x,px.y),p.y)+cover(uv+float2(px.x,-px.y),p.y))/6;
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 sky=lerp(float3(.141,.195,.26),float3(.52,.69,.81),.5+.5*n.y);
    float3 light=sky*(1-.5*shade)+float3(1.51,1.19,.79)*saturate(dot(n,sun))*(1-shade);
    float t=_Time.y;
    float rim=pow(1-saturate(dot(n,v)),3);
    float spec=pow(saturate(dot(n,normalize(sun+v))),38);
    float2 q=p.xz*float2(.81,1.41)+grain.rg*.35;
    float r=sin(q.x*4.72+t*1.2+sin(q.y*2.7+t*.82))*cos(q.y*5.2-t*.68+sin(q.x*5+t*.44));
    float wet=1-smoothstep(.24,1.69,p.y+.32*grain.b);
    if(_Kind==3||_Kind==0){
        float2 tile=abs(frac((p.xz+p.y*float2(abs(n.x),abs(n.z)))*3.45)-.5);
        float seam=smoothstep(.459,.489,max(tile.x,tile.y))*(1-smoothstep(8,26,dist));
        base=lerp(base,float3(.61,.75,.71),seam*.61);
    }
    if(_Kind==3){
        float caustic=pow(1-saturate(abs(r+.39)),11);
        light*=.71+.39*caustic;
        base*=float3(.47,1,1.26);
    }
    float3 c=.72*light*base*(1-.46*wet)+(.04+_Map.w*.29+wet*.43)*rim*sky;
    c+=float3(1,.89,.73)*(_Map.w+wet*.51)*spec*(1-shade);
    if(dist<31)c+=YardLocal(min(1.6,LightVolumeAdditiveSH_L0(f.pos,n*.025,n,2))*(base+.1)*saturate(1-dist/31));
    c=c/(1+.78*c);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*3.12);
    c=lerp(c,float3(.23,.36,.43),1-exp(-dist*.0019));
    c=YardLit(BasinSightline(c,f.pos));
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
