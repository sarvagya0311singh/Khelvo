// A slab with its light worked out here, so no real lights or shadows are needed.
// Its edges are smooth lines with the same thickness on every screen.
Shader "Khelvo/Sky Stack/Slab"
{
    Properties
    {
        _BaseColor ("Colour", Color) = (1, 1, 1, 1)
        _Glow ("Glow in its own colour", Float) = 0.22
        _ExtraGlow ("Extra glow (already dimmed)", Color) = (0, 0, 0, 1)
        _EdgeWhite ("White in the edges", Range(0, 1)) = 0.55
        _EdgeColor ("Edge colour. Alpha 1 uses it instead of the slab's colour", Color) = (1, 1, 1, 0)
        _EdgeOpacity ("Edge opacity", Range(0, 1)) = 0.95
        _EdgeDp ("Edge thickness in dp", Float) = 1.5
        _LowerEdge ("Share of the lower edge. 0.5 in a tower, where the slab below draws the rest", Range(0, 1)) = 1
        _FlashLevel ("Level of the flashing slab", Float) = -1
        _FlashGlow ("Glow of the flashing slab", Float) = 0.22
        [Header(Light)]
        _LightAbove ("From above", Color) = (0.353, 0.82, 1, 1)
        _LightBelow ("From below", Color) = (1, 0.18, 0.592, 1)
        _LightAround ("Strength from above and below", Float) = 0.9
        _LightSun ("Strength of the sun", Float) = 1.6
        _SunDirection ("Direction to the sun", Vector) = (4, 10, -2.5, 0)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _ExtraGlow;
                float4 _EdgeColor;
                float4 _LightAbove;
                float4 _LightBelow;
                float4 _SunDirection;
                float _Glow;
                float _EdgeWhite;
                float _EdgeOpacity;
                float _EdgeDp;
                float _LowerEdge;
                float _FlashLevel;
                float _FlashGlow;
                float _LightAround;
                float _LightSun;
            CBUFFER_END
            float _PixelsPerDp;

            struct Attributes
            {
                float3 position : POSITION;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
                float4 color : COLOR;
                float3 faceAndLevel : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 face : TEXCOORD0;
                float3 body : TEXCOORD1;
                float3 edge : TEXCOORD2;
                // Edge thickness in pixels at the left, right, bottom and top of this face.
                float4 thickness : TEXCOORD3;
            };

            // An edge between two visible faces is drawn half on each. An outline is drawn on one face only.
            float Thickness(float3 neighbour, float3 toCamera)
            {
                float share = dot(neighbour, toCamera) > 0.001 ? 0.5 : neighbour.y < -0.99 ? _LowerEdge : 1.0;
                return _EdgeDp * _PixelsPerDp * share;
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 world = TransformObjectToWorld(input.position);
                output.position = TransformWorldToHClip(world);
                output.face = input.faceAndLevel.xy;

                float3 normal = normalize(mul((float3x3)UNITY_MATRIX_M, input.normal));
                float3 tangent = normalize(mul((float3x3)UNITY_MATRIX_M, input.tangent.xyz));
                float3 bitangent = cross(normal, tangent);
                float3 base = _BaseColor.rgb * input.color.rgb;
                float isFlashing = 1.0 - step(0.5, abs(input.faceAndLevel.z - _FlashLevel));
                float glow = lerp(_Glow, _FlashGlow, isFlashing);

                float3 around = lerp(_LightBelow.rgb, _LightAbove.rgb, normal.y * 0.5 + 0.5) * _LightAround;
                float sun = _LightSun * max(0.0, dot(normal, normalize(_SunDirection.xyz)));
                output.body = base * (around + sun) / PI + base * glow + _ExtraGlow.rgb;
                output.edge = lerp(lerp(base, 1.0, _EdgeWhite), _EdgeColor.rgb, _EdgeColor.a);

                float3 toCamera = UNITY_MATRIX_V[2].xyz;
                output.thickness = float4(Thickness(-tangent, toCamera), Thickness(tangent, toCamera),
                    Thickness(-bitangent, toCamera), Thickness(bitangent, toCamera));
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 perPixel = float2(length(float2(ddx(input.face.x), ddy(input.face.x))),
                    length(float2(ddx(input.face.y), ddy(input.face.y))));
                float4 pixels = float4(input.face.x, 1.0 - input.face.x, input.face.y, 1.0 - input.face.y)
                    / max(perPixel.xxyy, 0.000001);
                float4 lines = saturate(input.thickness - pixels + 0.5);
                float edge = max(max(lines.x, lines.y), max(lines.z, lines.w));
                return float4(lerp(input.body, input.edge, edge * _EdgeOpacity), 1.0);
            }
            ENDHLSL
        }
    }
}
