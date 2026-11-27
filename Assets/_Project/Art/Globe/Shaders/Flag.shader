Shader "PresidentSimulator/Flag"
{
    Properties
    {
        _BaseMap ("Flag", 2D) = "white" {}
        _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _Amplitude ("Wave amplitude", Float) = 0.1
        _Frequency ("Wave frequency", Float) = 6.5
        _Speed ("Wave speed", Float) = 4
        _Shade ("Fold shading", Range(0, 1)) = 0.3
        _Edge ("Edge darkening", Range(0, 1)) = 0.4
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        struct Attributes
        {
            float4 positionOS : POSITION;
            float2 uv : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            half shade : TEXCOORD1;
        };

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _Amplitude;
            half _Frequency;
            half _Speed;
            half _Shade;
            half _Edge;
        CBUFFER_END

        Varyings Vert(Attributes input)
        {
            Varyings output;
            float3 origin = TransformObjectToWorld(float3(0, 0, 0));
            float reach = input.uv.x;
            float angle = reach * _Frequency - _Time.y * _Speed + dot(origin, float3(37, 17, 29));
            float3 position = input.positionOS.xyz;
            position.y += sin(angle) * reach * _Amplitude;
            position.x -= reach * reach * _Amplitude * 0.25;
            output.positionCS = TransformObjectToHClip(position);
            output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            output.shade = 1 + cos(angle) * reach * _Shade;
            return output;
        }
        ENDHLSL

        Pass
        {
            Name "Flag"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            half4 Frag(Varyings input) : SV_Target
            {
                half3 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                half2 border = min(input.uv, 1 - input.uv);
                half edge = smoothstep(0, 0.05, min(border.x * 1.5, border.y));
                color *= input.shade * lerp(1 - _Edge, 1, edge);
                return half4(color, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDepth

            half4 FragDepth(Varyings input) : SV_Target
            {
                return input.positionCS.z;
            }
            ENDHLSL
        }
    }
}
