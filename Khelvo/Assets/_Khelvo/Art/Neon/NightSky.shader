// The night sky behind the lobby: a soft colour fade, a few twinkling stars and a faint grid floor that
// drifts very slowly. It is one flat picture with no blur, so it is easy on the battery.
Shader "Khelvo/Night Sky"
{
    Properties
    {
        [HideInInspector] _MainTex ("Unused", 2D) = "white" {}
        _Top ("Sky at the top", Color) = (0.07, 0.04, 0.13, 1)
        _Middle ("Sky lower down", Color) = (0.15, 0.08, 0.28, 1)
        _Glow ("Glow at the bottom", Color) = (1, 0.18, 0.592, 1)
        _GlowAmount ("Glow strength", Range(0, 1)) = 0.16
        _GridColor ("Grid", Color) = (0.608, 0.42, 1, 1)
        _GridAmount ("Grid strength", Range(0, 1)) = 0.12
        _Horizon ("Height of the horizon", Range(0, 1)) = 0.26
        _Drift ("Grid speed", Float) = 0.06
        _Stars ("Share of cells with a star", Range(0, 0.2)) = 0.035
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Opaque" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Pass
        {
            ZWrite Off
            ZTest [unity_GUIZTestMode]
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            float4 _Top, _Middle, _Glow, _GridColor;
            float _GlowAmount, _GridAmount, _Horizon, _Drift, _Stars;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float4 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(position);
                output.uv = uv;
                return output;
            }

            // Needs full float precision. With half precision the stars turn into blocks on phones.
            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float Star(float2 uv, float aspect)
            {
                float2 p = float2(uv.x * aspect, uv.y) * 34.0;
                float2 cell = floor(p);
                float random = Hash(cell);
                float2 offset = float2(Hash(cell + 1.37), Hash(cell + 7.13)) - 0.5;
                float distance = length(frac(p) - 0.5 - offset * 0.6);
                float twinkle = 0.5 + 0.5 * sin(_Time.y * 0.9 + random * 900.0);
                return step(1.0 - _Stars, random) * (1.0 - smoothstep(0.0, 0.1, distance)) * twinkle;
            }

            // Lines on a flat floor that runs away to the horizon.
            float Grid(float2 uv, float aspect)
            {
                float below = max(_Horizon - uv.y, 0.0001);
                float away = 0.12 / below;
                float2 floorPlace = float2((uv.x - 0.5) * aspect * away * 14.0, away * 3.0 + frac(_Time.y * _Drift));
                float2 width = max(fwidth(floorPlace), 0.0001);
                float2 lines = saturate(1.2 - abs(frac(floorPlace + 0.5) - 0.5) / width);

                // Far lines are closer than one pixel, so they fade out before they can shimmer.
                lines *= saturate(1.0 - width * 2.5);
                return max(lines.x, lines.y) * smoothstep(0.0, _Horizon * 0.7, below) * step(uv.y, _Horizon);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float aspect = _ScreenParams.x / _ScreenParams.y;
                float3 color = lerp(_Middle.rgb, _Top.rgb, smoothstep(0.0, 1.0, uv.y));
                color += _Glow.rgb * exp(-uv.y * 5.0) * _GlowAmount;
                color += _GridColor.rgb * Grid(uv, aspect) * _GridAmount;
                color += Star(uv, aspect) * smoothstep(_Horizon, 0.6, uv.y) * 0.45;

                // A little noise hides the steps between very dark colours.
                color += (Hash(input.position.xy) - 0.5) / 400.0;
                return float4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
