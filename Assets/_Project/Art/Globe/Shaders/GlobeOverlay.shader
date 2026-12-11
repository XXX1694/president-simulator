Shader "PresidentSimulator/GlobeOverlay"
{
    Properties
    {
        _WaveCenter ("Wave center", Vector) = (0, 1, 0, 0)
        _WaveColor ("Wave color", Color) = (0.18, 0.7, 0.78, 0)
        _WaveAngle ("Wave angle", Float) = 0
        _WaveWidth ("Wave width", Float) = 0.02
        _RippleCenter ("Ripple center", Vector) = (0, 1, 0, 0)
        _RippleColor ("Ripple color", Color) = (0.95, 0.7, 0.26, 0)
        _RippleReach ("Ripple reach", Float) = 0.06
        _RipplePhase ("Ripple phase", Range(0, 1)) = 0
        _RippleStatic ("Ripple static", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+5" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "GlobeOverlay"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _WaveCenter;
                half4 _WaveColor;
                float _WaveAngle;
                float _WaveWidth;
                float4 _RippleCenter;
                half4 _RippleColor;
                float _RippleReach;
                half _RipplePhase;
                half _RippleStatic;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            float Angle(float3 direction, float3 center)
            {
                return acos(clamp(dot(direction, center), -1, 1));
            }

            half Ring(float distance, float radius, float width, float smoothing)
            {
                float offset = distance - radius;
                half front = 1 - smoothstep(0, smoothing + width * 0.25, offset);
                half back = exp(-max(-offset, 0) / (width * 0.5)) + 0.12 * exp(-max(-offset, 0) / (width * 3));
                return offset > 0 ? front : back;
            }

            half Ripple(float distance, half phase, float smoothing)
            {
                float radius = phase * _RippleReach;
                half fade = (1 - phase) * (1 - phase) * smoothstep(0, 0.15, phase);
                return (1 - smoothstep(0, _RippleReach * 0.06 + smoothing, abs(distance - radius))) * fade;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);

                float waveDistance = Angle(direction, _WaveCenter.xyz);
                float waveSmoothing = max(fwidth(waveDistance), 1e-5);
                half wave = _WaveColor.a > 0 ? Ring(waveDistance, _WaveAngle, _WaveWidth, waveSmoothing) * _WaveColor.a : 0;

                float rippleDistance = Angle(direction, _RippleCenter.xyz);
                float rippleSmoothing = max(fwidth(rippleDistance), 1e-5);
                half moving = Ripple(rippleDistance, _RipplePhase, rippleSmoothing) + Ripple(rippleDistance, frac(_RipplePhase + 0.5), rippleSmoothing);
                half still = (1 - smoothstep(0, _RippleReach * 0.05 + rippleSmoothing, abs(rippleDistance - _RippleReach * 0.6))) * 0.8;
                half ripple = _RippleColor.a > 0 ? lerp(moving, still, _RippleStatic) * _RippleColor.a : 0;

                half alpha = saturate(wave + ripple);
                half3 color = (_WaveColor.rgb * wave + _RippleColor.rgb * ripple) / max(wave + ripple, 1e-4);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
