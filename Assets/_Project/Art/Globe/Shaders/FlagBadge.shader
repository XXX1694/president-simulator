Shader "PresidentSimulator/FlagBadge"
{
    Properties
    {
        _BaseMap ("Flag", 2D) = "white" {}
        _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _RimColor ("Rim", Color) = (1, 1, 1, 1)
        _RimWidth ("Rim width", Range(0, 0.4)) = 0.1
        _Disc ("Disc radius", Range(0.3, 1)) = 0.86
        _Focus ("Crop focus", Range(-1, 1)) = 0
        _HaloColor ("Halo", Color) = (0.02, 0.05, 0.09, 0.55)
        _Sheen ("Sheen", Range(0, 1)) = 0.18
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "FlagBadge"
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
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseMap_TexelSize;
                half4 _BaseColor;
                half4 _RimColor;
                half4 _HaloColor;
                half _RimWidth;
                half _Disc;
                half _Focus;
                half _Sheen;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv * 2 - 1;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float radius = length(input.uv) / _Disc;
                float smoothing = fwidth(radius);
                half inDisc = 1 - smoothstep(1 - smoothing, 1 + smoothing, radius);
                half inFlag = 1 - smoothstep(1 - _RimWidth - smoothing, 1 - _RimWidth + smoothing, radius);

                float aspect = _BaseMap_TexelSize.z * _BaseMap_TexelSize.y;
                float2 local = input.uv / (_Disc * (1 - _RimWidth));
                float span = 0.5 / max(aspect, 1);
                float2 flagUv = float2(0.5 + _Focus * (0.5 - span) + local.x * span, 0.5 + local.y * 0.5);
                half3 flag = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, flagUv).rgb * _BaseColor.rgb;
                flag *= 1 + _Sheen * (local.y * 0.5 - 0.15 * dot(local, local));

                half3 color = lerp(_RimColor.rgb, flag, inFlag);
                half halo = saturate((1 / _Disc - radius) / max(1 / _Disc - 1, 0.001));
                halo = halo * halo * _HaloColor.a;
                half alpha = lerp(halo, 1, inDisc);
                color = lerp(_HaloColor.rgb, color, inDisc);
                return half4(color, alpha * _BaseColor.a);
            }
            ENDHLSL
        }
    }
}
