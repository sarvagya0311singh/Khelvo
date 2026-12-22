// The neon grid floor. The lines are worked out here, so they stay thin and smooth at any zoom.
Shader "Khelvo/Sky Stack/Floor"
{
    Properties
    {
        _LineColor ("Lines", Color) = (0.165, 0.114, 0.29, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0.45
        _Cells ("Squares along each side", Float) = 45
        _LineDp ("Line thickness in dp", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _LineColor;
                float _Opacity;
                float _Cells;
                float _LineDp;
            CBUFFER_END
            float _PixelsPerDp;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 cell : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.cell = (uv - 0.5) * _Cells;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 perPixel = float2(length(float2(ddx(input.cell.x), ddy(input.cell.x))),
                    length(float2(ddx(input.cell.y), ddy(input.cell.y))));
                float2 position = input.cell + _Cells * 0.5;
                float2 pixels = abs(frac(position + 0.5) - 0.5) / perPixel;
                float2 lines = saturate(_LineDp * _PixelsPerDp * 0.5 - pixels + 0.5);
                return float4(_LineColor.rgb, max(lines.x, lines.y) * _Opacity);
            }
            ENDHLSL
        }
    }
}
