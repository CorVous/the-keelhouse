Shader "Nightjar/Fleece" {
 Properties{
 _MainTex("Oak",2D)="white"{}
 _Bronze("Copper",2D)="white"{}
 _Stone("Kiln",2D)="gray"{}
 _Salt("Weather",2D)="gray"{}
 _Field("Sun",2D)="black"{}
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 #include "Assets/Nightjar/KeelLocal.cginc"
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 sampler2D _MainTex,_Bronze,_Salt,_Stone,_Field;
 struct Input{float4 pos:POSITION;float3 norm:NORMAL;float4 color:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half4 col:COLOR;float2 uv:TEXCOORD2;UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.p=mul(unity_ObjectToWorld,a.pos).xyz;o.n=UnityObjectToWorldNormal(a.norm);
    o.clip=UnityWorldToClipPos(o.p);o.uv=a.uv;o.col=half4(GammaToLinearSpace(a.color.rgb),a.color.a);return o;
 }
 float exposure(float2 uv,float y,float2 gx,float2 gy){return smoothstep(-.447,-.047,y-(tex2Dgrad(_Field,uv,gx,gy).r*289+818));}
 half4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p,v=_WorldSpaceCameraPos-p;float d=length(v);v/=max(d,.0001);
    float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
    float3 a=abs(n),color=i.col.rgb;
    float2 q=a.y>max(a.z,a.x)?p.xz:a.x>a.z?p.zy:p.xy;
    float k=round(i.col.a*255);
    float wear=tex2D(_Salt,q*.343).r;
    float spec=.062;
    float3 L=YardBeam(normalize(float3(-.42,1,-.295))),h=normalize(L+v);
    float2 st=(p.xz+float2(.42,.295)*p.y+float2(-460,-1322))/float2(462,416);
    float2 b=float2(.00043,0);
    float sun=1;
    float2 gx=ddx(st),gy=ddy(st);
    [branch] if(all(st>=0)&&all(st<=1))sun=(exposure(st+b,p.y,gx,gy)+exposure(st-b,p.y,gx,gy)+exposure(st+b.yx*.56,p.y,gx,gy)+exposure(st-b.yx*.56,p.y,gx,gy))*.25;
    float sky=n.y*.5+.5;
    float lambert=saturate(dot(n,L));
    if(k==8||k==9){
        float striae=tex2D(_MainTex,i.uv*float2(.43,1.31)).g;
        color*=clamp(.79+.9*striae+.13*wear,.7,1.52);
        spec=k==8?.116:.032;
    }else if(k==1){
        float3 grain=tex2D(_MainTex,i.uv).rgb;
        color*=clamp(grain*2.97,.37,1.56);spec=.085;
    }else if(k==2){
        spec=.49;
        color*=clamp(.49+tex2D(_Bronze,q*.71).g*2.52,.59,1.62);
        color=lerp(color,float3(.051,.19,.175),smoothstep(.14,.52,wear)*.78);
    }else if(k==3){
        color*=clamp(.82+tex2D(_Stone,q*.412).r*1.22,.76,1.19);
        spec=.154;
    }else if(k==4){
        color*=clamp(.52+tex2D(_Stone,q*.31).r*2.31,.4,1.3);
    }else if(k==5){
        color*=clamp(tex2D(_MainTex,q*float2(.48,.85)).rgb*2.78,.48,1.45);
    }else{
        color*=.91+.11*tex2D(_Bronze,q*.41).r+.31*wear;
    }
    float3 light=lerp(float3(.17,.218,.253),float3(.57,.676,.79),sky)*(.73+.27*sun);
    light+=float3(1.36,1.07,.76)*(sun*lambert);
    [branch] if(d<42)light+=YardLocal(min(.66,KeelLocalL0(p,n*.021,n,2))*saturate(1-d/42));
    float3 rgb=color*light;
    rgb+=spec*(sun*float3(1.25,.85,.59)*pow(saturate(dot(n,h)),48)+float3(.21,.25,.28)*pow(1-saturate(dot(n,v)),4));
    if(k==8){
        float rim=pow(1-saturate(dot(n,v)),3);
        rgb+=color*(.093+.33*rim+.16*sun*abs(dot(n,L)));
    }
    if(k==6)rgb+=YardLocal(color*float3(2.1,1.35,.54));
    rgb=lerp(rgb,float3(.23,.39,.48),1-exp(-d*.000315));
    rgb=YardLit(rgb);
    #ifdef UNITY_COLORSPACE_GAMMA
    rgb=LinearToGammaSpace(rgb);
    #endif
    return half4(rgb,1);
 }
 ENDCG
 }
 UsePass "Hidden/Nightjar/Yard Depth/SHADOWCASTER"
 }
}
