Shader "Nightjar/Forewater" {
 Properties {
 _MainTex("Surface",2D)="white"{}
 _Scale("Surface gain",Vector)=(1,1,1,0)
 _Kind("Role",Float)=0
 _SampleTime("Camera time",Float)=-1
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
 sampler2D _MainTex;
 float4 _Scale;
 float _Kind,_SampleTime;
 struct vi{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float4 center:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct vf{float4 clip:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 float seconds(){return _SampleTime<0?_Time.y:_SampleTime;}
 float3 station(float3 p,float t){
    float3 d=p-float3(530.26,-5.87,3222.09);
    float x=dot(d.xz,float2(.93675,-.35));
    float z=dot(d.xz,float2(.35,.93675));
    float span=saturate((abs(x)-.43)/2);
    float flap=1.54*t-1.85*span-.94*z;
    float a=.46*sin(flap)*span;
    float bend=abs(x)*span*(.39*sin(flap)-.063);
    float sweep=x*(cos(a)-1);
    float tail=max(0,z-1);
    float3 move=float3(.164*sin(t*.48),.121*sin(1.54*t-1.1),.197*cos(t*.59));
    return p+move+float3(.93675*sweep+.099*tail*sin(t*1.54-z*1.35),bend+.034*sin(1.54*t+z)*x+.032*tail*cos(t-z),-.35*sweep);
 }
 vf vert(vi v){
    UNITY_SETUP_INSTANCE_ID(v);vf f;UNITY_INITIALIZE_OUTPUT(vf,f);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(f);
    float3 p=mul(unity_ObjectToWorld,v.p).xyz;
    float3 n=UnityObjectToWorldNormal(v.n);
    float t=seconds();
    if(_Kind==4){
        float3 e=normalize(cross(n,abs(n.y)>.91?float3(0,0,1):float3(0,1,0)));
        float3 u=cross(n,e);
        float3 cp=station(p,t);
        n=normalize(cross(station(p+.028*e,t)-cp,station(p+.028*u,t)-cp));p=cp;
    }
    if(_Kind==5||_Kind==10){
        float3 c=v.center.xyz;float3 local=p-c;
        float ph=v.center.w+6*c.x+2*c.z;
        float wash=sin(t*.72+ph);
        float3 ahead=float3(cos(v.center.w),0,sin(v.center.w));
        float3 side=float3(-ahead.z,0,ahead.x);
        p+=side*(sin(16*t+ph)*.17*max(0,-dot(local,ahead)));
        if(_Kind==5){
            p+=station(c,t)-c;
            p+=ahead*(.15*sin(t*2.71+ph))+float3(0,-.033+.079*wash,0);
        }else{
            float sweep=.56*t+.38*sin(c.x);
            float yaw=-sweep;
            float a=cos(yaw),b=sin(yaw);
            p=c+float3(a*(p.x-c.x)-b*(p.z-c.z),p.y-c.y,b*(p.x-c.x)+a*(p.z-c.z));
            p+=float3(.89*sin(sweep),.16*wash,.89*cos(sweep));
        }
    }
    f.p=p;f.n=n;f.c=half4(GammaToLinearSpace(v.c.rgb),v.c.a);
    f.clip=mul(UNITY_MATRIX_VP,float4(p,1));return f;
 }
 float caustic(float3 p,float t){
    float2 q=float2(p.x+.44*p.y,p.z+.54*p.y);
    float a=sin(dot(q,float2(2.74,1.2))+t*1.03);
    float b=sin(dot(q,float2(-1.9,2.1))+a+t*.68);
    float c=sin(dot(q,float2(2.12,-3.25))+b-t*.74);
    return pow(saturate(1-abs(a+b+.65*c)*.92),5)+.37*pow(saturate(1-abs(c-a*.65)),9);
 }
 half4 frag(vf f):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
    float3 s=f.p-float3(530,0,3212);
    float3 eye=_WorldSpaceCameraPos-f.p;
    float dist=max(.0001,length(eye));float3 v=eye/dist;
    float3 n=normalize(f.n);n*=dot(v,n)<0?-1:1;
    float3 sun=YardBeam(normalize(float3(-.42,1,-.295)));
    float rim=pow(1-saturate(dot(n,v)),4);
    float spec=pow(saturate(dot(normalize(v+sun),n)),32);
    float3 q=s/_Scale.x;if(_Kind==0)q.x*=.42;
    float3 w=pow(abs(n),5);w/=max(.001,w.x+w.y+w.z);
    float3 tex=tex2D(_MainTex,q.zy).rgb*w.x+tex2D(_MainTex,q.xz).rgb*w.y+tex2D(_MainTex,q.xy).rgb*w.z;
    float g=dot(tex,float3(.299,.587,.114))*_Scale.y;
    float3 base=f.c.rgb*lerp(1,clamp(g,.25,2),_Scale.z);
    float3 light=lerp(float3(.18,.21,.25),float3(.68,.79,.83),.5+.5*n.y);
    float exposed=smoothstep(-180,-138,s.z);
    float3 rgb=base*(light+float3(1.61,1.28,.928)*saturate(dot(n,sun))*exposed)+_Scale.w*(spec*exposed+rim*.25);
    float t=seconds();
    bool wet=_Kind==3||_Kind==4||_Kind==5||_Kind==10;
    if(wet){
        float glow=caustic(s,t);
        float top=saturate(.5+.5*n.y);
        float3 key=float3(.36,.81,.91)*(.12+top*.83)+float3(.26,.6,.63)*saturate(dot(n,normalize(float3(.2,-1,-.48))));
        key+=float3(1.47,1.32,.95)*(glow*.71+.55)*saturate(dot(n,normalize(float3(.21,.95,-.37))));
        if(_Kind==5||_Kind==10)key+=float3(1.41,.92,.66);
        rgb=base*key+float3(.48,.81,.88)*(.21*rim+.43*spec);
        if(_Kind==4){
            float side=saturate(.5+.42*n.x-.41*n.z);
            rgb*=.57+.64*side+.17*g;
            rgb+=base*float3(.16,.20,.17)*(.18+.68*glow+.35*side);
            rgb+=float3(.15,.42,.53)*(.18+glow)*top;
        }
        if(_Kind==3)rgb*=1.31+.55*glow;
        if(_Kind==5)rgb*=2.15;
        float depth=max(0,dist-3.1);
        float haze=1-exp(-.047*depth);
        float shaft=pow(saturate(.5+.5*sin(.82*s.x+.39*s.y+sin(s.z*1.2+t*.5))),5);
        float3 water=lerp(float3(.004,.054,.086),float3(.024,.305,.41),saturate((s.y+19)*.058));
        rgb=lerp(rgb,water*(.91+.23*shaft),haze);
    }else if(abs(s.z)<8.8&&abs(s.x)<59&&s.y<4){
        float underwater=saturate((2-s.y)*.18);
        float ca=caustic(s,t);
        float3 ambient=lerp(float3(.51,.56,.63),float3(.081,.209,.248),underwater);
        float3 sky=float3(.25,.68,.78)*(.14+.86*saturate(dot(n,normalize(float3(0,.51,1)))))*(.5+.5*saturate((s.z+5)*.12));
        float3 d=s-float3(2.7,-7.41,4.67);
        float3 h=s-float3(-3.69,-6.02,6.64);
        float3 j=float3(abs(frac((s.x+6)/12)-.5)*12,s.y+6.53,s.z+5.18);
        float lamp=(.54+.46*dot(n,normalize(-d)))/(.078+dot(d,d))+
         (.51+.49*dot(n,normalize(-h)))/(.17+dot(h,h))+.54/(.17+dot(j,j));
        float3 illumination=ambient+sky*(.64+ca*.81)+float3(2.14,1.02,.32)*lamp;
        rgb=base*illumination+float3(.182,.54,.59)*(.12*rim+.024*ca)*underwater;
        float3 r=reflect(-v,n);
        rgb+=_Scale.w*(.65*pow(saturate(r.z),9)+.86*pow(saturate(dot(r,normalize(-d))),18)*lamp);
        if(_Kind==2&&abs(s.y+8.7)<.024){
            float2 tile=frac(s.xz*.78);
            float2 edge=min(tile,1-tile);
            rgb*=.64+.36*smoothstep(.001,.011,min(edge.x,edge.y));
            rgb*=.76+.24*smoothstep(0,.6,5.73+s.z);
        }
    }
    if(_Kind==2 && s.y>2 && abs(s.z)>6 && n.y>.72){
        float2 tile=(s.xz+float2(.25,.18))*float2(.72,.76);
        float2 lines=abs(frac(tile+.5)-.5);
        float2 seam=(1-smoothstep(.003,.012+fwidth(tile)*.42,lines))*saturate(.035/max(.0001,fwidth(tile)));
        float tone=frac(sin(dot(floor(tile),float2(11.928,44.29)))*471.4);
        rgb*=float3(.9,.88,.86)*(.83+.24*tone-.56*max(seam.x,seam.y));
    }
    if(f.c.a<.085)rgb=YardLocal(f.c.rgb*5.4);
    rgb=rgb/(1+.67*rgb);
    rgb=lerp(rgb,float3(.27,.405,.48),1-exp(-dist*.00155));
    rgb=YardLit(BasinSightline(rgb,f.p));
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return half4(rgb,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack Off
}
