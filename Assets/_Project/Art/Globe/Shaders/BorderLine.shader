Shader "PresidentSimulator/BorderLine"
{
    Properties
    {
        _Core ("Core width", Range(0.02, 1)) = 0.4
        _Glow ("Glow", Range(0, 1)) = 0
        _GlowFalloff ("Glow falloff", Range(1, 6)) = 2.2
        _Brightness ("Core brightness", Range(1, 3)) = 1
        _GlowColor ("Glow tint color", Color) = (1, 1, 1, 1)
        _GlowTint ("Glow tint", Range(0, 1)) = 0
        _Casing ("Casing width", Range(0, 0.6)) = 0
        _CasingColor ("Casing color", Color) = (0.03, 0.05, 0.08, 0.6)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "BorderLine"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            CBUFFER_START(UnityPerMaterial)
                half _Core;
                half _Glow;
                half _GlowFalloff;
                half _Brightness;
                half4 _GlowColor;
                half _GlowTint;
                half _Casing;
                half4 _CasingColor;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half across = abs(input.uv.y * 2 - 1);
                half smoothing = max(fwidth(across), 0.0001);
                half core = 1 - smoothstep(_Core - smoothing, _Core + smoothing, across);
                half edge = _Core + _Casing;
                half casing = saturate(1 - smoothstep(edge - smoothing, edge + smoothing, across) - core) * _CasingColor.a;
                half glow = pow(saturate(1 - across), _GlowFalloff) * _Glow * (1 - core) * (1 - casing);
                half3 glowColor = lerp(input.color.rgb, _GlowColor.rgb, _GlowTint);
                half alpha = core + casing + glow;
                half3 color = (input.color.rgb * _Brightness * core + _CasingColor.rgb * casing + glowColor * glow) / max(alpha, 0.0001);
                return half4(color, saturate(alpha) * input.color.a);
            }
            ENDHLSL
        }
    }
}
