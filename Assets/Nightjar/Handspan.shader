Shader "Nightjar/Handspan" {
Properties {
    _StationsA ("First four stops",Vector)=(0,1,2,3)
    _StationsB ("Next four stops",Vector)=(4,5,6,7)
    _End ("Ninth stop",Float)=8
    _Count ("Stops",Float)=9
    _Half ("Half span",Float)=2.6
}
SubShader {
    Tags { "Queue"="Geometry" "RenderType"="Opaque" "DisableBatching"="True" }
    CGINCLUDE
 #include "UnityCG.cginc"
 #include "Assets/Nightjar/Daywatch.cginc"
        float4 _StationsA, _StationsB;
        float _End, _Half, _Count;
        struct Input { float4 vertex:POSITION; float3 normal:NORMAL; float4 tint:COLOR; float2 code:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct Varying { float4 pos:SV_POSITION; half3 rgb:COLOR; float3 n:TEXCOORD0; float3 world:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
        Varying vert(Input v){
            Varying o;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_INITIALIZE_OUTPUT(Varying,o);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            float3 p=v.vertex.xyz;
            float3 n=v.normal;
            float z=unity_ObjectToWorld._m23;
            float3 forward=normalize(mul((float3x3)unity_ObjectToWorld,float3(0,0,1)));
            float3 rgb=GammaToLinearSpace(v.tint.rgb);
            if(v.code.x>.5){
                // One pitch per station. Beyond the last stop the car turns and the small vane swings round.
                float4 dz1=(_StationsA.yzwx-_StationsA); dz1.w=_StationsB.x-_StationsA.w;
                float4 dz2=(_StationsB.yzwx-_StationsB); dz2.w=_End-_StationsB.w;
                float distance=dot(saturate((z-_StationsA)/max(1,dz1)),float4(1,1,1,1))
                              +dot(saturate((z-_StationsB)/max(1,dz2)),float4(1,1,1,1));
                float at=min(_Count-1,distance);
                if(v.code.x<2.5){
                    if(v.code.x>1.5){
                        float2 axis=float2(forward.z,sqrt(saturate(1-forward.z*forward.z)));
                        float2x2 turn=float2x2(axis.x,-axis.y,axis.y,axis.x);
                        p.zy=mul(turn,p.zy-float2(0,2.437))+float2(0,2.437);
                        n.zy=mul(turn,n.zy);
                    }
                    p.z+=_Half*(2*at/(_Count-1)-1);
                }else{
                    // A warm inlay under the station nearest the running index.
                    float warm=1-smoothstep(.045,.28,abs(v.code.y-at));
                    rgb=lerp(rgb,float3(1.5,.53,.065),warm);
                }
            }
            o.pos=UnityObjectToClipPos(float4(p,1));
            o.world=mul(unity_ObjectToWorld,float4(p,1)).xyz;
            o.n=UnityObjectToWorldNormal(n);o.rgb=rgb;
            return o;
        }
 ENDCG
 Pass {
        Cull Off
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 3.5
        #pragma multi_compile_instancing
        half4 frag(Varying i):SV_Target {
            UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
            float3 V=_WorldSpaceCameraPos-i.world;
            float d=max(length(V),.0001);V/=d;
            float3 n=normalize(i.n);n*=dot(V,n)<0?-1:1;
            float3 L=YardBeam(normalize(float3(-.42,1,-.295)));
            float3 c=i.rgb*(.85+.23*n.y+.34*saturate(dot(n,L)));
            c+=float3(.105,.076,.049)*pow(saturate(dot(normalize(V+L),n)),43);
            c=lerp(c,float3(.23,.39,.48),1-exp(-d*.000315));
            c=YardLit(c);
            #ifdef UNITY_COLORSPACE_GAMMA
            c=LinearToGammaSpace(c);
            #endif
            return half4(c,1);
        }
        ENDCG
    }
 Pass {
  Name "ShadowCaster"
  Tags { "LightMode"="ShadowCaster" }
  Cull Off ZWrite On ZTest LEqual
  CGPROGRAM
  #pragma target 4.5
  #pragma vertex vert
  #pragma fragment depthFrag
  #pragma multi_compile_instancing
  float4 depthFrag(Varying i):SV_Target {
   UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
   return 0;
  }
  ENDCG
 }
}
}
