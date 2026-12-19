Shader "Nightjar/Weather" {
 Properties{
 _MainTex("Oak",2D)="white"{}
 _Bronze("Copper",2D)="white"{}
 _Stone("Kiln",2D)="gray"{}
 _Salt("Weather",2D)="gray"{}
 _Field("Sun",2D)="black"{}
 }
 SubShader{
 Tags{"RenderType"="Opaque" "Queue"="Geometry"}
 CGINCLUDE
 #include "UnityCG.cginc"
 // WeatherBuild.WsLead is the eye at the wire house. The whole train
 // shares one field, including the reduced meshes welded into quarters.
 float3 WeatherOffset(float3 p,float2 uv,float tag){
    float3 lead=p-float3(226.5722,539.2618,-176.6);
    float3 offset=0;
    // The rigging is on the outboard side, above the last fairlead.
    if(lead.x<0 && lead.y>1){
        float reach=length(lead);
        float load=smoothstep(1,15,lead.y)*smoothstep(0,9,-lead.x);
        float time=_Time.y-reach*.014;
        // A travelling gust pulls across the line and then unloads.
        // Remove the axial component to keep the wire under tension.
        float gust=sin(time*.71)+.39*sin(time*1.13+.63);
        float3 wind=float3(.76,.44,.24);
        float3 lateral=wind-lead*(dot(lead,wind)/max(1,dot(lead,lead)));
        offset=lateral*(load*min(.255,.0039*reach)*gust);
    }
    if(tag==7 && uv.x>0){
        float phase=dot(p,float3(-.184,.082,.226))+uv.y*3.6-_Time.y*2.74;
        offset.y+=uv.x*(sin(phase)+.26*sin(phase*2.1+1.31));
    }
    return offset;
 }
 ENDCG
 Pass{
 Tags{"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 #include "Packages/red.sim.lightvolumes/Shaders/LightVolumes.cginc"
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 sampler2D _MainTex,_Bronze,_Salt,_Stone,_Field;
 struct Input{float4 pos:POSITION;float3 norm:NORMAL;float4 color:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out{float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;half4 col:COLOR;float2 uv:TEXCOORD2;float3 bind:TEXCOORD3;UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input a){
    UNITY_SETUP_INSTANCE_ID(a);Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.bind=mul(unity_ObjectToWorld,a.pos).xyz;
    o.p=o.bind+WeatherOffset(o.bind,a.uv,round(a.color.a*255));
    o.n=UnityObjectToWorldNormal(a.norm);
    o.clip=UnityWorldToClipPos(o.p);o.uv=a.uv;o.col=half4(GammaToLinearSpace(a.color.rgb),a.color.a);return o;
 }
 float exposure(float2 uv,float y){return smoothstep(-.39,-.038,y-(tex2D(_Field,uv).r*490+370));}
 half4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 p=i.p,v=_WorldSpaceCameraPos-p;float d=length(v);v/=max(d,.0001);
    float3 n=normalize(i.n);if(dot(n,v)<0)n=-n;
    float3 a=abs(n),color=i.col.rgb;
    float2 q=a.y>max(a.z,a.x)?i.bind.xz:a.x>a.z?i.bind.zy:i.bind.xy;
    float k=round(i.col.a*255);
    float wear=tex2D(_Salt,q*.343).r;
    float spec=.062;
    float3 L=YardBeam(normalize(float3(-.42,1,-.295))),h=normalize(L+v);
    float2 st=(p.xz+float2(.42,.295)*p.y+float2(-320,270))/float2(256,544);
    float2 b=float2(.00037,0);
    float sun=(exposure(st+b,p.y)+exposure(st-b,p.y)+exposure(st+b.yx*.49,p.y)+exposure(st-b.yx*.49,p.y))*.25;
    if(k==7) sun=1;
    float sky=n.y*.5+.5;
    float lambert=saturate(dot(n,L));
    if(k==1){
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
    if(d<42)light+=YardLocal(min(.66,LightVolumeAdditiveSH_L0(p,n*.021,n,2))*saturate(1-d/42));
    float3 rgb=color*light;
    rgb+=spec*(sun*float3(1.25,.85,.59)*pow(saturate(dot(n,h)),48)+float3(.21,.25,.28)*pow(1-saturate(dot(n,v)),4));
    if(k==7){
        float through=.42+.42*max(0,-dot(n,L));
        rgb+=color*float3(1.32,1.08,.75)*through;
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
 Pass {
   Name "ShadowCaster"
   Tags { "LightMode"="ShadowCaster" }
   Cull Off ZWrite On ZTest LEqual
   CGPROGRAM
   #pragma target 4.5
   #pragma vertex depthVert
   #pragma fragment depthFrag
   #pragma multi_compile_shadowcaster
   #pragma multi_compile_instancing
   struct DepthOutput { V2F_SHADOW_CASTER; UNITY_VERTEX_OUTPUT_STEREO };
   DepthOutput depthVert(appdata_full v) {
      UNITY_SETUP_INSTANCE_ID(v);
      DepthOutput o;
      UNITY_INITIALIZE_OUTPUT(DepthOutput,o);
      UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
      float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
      v.vertex.xyz+=mul((float3x3)unity_WorldToObject,WeatherOffset(p,v.texcoord.xy,round(v.color.a*255)));
      TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
      return o;
   }
   float4 depthFrag(DepthOutput i):SV_Target { SHADOW_CASTER_FRAGMENT(i) }
   ENDCG
 }
 }
}
