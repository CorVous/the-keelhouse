Shader "Nightjar/Pressure glass" {
 Properties{
 _MainTex("Grain",2D)="white"{}
 _Water("Surface",Float)=0
 _SunHeights("Solar height",2D)="black"{}
 _Projection("Light projection",Vector)=(0,0,0,0)
 _Dock("Origin",Vector)=(0,0,0,0)
 }
 SubShader{
 Tags{"RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True"}
 Pass{
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 struct vi{float4 p:POSITION;float3 n:NORMAL;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 p:SV_POSITION;float3 pos:TEXCOORD0;float3 n:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 float4 _Dock;
 float _Water;
 sampler2D _MainTex,_SunHeights;
 float4 _Projection,_SunHeights_TexelSize;
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.p=UnityObjectToClipPos(v.p);f.pos=mul(unity_ObjectToWorld,v.p).xyz;f.n=UnityObjectToWorldNormal(v.n);return f;
 }
 float3 SeaLight(vf f,float3 eye){
     float range=length(_WorldSpaceCameraPos-f.pos);
     half3 color=0;
     float3 sun=normalize(float3(-_Projection.x,1,-_Projection.y));
     float2 uv=((f.pos.xz+_Projection.xy*f.pos.y)/3+_Projection.zw)*_SunHeights_TexelSize.xy;
     float caster=tex2D(_SunHeights,uv).r*1530;
     half open=1-smoothstep(4,15,caster-f.pos.y);
     if(any(abs(uv-.5)>.5))open=1;
     {
        float2 p=f.pos.xz;
        float t=_Time.y;
        float phase=.11*p.x-.43*p.y+1.17*t;
        half wave=sin(.031*p.x+.21*p.y+1.7*sin(.013*p.x)-.77*t)+sin(phase)+sin(.55*p.y+.017*p.x+.83*t);
        float2 local=p-float2(1958.79,-832);
        float wisp=sin(phase*2.77+wave)*cos(p.y*2.13+p.x*1.94+2.39*t+wave);
        float reach=abs(abs(local.y)-(48-.39*local.x));
        float swell=(.43+.57*sin(phase+sin(p.y*1.1+t)))*saturate(1-.18*reach)*step(0,local.x)*step(local.x,115);
        float w=(wave+wisp*1.3*saturate(1-range*.0018))/(1+range*.00095);
        float3 r=reflect(-eye,normalize(float3(.014*w,1,.04*w)));
        color=lerp(half3(.014,.06,.075),half3(.059,.242,.254),open)*(.96+.094*w);
        color+=float3(.28,.45,.48)*(.42*pow(saturate(.6+.42*wisp),10)*saturate(1-range*.0027)+.47*saturate(swell));
        color+=pow(saturate(dot(r,sun)),64)*half3(1,.82,.52)*(open*.55+.09);
        color+=half3(.28,.43,.49)*pow(1-saturate(abs(eye.y)+w*.02),5)*(.28+.59*open);
     }
     half air=1-exp(-range*lerp(.000115,.000029,smoothstep(210,2000,_WorldSpaceCameraPos.y)));
     color=lerp(color,half3(.40,.57,.67),air);
    return color;
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos-_Dock.xyz;
    float3 v=normalize(_WorldSpaceCameraPos-f.pos);
    float t=_Time.y;
    float fres=pow(saturate(1-abs(dot(normalize(f.n),v))),4);
    float3 rgb;float opacity;
    if(_Water>1.5){
        float y=p.y+t*4.68;
        float drift=sin(1.83*y+sin(17*p.x))*.053;
        float g=tex2D(_MainTex,float2(p.x*2.1+drift,y*.44)).r;
        float white=saturate(.29+g+.24*sin(4*y+sin(18*p.x))+.18*cos(3.1*y-39*p.x));
        rgb=lerp(float3(.048,.26,.31),float3(.82,.99,1),white);
        opacity=.22+.68*white;
    }else if(_Water>.5){
        float2 u=p.xz;
        float a=sin(u.x*1.2+u.y*.8+t*1.4)+sin(u.x*2.3-u.y*2.7-t*1.6);
        float b=sin(u.x*.68+u.y*3.9+t*1.24+1.18*a);
        float coast=smoothstep(0,15,min(min(u.x-54,180-u.x),83-abs(u.y)));
        float glow=pow(saturate(a*.26+b*.43+.23),8);
        rgb=SeaLight(f,v);
        opacity=lerp(1,.64+.35*fres,coast);
        if(v.y<0){
            rgb=float3(.09,.68,.87)*(.88+.08*a+.11*b)+glow*.65;
            opacity=.71+.26*fres;
        }
    }else{
        float stain=tex2D(_MainTex,float2((p.x+p.z)*.39,p.y*.069)).g;
        float band=1-smoothstep(.016,.097,abs(p.y+.61+sin(p.x*.7+p.z*2.24+t)*.027));
        rgb=float3(.056,.48,.54)+float3(.27,.52,.59)*fres+band*.46;
        opacity=saturate(.043+.184*stain+.29*fres+band*.24);
    }
    rgb=YardLit(BasinSightline(rgb,f.pos));
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return half4(rgb,opacity);
 }
 ENDCG
 }
 }
}
