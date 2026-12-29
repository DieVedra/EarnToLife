Shader "EarnToLife/Particles/SideGunFlash"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend One One
            ColorMask RGB
            Cull Off
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS);
                output.uv = uv;
                output.color = color;
                return output;
            }

            // Positive inside a tapered tongue of flame, in billboard coordinates.
            float Tongue(float2 p, float lengthX, float slope, float width)
            {
                float t = p.x / lengthX;
                float radius = width * min(0.49 + t * 2.85, 1.16 * (1.0 - t));
                return min(p.x, radius - abs(p.y - p.x * slope));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // Renderer pivot X = 0.29 keeps the base fixed while the flash expands.
                float2 p = input.uv - float2(0.21, 0.5);
                float body = Tongue(p, 0.753, 0.0, 0.113);
                float upper = Tongue(p, 0.446, 0.48, 0.083);
                float lower = Tongue(p, 0.324, -0.72, 0.072);
                float flame = max(body, max(upper, lower));
                float barb = Tongue(p - float2(0.13, -0.033), 0.372, -0.24, 0.041);
                flame = max(flame, barb);
                float core = max(Tongue(p, 0.481, 0.0, 0.057), flame - 0.037);
                float aa = max(0.006, fwidth(p.y) * 0.65);
                half hot = smoothstep(-aa, aa, core);
                half amber = smoothstep(-aa, aa, flame);
                half halo = exp2(-dot(p * p, float2(30.0, 23.0)));
                half edge = exp2(min(0.0, flame) * 41.0);
                half falloff = smoothstep(0.0, 0.15, min(min(input.uv.x, 1.0 - input.uv.x), 0.5 - abs(p.y)));

                half3 light = half3(1.0, 0.35, 0.018) * amber + half3(0.83, 0.9, 0.59) * hot;
                light += (half3(0.55, 0.18, 0.025) * halo + half3(0.41, 0.095, 0.01) * edge) * falloff;
                return half4(light * input.color.rgb * input.color.a, 0.0);
            }
            ENDHLSL
        }
    }
}
