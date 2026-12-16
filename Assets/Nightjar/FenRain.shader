Shader "Nightjar/Falling into a bowl" {
 SubShader{
 Tags{"Queue"="Transparent+120" "RenderType"="Transparent" "DisableBatching"="True"}
 Pass{
 ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
 struct I {float4 p:POSITION;float4 u:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct O {float4 p:SV_POSITION;float fade:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
 O vert(I i){
    O o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_OUTPUT(O,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float period=17.196;
    float life=frac((_Time.y+-i.u.y*2.866)/period)*period;
    float fall=sqrt(i.u.x/4.905);
    float t=life-fall;
    if(dot(i.u.zw,i.u.zw)<.1){
        i.p.y-=min(4.905*life*life,i.u.x);
        o.fade=.82*smoothstep(0,.28,life)*(1-step(0,t));
    }else{
        float r=saturate(t*.81);
        i.p.xz+=i.u.zw*(r*.28-.987);
        o.fade=(1-r)*.58*step(0,t);
    }
    o.p=UnityObjectToClipPos(i.p);return o;
 }
 half4 frag(O i):SV_Target{return half4(YardLit(float3(.56,.78,.87)),i.fade);}
 ENDCG
 }
 }
}
