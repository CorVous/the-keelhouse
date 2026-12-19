Shader "Nightjar/Undertone" {
 Properties {
   _Growth ("Shell ridges",2D)="gray"{}
   _Rock ("Rock face",2D)="gray"{}
   _Stone ("Schist",Float)=0
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
 sampler2D _Growth,_Rock;
 float _Stone;
 struct InV {float4 pos:POSITION;float3 n:NORMAL;float4 col:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct V {float4 p:SV_POSITION;float3 q:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float2 uv:TEXCOORD2;UNITY_VERTEX_OUTPUT_STEREO};
 V vert(InV i){
    V o;
    UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(V,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=UnityObjectToClipPos(i.pos);o.q=mul(unity_ObjectToWorld,i.pos).xyz;
    o.n=UnityObjectToWorldNormal(i.n);o.c=i.col;o.uv=i.uv;return o;
 }
 half4 frag(V i,float facing:VFACE):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 q=i.q-float3(-194,0,-304),n=normalize(i.n);
    float3 view=_WorldSpaceCameraPos-i.q;
    float d=length(view);view/=max(.001,d);
    n*=dot(view,n)<0?-1:1;
    float3 axis=normalize(float3(-q.x,61-q.y,-q.z));
    float3 beam=YardBeam(normalize(float3(-.25,.95,.19)));
    float pool=1-smoothstep(4,32,length(q.xz-float2(.16,-.15)*(61-q.y)));
    float3 color;
    if(_Stone>.5){
        float3 p=q;
        p.y+=q.x*.236+q.z*.143;
        float3 w=pow(abs(n),4);w/=max(.0001,w.x+w.y+w.z);
        float3 rock=tex2D(_Rock,p.zy*.123).rgb*w.x+tex2D(_Rock,p.xz*.123).rgb*w.y+tex2D(_Rock,p.xy*.123).rgb*w.z;
        float2 detail=float2(p.x+p.z*.613,p.y);
        float m=tex2D(_Rock,detail*.51).r;
        float layers=sin(6*p.y+rock.g*11+1.23*sin(.76*p.x));
        float s=saturate(.15+2.23*rock.r+1.3*m+.057*layers);
        float damp=1-smoothstep(.05,1.74,q.y-.72*rock.b);
        float face=saturate(dot(axis,n));
        float wash=.016+.055*face*face+.081*max(n.y,0);
        float glint=pow(saturate(dot(n,normalize(view+axis))),8);
        float wet=smoothstep(-.6,-.43,q.y);
        color=(float3(.54,.69,.82)*s*wash*(.47+i.c.r*.69)+
              float3(.46,.53,.61)*glint*(.044+.38*damp)*s)*lerp(1,.59,damp);
        color*=.36+.64*wet;
        color*=.34+.66*smoothstep(-.64,.34,q.y);
        color+=float3(.038,.038,.032)*smoothstep(.75,.99,s)*saturate(n.y);
    }else{
        float2 p=q.xz+float2(.739,1.141)*q.y;
        float4 rough=tex2D(_Growth,p*.174)-.5;
        float4 chips=tex2D(_Growth,p*2.746)-.5;
        float t=i.uv.x+.214*rough.a+.091*rough.r+.033*chips.b;
        float f=saturate(1-fwidth(t)*3);
        float rib=sin(19.7*t+1.3*rough.r);
        float edge=smoothstep(.61,.998,rib)*f;
        float stepLine=smoothstep(.74,.99,cos(101*t))*saturate(1-fwidth(t)*15);
        float3 grain=normalize(n+float3(rough.r+.5*chips.r,rough.g+.34*chips.g+rib*f*.43,rough.b+.41*chips.b)*.139);
        float nv=saturate(dot(grain,view)),rim=pow(1-nv,3);
        float3 h=normalize(beam+view);
        float peak=saturate(dot(grain,h));
        float dome=pow(saturate(dot(grain,normalize(axis+view))),15);
        float sun=pow(peak,65)*1.65+.37*pow(peak,11);
        float sheen=pow(saturate(dot(grain,normalize(float3(.86,.36,-.17)+view))),30);
        float sky=saturate(dot(grain,axis));
        float3 field=float3(.54,.65,.79)*(.046+.28*sky+.117*rim+.31*dome);
        float phase=8.8*nv+.82*rough.g+.188*t+i.c.b*4+.86*q.y;
        float3 interference=.5+.5*cos(phase+float3(.2,2.36,4.48));
        float3 pearl=lerp(float3(.47,.44,.41),float3(.87,.92,1.08),sky);
        pearl*=1+.14*chips.b+.19*rough.a+.35*edge+.28*stepLine;
        pearl+=interference*(.23+rim*.16);
        color=field*pearl*(.63+pool*.92);
        color+=float3(.66,.79,.92)*(sun*(.21+pool)+.27*sheen+.12*rim);
        color+=float3(.056,.036,.019)*pow(saturate(-grain.y),3);
        color+=interference*(.022+.043*rim)*(.5+.91*sky);
        color*=lerp(1,.29,i.c.g)*(.72+.29*i.c.r);
    }
    float air=1-exp(-max(d-9,0)*.0054);
    color=lerp(color,float3(.031,.055,.085),air);
    color=lerp(color,float3(.18,.29,.36),1-exp(-max(0,d-120)*.0002));
    color=YardLit(BasinSightline(color,i.q));
    #ifdef UNITY_COLORSPACE_GAMMA
    color=LinearToGammaSpace(color);
    #endif
    return half4(color,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
}
