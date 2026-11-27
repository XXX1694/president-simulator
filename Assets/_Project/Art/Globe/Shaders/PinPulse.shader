Shader "PresidentSimulator/PinPulse"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _RimColor ("Rim", Color) = (0.93, 0.9, 0.84, 1)
        _Boost ("Boost", Range(0, 1)) = 0
        _Speed ("Speed", Float) = 0.55
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "PinPulse"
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
                half phase : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _RimColor;
                half _Boost;
                half _Speed;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 origin = TransformObjectToWorld(float3(0, 0, 0));
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv * 2 - 1;
                output.phase = frac(dot(origin, float3(13, 7, 5)));
                return output;
            }

            half Ring(half radius, half time, half core, half smoothing)
            {
                half at = lerp(core, 0.94, time);
                half fade = (1 - time) * (1 - time);
                return (1 - smoothstep(0.035, 0.035 + smoothing * 2, abs(radius - at))) * fade;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half radius = length(input.uv);
                half smoothing = fwidth(radius);
                half core = lerp(0.2, 0.27, _Boost);
                half rim = core + 0.07;
                half inCore = 1 - smoothstep(core - smoothing, core + smoothing, radius);
                half inRim = 1 - smoothstep(rim - smoothing, rim + smoothing, radius);
                half time = frac(_Time.y * _Speed + input.phase);
                half rings = Ring(radius, time, rim, smoothing) + Ring(radius, frac(time + 0.5), rim, smoothing) * _Boost;
                half3 color = lerp(_RimColor.rgb, _BaseColor.rgb, inCore);
                color = lerp(lerp(_BaseColor.rgb, _RimColor.rgb, 0.35), color, inRim);
                half alpha = saturate(inRim + rings * lerp(0.7, 1, _Boost));
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
