// The sky from section 4 of the spec: a gradient, a glow from the horizon and twinkling stars.
Shader "Khelvo/Sky Stack/Sky"
{
    Properties
    {
        _Glow ("Horizon glow", Color) = (1, 0.18, 0.592, 1)
        [HideInInspector] _Top ("Top", Vector) = (0, 0, 0, 1)
        [HideInInspector] _Bottom ("Bottom", Vector) = (0, 0, 0, 1)
        [HideInInspector] _GlowAmount ("Glow amount", Float) = 0.42
        [HideInInspector] _Stars ("Stars", Float) = 0.25
        [HideInInspector] _Seconds ("Seconds", Float) = 0
        [HideInInspector] _Aspect ("Aspect", Float) = 0.5
        [HideInInspector] _Scroll ("Scroll", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Background" "Queue" = "Background" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            ZTest Always
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Glow;
                float4 _Top;
                float4 _Bottom;
                float _GlowAmount;
                float _Stars;
                float _Seconds;
                float _Aspect;
                float _Scroll;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.uv = uv;
                return output;
            }

            // Needs full float precision. With half precision the stars turn into blocks on phones.
            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float3 color = lerp(_Bottom.rgb, _Top.rgb, smoothstep(0.0, 1.0, uv.y));
                color += _Glow.rgb * exp(-uv.y * 3.2) * _GlowAmount;

                float2 p = float2(uv.x * _Aspect, uv.y + _Scroll) * 46.0;
                float2 cell = floor(p);
                float2 inside = frac(p) - 0.5;
                float random = Hash(cell);
                float isStar = step(1.0 - 0.09 * _Stars, random);
                float2 offset = float2(Hash(cell + 1.37), Hash(cell + 7.13)) - 0.5;
                float distance = length(inside - offset * 0.6);
                float twinkle = 0.55 + 0.45 * sin(_Seconds * 1.7 + random * 50.0);
                float star = isStar * (1.0 - smoothstep(0.0, 0.14, distance)) * twinkle * smoothstep(0.08, 0.6, uv.y);
                color += star * float3(1.0, 0.9, 1.0) * 0.9;
                return float4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
