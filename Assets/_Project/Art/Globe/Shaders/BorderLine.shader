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
                half glow = pow(saturate(1 - across), _GlowFalloff) * _Glow;
                half alpha = saturate(core + glow * (1 - core));
                half3 glowColor = lerp(input.color.rgb, _GlowColor.rgb, _GlowTint);
                half3 color = lerp(glowColor, input.color.rgb * _Brightness, core);
                return half4(color, alpha * input.color.a);
            }
            ENDHLSL
        }
    }
}
