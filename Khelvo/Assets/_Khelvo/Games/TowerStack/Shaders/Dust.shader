// Tiny floating lights. Each one's place is worked out from the time, and it wraps round to follow
// the camera up forever.
Shader "Khelvo/Sky Stack/Dust"
{
    Properties
    {
        _Opacity ("Opacity", Range(0, 1)) = 0.75
        _SizeDp ("Size in dp", Float) = 3.2
        _SwaySpeed ("Sway speed", Float) = 0.6
        _SwayReach ("Sway, in units per second", Float) = 0.12
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+2" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Opacity;
                float _SizeDp;
                float _SwaySpeed;
                float _SwayReach;
                float _Seconds;
                float _FocusY;
                float _BoxHeight;
            CBUFFER_END
            float _PixelsPerDp;

            struct Attributes
            {
                float3 position : POSITION;
                float3 color : COLOR;
                // The corner of the dot, then its rising speed and where its sway starts.
                float4 cornerSpeedSway : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 corner : TEXCOORD0;
                float3 color : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                float speed = input.cornerSpeedSway.z;
                float sway = input.cornerSpeedSway.w;
                float3 place = input.position;
                place.x += (cos(sway) - cos(_Seconds * _SwaySpeed + sway)) * _SwayReach / _SwaySpeed;

                float fromFocus = place.y + speed * _Seconds - _FocusY;
                place.y = _FocusY + fromFocus - _BoxHeight * floor(fromFocus / _BoxHeight + 0.5);

                Varyings output;
                output.position = TransformWorldToHClip(place);
                output.corner = input.cornerSpeedSway.xy;
                output.position.xy += output.corner * _SizeDp * _PixelsPerDp / _ScreenParams.xy * output.position.w;
                output.color = input.color;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float distance = length(input.corner);
                float soft = distance < 0.35 ? lerp(1.0, 0.55, distance / 0.35)
                    : lerp(0.55, 0.0, saturate((distance - 0.35) / 0.65));

                // The colour arrives in display values, so light fades as it does on a web page.
                return float4(pow(max(input.color * soft * _Opacity, 0.0), 2.2), 0.0);
            }
            ENDHLSL
        }
    }
}
