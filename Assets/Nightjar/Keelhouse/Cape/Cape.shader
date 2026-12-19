Shader "Nightjar/Shipwright" {
 Properties {
 _MainTex ("Material",2D)="white"{}
 _Near ("Roof and launch",2D)="black"{}
 _Far ("Slip",2D)="black"{}
 _Feet ("Contact",2D)="black"{}
 _Map ("Grain and gloss",Vector)=(1,1,1,0)
 _Pier ("Platform",Vector)=(0,0,0,0)
 _Type ("Finish",Float)=0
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
 sampler2D _MainTex,_Near,_Far,_Feet;
 float4 _Map,_Pier;
 float _Type;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 u:TEXCOORD1;half3 n:TEXCOORD2;half3 local:TEXCOORD3;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.u=v.p.xyz/_Map.x;
    f.n=UnityObjectToWorldNormal(v.n);f.local=v.n;f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    f.clip=UnityObjectToClipPos(v.p);return f;
 }
 float obscured(float2 uv,float h){return smoothstep(.18,.43,tex2D(_Near,uv).r*54-25-h);}
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.p-_Pier.xyz;
    float3 v=_WorldSpaceCameraPos-f.p;
    float dist=length(v);v/=max(dist,.001);
    float3 n=normalize(f.n);n*=dot(v,n)<0?-1:1;
    float3 w=pow(abs(f.local),6);w/=max(.001,w.x+w.y+w.z);
    float3 a=f.u;
    if(_Type==0)a.z*=.46;
    half3 g=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    float grain=dot(g,float3(.299,.587,.114))*_Map.y;
    float3 base=f.c.rgb*lerp(1,clamp(grain,.28,2.15),_Map.z);
    if(_Type==1){
        float oxide=tex2D(_MainTex,float2(a.z+a.x*.36,a.y*.17)).r;
        base=lerp(base,float3(.123,.043,.017)*grain,smoothstep(.12,.28,oxide)*.59);
    }
    float2 q=p.xz+float2(.42,.295)*p.y;
    float2 uv=(q+float2(35,62))/70;
    float2 d=float2(.00063,.00063);
    float near=(2*obscured(uv,p.y)+obscured(uv+d,p.y)+obscured(uv-d,p.y)+obscured(uv+float2(d.x,-d.y),p.y)+obscured(uv+float2(-d.x,d.y),p.y))/6;
    float far=smoothstep(.45,1.13,tex2D(_Far,(q+float2(66,271))/float2(96,288)).r*100-67-p.y);
    float shadow=lerp(far,near,saturate(31*min(min(uv.x,uv.y),min(1-uv.x,1-uv.y))));
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 light=lerp(float3(.16,.135,.113),float3(.59,.71,.78),.5+.5*n.y)*(1-.46*shadow);
    light+=float3(2.02,1.54,.99)*(1-shadow)*saturate(dot(sun,n));
    float3 lamp=p-float3(13.4,2.41,-14.3);
    light+=float3(5.3,2.43,.85)/(1+.71*dot(lamp,lamp));
    lamp=p-float3(8.1,2.36,-18.9);
    light+=float3(3.61,1.47,.52)/(1+dot(lamp,lamp));
    if(abs(p.y)<1.4&&abs(p.z+17)<14){
        float2 feet=tex2D(_Feet,(p.xz+float2(0,17))/48+.5).rg;
        light*=1-.79*saturate(dot(feet,1-smoothstep(.036,.58,abs(p.y-float2(0,.85)))));
    }
    if(abs(p.x+9.58)<4&&abs(p.z+197)<6){
        float3 loft=p-float3(-9.58,-46.33,-197);
        float s=loft.x>0?1:-1;
        float j=clamp(round(-loft.z/1.503),-2,2);
        float3 wick=loft-float3(s>0?1.83:-1.87,1.822+.278*cos(j*2+s),-1.503*j);
        if(s<0||j!=0)light+=(j==0?float3(1,3.8,4.8):float3(5.2,2,.46))/(1+dot(wick,wick)*2.7);
    }
    float rim=pow(1-saturate(dot(n,v)),4);
    float3 r=reflect(-v,n);
    float wet=1-smoothstep(.2,3.1,f.p.y+.36*grain);
    base*=1-.38*wet;
    float3 spec=float3(1.36,1.03,.53)*pow(saturate(dot(n,normalize(v+sun))),44)*(1-shadow);
    spec+=float3(.14,.2,.25)*(.31*rim+.38*smoothstep(.01,.21,r.y)+.26*pow(1-saturate(abs(r.y)),6));
    float3 c=base*light+spec*(_Map.w+.32*wet);
    c=c/(1+.62*c);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*3.44);
    c=lerp(c,float3(.19,.286,.339),1-exp(-dist*.00165));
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
