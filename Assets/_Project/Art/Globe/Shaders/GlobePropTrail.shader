Shader "PresidentSimulator/GlobePropTrail"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 1, 1, 0.6)
        _Falloff ("Falloff", Range(0.5, 4)) = 1.6
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+2" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "GlobePropTrail"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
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
                half4 _BaseColor;
                half _Falloff;
            CBUFFER_END

            float _GlobePropsGrow;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half along = pow(saturate(input.uv.x), _Falloff);
                half across = 1 - abs(input.uv.y * 2 - 1);
                half alpha = _BaseColor.a * input.color.a * along * smoothstep(0, 0.6, across) * _GlobePropsGrow;
                return half4(_BaseColor.rgb * input.color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
