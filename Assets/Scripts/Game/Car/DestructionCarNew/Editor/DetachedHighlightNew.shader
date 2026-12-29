Shader "Hidden/EarnToLife/DetachedHighlightNew"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [HideInInspector] _Color ("Color", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment Highlight
            #include "UnitySprites.cginc"

            fixed4 Highlight(v2f input) : SV_Target
            {
                fixed alpha = SampleSpriteTexture(input.texcoord).a;
                return fixed4(1, 0, 1, alpha);
            }
            ENDCG
        }
    }
}
