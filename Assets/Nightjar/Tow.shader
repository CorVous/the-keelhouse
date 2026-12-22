Shader "Nightjar/First light"
{
 Properties {
    [NoScaleOffset] _VaultSkin("Stone",2D)="white"{}
    [NoScaleOffset] _PaintSkin("Oxide",2D)="white"{}
    [NoScaleOffset] _GripSkin("Bronze",2D)="white"{}
    [NoScaleOffset] _SaltSkin("Salt",2D)="black"{}
    _Metalwork("Crane iron",Float)=0
 }
 SubShader {
   Tags {"RenderType"="Opaque" "Queue"="Geometry"}
   Pass {
    Tags {"LightMode"="ForwardBase"}
    Cull Off
    CGPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #pragma multi_compile_instancing
    #pragma target 4.5
    #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
   #include "Assets/Nightjar/BasinAir.cginc"
    sampler2D _VaultSkin,_PaintSkin,_GripSkin,_SaltSkin;
    float _Metalwork;
    struct A {float4 p:POSITION;float3 normal:NORMAL;float4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID};
    struct B {float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half3 tint:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
    B vert(A a) {
        UNITY_SETUP_INSTANCE_ID(a);
        B b;UNITY_INITIALIZE_OUTPUT(B,b);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(b);
        b.clip=UnityObjectToClipPos(a.p);
        b.p=mul(unity_ObjectToWorld,a.p).xyz;
        b.n=UnityObjectToWorldNormal(a.normal);
        b.tint=GammaToLinearSpace(a.color.rgb);
        return b;
    }
    half4 frag(B i):SV_Target {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float3 p=i.p,delta=_WorldSpaceCameraPos-p;
        float dist=length(delta);
        float3 eye=delta/max(.0001,dist);
        float3 n=normalize(i.n);
        if(dot(n,eye)<0)n=-n;
        float3 a=abs(n),t=i.tint;
        float2 q=a.y>max(a.x,a.z)?p.xz:a.x>a.z?p.zy:p.xy;
        float paint=tex2D(_PaintSkin,q/52).g;
        float lime=tex2D(_VaultSkin,q/14).g;
        float wear=tex2D(_SaltSkin,q/float2(13,47)+.042*sin(q.yx*.07)).r;
        float brass=tex2D(_GripSkin,q/4.7).g;
        float3 l=YardBeam(normalize(float3(-.61,.76,-.47)));
        float glint=saturate(dot(normalize(l+eye),n));
        float lift=saturate(.5+.5*n.y);
        float facing=saturate(dot(n,l));
        float iron=saturate(_Metalwork+(p.y-270)*.05);
        iron=max(iron,_Metalwork);
        float warm=saturate((t.r-t.g)*4);
        float lamp=step(.97,t.r)*step(.4,t.g)*(1-step(.54,t.b))*step(173,p.y)*step(p.y,201)*step(p.z,-3370);
        float plate=saturate(iron*(1-smoothstep(.51,.73,t.b))*smoothstep(.015,.09,dot(t,float3(.28,.53,.19))));
        float shade=clamp(.65+.52*lime+(paint-.036)*3.12-.8*wear,.46,1.39);
        float3 oxide=lerp(float3(.205,.028,.011),float3(.62,.132,.027),saturate(t.r*2+warm*.31));
        float crane=step(-3020,p.z)*smoothstep(121,317,p.y);
        t=lerp(t,oxide,plate*crane*.88);
        float grain=tex2D(_VaultSkin,q/4.15).g;
        float fleck=tex2D(_SaltSkin,q/float2(24,64)+.16*lime).r;
        float3 base=t*clamp(shade*(.9+1.66*(grain-.7)+2.5*(paint-.034)),.41,1.47);
        base=lerp(base,base*float3(.48,.43,.36),saturate(fleck*1.64+wear*.7));
        base+=float3(.184,.087,.039)*smoothstep(.11,.45,wear)*.53;
        if(p.y<175&&p.z<-3320){
            float3 streak=lerp(float3(.46,.41,.34),float3(.21,.38,.29),saturate(1-p.y*.029));
            float marks=tex2D(_SaltSkin,q/float2(13,95)).r;
            base*=lerp(1,streak,saturate(1.96*marks+.43*(1-smoothstep(11,49,p.y))));
        }
        base=lerp(base,base*float3(.36,.63,.59),1-smoothstep(4,37,p.y+wear*45));
        float3 amb=lerp(float3(.056,.095,.112),float3(.53,.62,.81),lift);
        float recess=smoothstep(0,11,-3356-p.z);
        float roof=(1-smoothstep(175,184,p.y))*smoothstep(125,171,p.y);
        float shelter=1-.66*roof*saturate(.74-.026*(-3380-p.z))*recess;
        float3 rgb=base*(amb*.81+float3(1.47,1.14,.76)*facing)*shelter;
        rgb+=pow(glint,23)*lerp(.04,.7,iron)*(.35+brass)*float3(1,.77,.51);
        rgb+=t*wear*.53+float3(.017,.054,.051)*(1-lift)*saturate(1-p.y*.007);
        rgb+=YardLocal(lamp*float3(1.64,.51,.091));
        float haze=1-exp(-max(0,dist-33)*.00006);
        rgb=lerp(rgb,float3(.28,.43,.57),haze);
        rgb=YardLit(BasinSightline(rgb,p));
        #ifdef UNITY_COLORSPACE_GAMMA
        rgb=LinearToGammaSpace(rgb);
        #endif
        return half4(rgb,1);
    }
    ENDCG
   }
   UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
