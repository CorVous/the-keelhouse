Shader "Hidden/Nightjar/Horizon recorder" {
    SubShader {
        Tags { "DisableBatching"="True" }
        Pass {
            Cull Off ZTest Always ZWrite Off
            CGPROGRAM
            #pragma target 5.0
            #pragma vertex vert
            #pragma geometry record
            #pragma fragment frag
            #include "UnityCG.cginc"
            // Editor-only replacement pass. Each submitted mesh stamps a distinct texel for CPU readback.
            float _SurveyIndex;
            float4 vert(float4 p : POSITION) : SV_POSITION { return float4(p.xyz,1); }
            struct Output {float4 clip : SV_POSITION;};
            [maxvertexcount(3)]
            void record(triangle float4 input[3] : SV_POSITION, uint id : SV_PrimitiveID, inout TriangleStream<Output> stream) {
                if(id!=0 || _SurveyIndex<1) return;
                uint slot=(uint)_SurveyIndex;
                uint width=(uint)_ScreenParams.x;
                float2 lower=float2(slot%width,slot/width);
                Output o;
                o.clip=float4((lower+float2(.01,.01))*2/_ScreenParams.xy-1,.5,1);stream.Append(o);
                o.clip=float4((lower+float2(.01,1.19))*2/_ScreenParams.xy-1,.5,1);stream.Append(o);
                o.clip=float4((lower+float2(1.19,.01))*2/_ScreenParams.xy-1,.5,1);stream.Append(o);
                stream.RestartStrip();
            }
            fixed4 frag(Output input) : SV_Target { return 1; }
            ENDCG
        }
    }
}
