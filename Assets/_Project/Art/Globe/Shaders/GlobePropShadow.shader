Shader "PresidentSimulator/GlobePropShadow"
{
    Properties
    {
        _ShadowColor ("Shadow color", Color) = (0.16, 0.18, 0.24, 1)
        _Softness ("Softness", Range(0.05, 1)) = 0.65
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+3" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "GlobePropShadow"
            Tags { "LightMode" = "UniversalForward" }
            Blend DstColor Zero
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _ShadowColor;
                half _Softness;
            CBUFFER_END

            float _GlobePropsGrow;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz * _GlobePropsGrow);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2 - 1;
                half distance = lerp(length(p), max(abs(p.x), abs(p.y)), 0.5);
                half strength = (1 - smoothstep(1 - _Softness, 1, distance)) * input.color.a;
                return half4(lerp(half3(1, 1, 1), _ShadowColor.rgb, strength), 1);
            }
            ENDHLSL
        }
    }
}
