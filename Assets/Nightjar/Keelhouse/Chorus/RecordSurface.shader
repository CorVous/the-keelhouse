Shader "Nightjar/Tidal inlay" {
 Properties{
   _MainTex ("Pigment",2D)="white"{}
   _Surface ("Local Z and Y, metal, polish",2D)="gray"{}
   _Amount ("Surface test",Range(0,1))=1
   _Rake ("Bench light",Vector)=(.47,.76,-.29,0)
   _Ink ("Atlas",Float)=1
   _Map ("Finish",Vector)=(1,0,0,.27)
 }
 SubShader{
   Tags{"RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True"}
   Pass{
    Tags{"LightMode"="ForwardBase"}
    Cull Off
    CGPROGRAM
    #pragma target 4.5
    #pragma vertex vert
    #pragma fragment frag
    #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
    #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
    sampler2D _MainTex,_Surface;
    float4 _Rake;
    float _Amount;
    struct vIn { float4 p:POSITION;float3 normal:NORMAL;half4 c:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
    struct vOut { float4 pos:SV_POSITION; float3 local:TEXCOORD0;float3 world:TEXCOORD1;float3 uv:TEXCOORD2;half3 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
    vOut vert(vIn v){
        UNITY_SETUP_INSTANCE_ID(v);vOut o;UNITY_INITIALIZE_OUTPUT(vOut,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        o.pos=UnityObjectToClipPos(v.p);o.world=mul(unity_ObjectToWorld,v.p).xyz;
        o.local=v.normal;o.c=GammaToLinearSpace(v.c.rgb);
        o.uv=float3(v.uv,abs(v.normal.x)*step(0,v.p.x));return o;
    }
    half4 frag(vOut i):SV_Target{
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        float3 view=_WorldSpaceCameraPos-i.world;
        float range=length(view);view/=max(.001,range);
        float front=smoothstep(.19,.83,i.uv.z);
        half3 baseColor=lerp(i.c,tex2D(_MainTex,i.uv.xy).rgb*1.23,front);
        float4 packedSurface=tex2D(_Surface,i.uv.xy);
        float amount=_Amount*front;
        float3 localN=normalize(i.local);
        float3 n=normalize(UnityObjectToWorldNormal(localN));
        if(dot(n,view)<0)n=-n;
        // Camera horizontal is local +Z on the orthographic sheets. Rotate it with
        // the actual workpiece, including on the sloping mounts in the different rooms.
        float3 relief=mul((float3x3)unity_ObjectToWorld,float3(0,packedSurface.g*2-1,packedSurface.r*2-1));
        n=normalize(n+(relief-n*dot(n,relief))*amount);
        float metal=lerp(.21,packedSurface.b,amount);
        float polish=lerp(.33,packedSurface.a,amount);
        float3 l=normalize(_Rake.xyz);
        float3 h=normalize(l+view);
        float3 V=reflect(-view,n);
        float3 sky=lerp(float3(.155,.235,.28),float3(.49,.6,.68),n.y*.5+.5);
        float3 ambient=sky+float3(.82,.67,.52)*saturate(dot(n,l));
        float3 specColor=lerp(.16,baseColor*1.39,metal);
        float shine=pow(saturate(dot(n,h)),lerp(16,126,polish*polish));
        float edge=pow(1-saturate(dot(n,view)),4);
        float strip=smoothstep(.61,.71,V.y)*(1-smoothstep(.71,.94,V.y));
        float3 col=baseColor*ambient*(1-.17*metal);
        col+=specColor*((.12+polish)*shine+.24*edge+.21*strip*polish);
        if(range<35)col+=YardLocal(min(1.7,LightVolumeAdditiveSH_L0(i.world,n*.025,n,2))*(baseColor+.09)*saturate(1-range/35));
        col=lerp(col,float3(.115,.155,.181),1-exp(-.005*range));
        col=YardLit(col);
        #ifdef UNITY_COLORSPACE_GAMMA
        col=LinearToGammaSpace(col);
        #endif
        return half4(col,1);
    }
    ENDCG
   }
   UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
