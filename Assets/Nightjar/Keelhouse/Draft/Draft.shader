Shader "Nightjar/Wind scoop" {
 Properties{
 _MainTex ("Sheets",2D)="white"{}
 _Shade ("Direct shade",2D)="black"{}
 _Library ("Reading room sun",2D)="black"{}
 _Feet ("Floor contact",2D)="black"{}
 _Finish ("Finish",Vector)=(1,1,1,0)
 _Origin ("Yard",Vector)=(0,0,0,0)
 _Kind ("Material",Float)=0
 _Trim ("Heading",Float)=0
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
 sampler2D _MainTex,_Shade,_Library,_Feet;
 float _Kind,_Trim;
 float4 _Finish,_Origin;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 pos:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;float3 objectPos:TEXCOORD2;half3 objN:TEXCOORD3;UNITY_VERTEX_OUTPUT_STEREO};
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    if(_Kind==4){
        float lengthwise=v.p.x;
        float phase=lengthwise*3.1-_Time.y*6+v.p.y*.74;
        float yaw=(_Trim-.5)*1.31;
        v.p.z=sin(yaw)*lengthwise+.073*lengthwise*sin(phase);
        v.p.x=cos(yaw)*lengthwise*.967;
        v.p.y+=lengthwise*(.048*cos(phase*1.18)-.018*lengthwise);
        v.n=normalize(float3(-sin(yaw)-.21*lengthwise*cos(phase),.19,cos(yaw)));
    }
    f.clip=UnityObjectToClipPos(v.p);f.pos=mul(unity_ObjectToWorld,v.p).xyz;
    f.objectPos=v.p.xyz;f.objN=v.n;f.n=UnityObjectToWorldNormal(v.n);f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);return f;
 }
 float cover(float2 uv,float h){return smoothstep(.24,.63,tex2D(_Shade,uv).r*129-6-h);}
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 p=f.pos-_Origin.xyz,n=normalize(f.n),v=_WorldSpaceCameraPos-f.pos;
    float dist=length(v);v/=max(.001,dist);n*=dot(n,v)<0?-1:1;
    float3 w=pow(abs(f.objN),7);w/=max(.001,w.x+w.y+w.z);
    float3 a=f.objectPos/_Finish.x;
    half3 grain=tex2D(_MainTex,a.zy).rgb*w.x+tex2D(_MainTex,a.xz).rgb*w.y+tex2D(_MainTex,a.xy).rgb*w.z;
    float g=dot(grain,float3(.299,.587,.114))*_Finish.y;
    float3 base=f.c.rgb*lerp(1,clamp(g,.27,1.98),_Finish.z);
    if(_Kind==0){
        float stain=tex2D(_MainTex,a.xz*.131+a.y*.046).g;
        float streak=tex2D(_MainTex,float2(a.z+.63*a.x,a.y*.15)).r;
        float salt=smoothstep(.12,.25,stain+streak*.47);
        float oxide=smoothstep(.005,.061,f.c.g-f.c.r);
        base=lerp(base,base*float3(.68,1.37,1.28)+float3(.024,.157,.122)*g,oxide*salt);
        base+=float3(.064,.035,.013)*(1-salt)*oxide*saturate(1.4-g);
        base+=oxide*float3(.002,.071,.058);
        base+=float3(.21,.025,.007)*smoothstep(.13,.51,f.c.r-f.c.g);
    }
    float2 uv=(p.xz+float2(.42,.295)*p.y+float2(-106,46))/196;
    float2 px=float2(.00057,.00057);
    float shade=(cover(uv,p.y)*2+cover(uv+px,p.y)+cover(uv-px,p.y)+cover(uv+float2(-px.x,px.y),p.y)+cover(uv+float2(px.x,-px.y),p.y))/6;
    shade*=saturate(67*min(min(uv.x,1-uv.x),min(uv.y,1-uv.y)));
    float duct=1-smoothstep(79,167,p.x);
    duct*=smoothstep(-179,-78,p.x);
    float iz=min(abs(p.z-49),min(abs(p.z+68),abs(p.z-160)));
    duct*=1-smoothstep(14,20,iz);
    float3 q=p-float3(-214,42,0);
    bool library=all(abs(q)<float3(14,11,14));
    if(library){
        float2 tc=(q.xz+float2(.42,.295)*q.y)/30+.5;
        shade=smoothstep(.091,.24,tex2D(_Library,tc).r*16-4-q.y);
    }
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float3 sky=lerp(float3(.172,.13,.124),float3(.60,.68,.76),.5+.5*n.y);
    float3 light=sky*(1-.48*shade)+float3(2.13,1.47,.85)*saturate(dot(n,sun))*(1-shade);
    light=lerp(light,float3(.14,.235,.285)+.48*pow(saturate(dot(n,normalize(float3(.82,.3,.4)))),2),duct);
    float3 bulb=p-float3(178,27.1,43.7);
    light+=float3(3.98,1.81,.66)/(1+.31*dot(bulb,bulb));
    float band=abs(frac(p.x/28+.5)-.5)*28;
    light+=duct*(float3(5.78,2.01,.64)/(1+.15*(band*band+pow(abs(p.y-44),2)+iz*iz)));
    if(library){
        float3 lamp=q-float3(clamp(round(q.x/2.08),-1,1)*2.08,2.26,2.37);
        light+=float3(2.76,1.24,.48)/(.77+dot(lamp,lamp)*1.9);
        float2 feet=tex2D(_Feet,q.xz/48+.5).rg;
        light*=1-.77*saturate(dot(feet,1-smoothstep(.04,.54,abs(q.y-float2(0,.97)))));
    }
    float rim=pow(1-saturate(dot(n,v)),4);
    float3 r=reflect(-v,n);
    float3 spec=float3(1.25,.92,.54)*pow(saturate(dot(n,normalize(sun+v))),39)*(1-shade);
    spec+=float3(.18,.26,.29)*(.55*rim+.39*smoothstep(.01,.19,r.y)+.26*pow(1-saturate(abs(r.y)),8));
    float3 c=light*base+_Finish.w*spec*(1-.76*duct)+sky*.087*rim;
    if(_Kind==7){
        float ripples=sin(19*p.y+14*_Time.y+17*p.z)+sin(38*p.y+29*_Time.y+30*p.x);
        float radial=length(p.xz-float2(162.25,57.4));
        float foam=lerp(ripples,sin(41*radial-8*_Time.y),saturate(abs(n.y)));
        c+=float3(.19,.49,.46)*(.6+rim+pow(saturate(.5+.49*foam),5));
    }
    c=c/(1+.64*c);
    if(f.c.a<.12)c=YardLocal(f.c.rgb*3.19);
    c=lerp(c,float3(.19,.286,.339),1-exp(-dist*.00165));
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
