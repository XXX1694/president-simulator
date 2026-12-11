Shader "PresidentSimulator/GlobeSpark"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 2)) = 1
        _Core ("Core", Range(0.02, 1)) = 0.18
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Pass
        {
            Name "GlobeSpark"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha One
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
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half _Intensity;
                half _Core;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                output.uv = input.uv * 2 - 1;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half radius = length(input.uv);
                half halo = pow(saturate(1 - radius), 2);
                half core = 1 - smoothstep(_Core * 0.5, _Core, radius);
                half3 color = lerp(input.color.rgb, 1, core * 0.6);
                return half4(color * _Intensity, saturate(halo * 0.6 + core) * input.color.a);
            }
            ENDHLSL
        }
    }
}
