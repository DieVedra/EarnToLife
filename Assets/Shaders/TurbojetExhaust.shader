Shader "EarnToLife/Particles/TurbojetExhaust"
{
    Properties
    {
        _ShellColor ("Outer flame", Color) = (0.115, 0.055, 0.62, 1)
        _InnerColor ("Inner flame", Color) = (0.01, 0.42, 0.66, 1)
        _CoreColor ("Core", Color) = (0.77, 0.81, 0.66, 1)
        _TipColor ("Tip", Color) = (0.24, 0.30, 0.36, 1)
        _GlowColor ("Glow", Color) = (0.02, 0.22, 0.55, 1)
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            Cull Off
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ShellColor;
                half4 _InnerColor;
                half4 _CoreColor;
                half4 _TipColor;
                half4 _GlowColor;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 jet : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(float3 positionOS : POSITION, float3 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS);
                // The emitter is on the right, with a little room for light over the nozzle.
                output.jet = float3((0.92 - uv.x) / 0.92, uv.y - 0.5, uv.z);
                output.color = color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float x = input.jet.x;
                float y = input.jet.y;
                float t = saturate(x);
                // AgePercent is supplied by the particle renderer. Adjacent pulses overlap by half a lifetime.
                float phase = input.jet.z * 12.56637;
                float flow = sin(22.0 * t - phase);
                float ripple = sin(41.0 * t + 13.0 * y - 2.0 * phase);
                float axis = y + t * (0.017 * flow + 0.008 * ripple);
                float radius = abs(axis);
                float throat = smoothstep(-0.006, 0.008, x);
                float fade = 1.0 - smoothstep(0.52, 1.0, t);
                float shell = (0.195 + 0.034 * sin(24.0 * t) + 0.022 * ripple * t) * (1.0 - t);
                float envelope = (1.0 - smoothstep(shell - 0.022, shell + 0.016, radius)) * fade;
                float inner = (1.0 - smoothstep(shell * 0.54, shell * 0.88 + 0.005, radius)) * fade;

                // Compression cells contract downstream as the plume dissipates.
                float cell = abs(frac(t * (3.45 + t) + 0.022 * flow) * 2.0 - 1.0);
                float width = (0.032 + 0.089 * (1.0 - cell)) * (1.0 - t);
                float shock = (1.0 - smoothstep(width - 0.012, width + 0.012, radius)) * (1.0 - t);
                float ignition = (1.0 - smoothstep(0.0, 0.24, t)) * (1.0 - smoothstep(0.08, 0.194, radius));
                float core = saturate(shock + ignition);
                float tip = (1.0 - smoothstep(0.0, 0.043, radius)) * (1.0 - smoothstep(0.35, 0.97, t));
                float glow = exp2(-radius * radius * 32.0) * (1.0 - t) * smoothstep(-0.085, 0.0, x);
                half3 light = _ShellColor.rgb * envelope + _InnerColor.rgb * inner;
                light += _CoreColor.rgb * core + _TipColor.rgb * tip;
                light *= throat;
                light += _GlowColor.rgb * glow;
                half opacity = saturate(0.72 * envelope + core + tip) * throat;
                return half4(light * input.color.rgb, opacity) * input.color.a;
            }
            ENDHLSL
        }
    }
}
