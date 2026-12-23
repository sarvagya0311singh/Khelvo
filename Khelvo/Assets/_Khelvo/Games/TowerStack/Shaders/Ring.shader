// The square ring of light after a perfect drop. It adds light to what is behind it.
Shader "Khelvo/Sky Stack/Ring"
{
    Properties
    {
        _Color ("Colour", Color) = (0.965, 0.941, 1, 1)
        _Opacity ("Opacity", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+1" }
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
                float4 _Color;
                float _Opacity;
            CBUFFER_END

            float4 Vert(float3 position : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(position);
            }

            float4 Frag() : SV_Target
            {
                // A web page fades light in display colours, so the fade is bent the same way here.
                return float4(_Color.rgb * pow(max(_Opacity, 0.0), 2.2), 0.0);
            }
            ENDHLSL
        }
    }
}
