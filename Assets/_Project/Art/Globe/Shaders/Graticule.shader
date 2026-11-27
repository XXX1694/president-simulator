Shader "PresidentSimulator/Graticule"
{
    Properties
    {
        _Color ("Line", Color) = (0.6, 0.85, 0.95, 0.12)
        _Veil ("Veil", Color) = (0.03, 0.07, 0.13, 0.2)
        _Step ("Step degrees", Range(1, 45)) = 10
        _Thickness ("Thickness pixels", Range(0.5, 4)) = 1
        _PolarFade ("Polar fade latitude", Range(60, 90)) = 78
        _FadePixels ("Full strength cell pixels", Range(20, 600)) = 220
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-8" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Graticule"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 directionOS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewWS : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _Veil;
                half _Step;
                half _Thickness;
                half _PolarFade;
                half _FadePixels;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.directionOS = input.positionOS.xyz;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewWS = GetWorldSpaceViewDir(positionWS);
                return output;
            }

            half GridLine(float value, float width)
            {
                float distance = abs(frac(value - 0.5) - 0.5);
                return 1 - smoothstep(width * _Thickness * 0.5, width * (_Thickness * 0.5 + 1), distance);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.directionOS);
                float latitude = degrees(asin(clamp(direction.y, -1, 1)));
                float turn = atan2(direction.x, -direction.z) / TWO_PI;
                float meridian = turn * 360 / _Step;
                float meridianWidth = min(fwidth(turn), fwidth(frac(turn + 0.5))) * 360 / _Step;
                float parallel = latitude / _Step;
                half polar = 1 - smoothstep(_PolarFade - 6, _PolarFade, abs(latitude));
                half grid = max(GridLine(meridian, meridianWidth) * polar, GridLine(parallel, fwidth(parallel)));
                half facing = saturate(dot(normalize(input.normalWS), normalize(input.viewWS)));
                grid *= smoothstep(0.05, 0.45, facing) * saturate(1 / max(fwidth(parallel) * _FadePixels, 0.0001));
                half lineAlpha = grid * _Color.a;
                half alpha = lineAlpha + _Veil.a * (1 - lineAlpha);
                half3 color = (_Color.rgb * lineAlpha + _Veil.rgb * _Veil.a * (1 - lineAlpha)) / max(alpha, 0.0001);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
