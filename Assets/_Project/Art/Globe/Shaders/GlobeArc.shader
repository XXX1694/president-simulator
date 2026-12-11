Shader "PresidentSimulator/GlobeArc"
{
    Properties
    {
        _BaseColor ("Color", Color) = (0.18, 0.7, 0.78, 1)
        _Opacity ("Opacity", Range(0, 1)) = 1
        _Body ("Body opacity", Range(0, 1)) = 0.45
        _Reveal ("Reveal", Range(0, 1)) = 1
        _Head ("Pulse head", Float) = -1
        _Tail ("Pulse tail", Range(0.01, 1)) = 0.3
        _PulseBoost ("Pulse brightness", Range(1, 2)) = 1.5
        _PulseWhite ("Pulse whiteness", Range(0, 1)) = 0.45
        _Flow ("Flow speed", Float) = 0
        _Core ("Core width", Range(0.02, 1)) = 0.3
        _Glow ("Glow", Range(0, 1)) = 0.65
        _EndFade ("End fade", Range(0.001, 0.3)) = 0.04
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "GlobeArc"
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
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Opacity;
                half _Body;
                half _Reveal;
                half _Head;
                half _Tail;
                half _PulseBoost;
                half _PulseWhite;
                half _Flow;
                half _Core;
                half _Glow;
                half _EndFade;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half Pulse(half along, half head)
            {
                half behind = head - along;
                half tail = exp(-max(behind, 0) / _Tail * 3);
                half front = 1 - smoothstep(0, 0.012, -behind);
                return behind >= 0 ? tail : front;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half along = input.uv.x;
                half across = abs(input.uv.y * 2 - 1);
                half pulse = Pulse(along, _Head);
                half smoothing = max(fwidth(across), 0.0001);
                half core = 1 - smoothstep(_Core - smoothing, _Core + smoothing, across);
                half glow = pow(saturate(1 - across), 2.2) * lerp(_Glow * 0.6, 1, pulse);
                half profile = saturate(core + glow * (1 - core));

                half alongSmoothing = max(fwidth(along), 0.0001);
                half revealed = 1 - smoothstep(_Reveal - alongSmoothing, _Reveal + alongSmoothing, along);
                half ends = smoothstep(0, _EndFade, along) * smoothstep(0, _EndFade, 1 - along);

                half flow = _Flow > 0 ? 0.5 + 0.5 * sin((along * 6 - _Time.y * _Flow) * 6.2831853) : 0.5;
                half body = _Body * lerp(0.75, 1.25, flow);
                half strength = saturate(body + pulse * (1 - body));
                half3 color = lerp(_BaseColor.rgb, 1, pulse * _PulseWhite * lerp(0.4, 1, core)) * lerp(1, _PulseBoost, pulse);
                return half4(color, profile * strength * revealed * ends * _Opacity);
            }
            ENDHLSL
        }
    }
}
