Shader "EarnToLife/UI/PauseBlur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Screenshot", 2D) = "white" {}
        _BlurAmount ("Blur Amount", Range(0, 2)) = 0.5
        _Color ("Tint", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "PauseBlur"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _BlurAmount;
            half4 _Color;

            struct Attributes
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.position);
                output.uv = input.uv;
                output.color = input.color * _Color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float radius = 0.01 * _BlurAmount;
                float2 x = float2(radius, 0);
                float2 y = float2(0, radius);
                float2 uv = input.uv;

                half3 sum = tex2D(_MainTex, uv + x).rgb + tex2D(_MainTex, uv - x).rgb;
                sum += tex2D(_MainTex, uv + y).rgb + tex2D(_MainTex, uv - y).rgb;
                sum += tex2D(_MainTex, uv + x + y).rgb + tex2D(_MainTex, uv - x - y).rgb;
                sum += tex2D(_MainTex, uv + x - y).rgb + tex2D(_MainTex, uv - x + y).rgb;
                return half4(sum * 0.125h * input.color.rgb, input.color.a);
            }
            ENDHLSL
        }
    }
}
