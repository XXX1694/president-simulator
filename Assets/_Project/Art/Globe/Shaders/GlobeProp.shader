Shader "PresidentSimulator/GlobeProp"
{
    Properties
    {
        _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _WindowColor ("Window color", Color) = (0.95, 0.7, 0.26, 1)
        _WindowGlow ("Window glow", Float) = 1
        _WindowShare ("Lit window share", Range(0, 1)) = 0.55
        _GlassColor ("Glass color", Color) = (0.11, 0.153, 0.208, 1)
        _Ambient ("Ambient", Range(0, 2)) = 0.9
        _Rim ("Rim light", Range(0, 1)) = 0.25
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "GlobeProp"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half4 color : TEXCOORD2;
                float2 uv : TEXCOORD3;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _WindowColor;
                half _WindowGlow;
                half _WindowShare;
                half4 _GlassColor;
                half _Ambient;
                half _Rim;
            CBUFFER_END

            float _GlobePropsGrow;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 position = input.positionOS.xyz * _GlobePropsGrow;
                VertexPositionInputs positions = GetVertexPositionInputs(position);
                output.positionCS = positions.positionCS;
                output.positionWS = positions.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half Hash(float2 cell)
            {
                return frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
            }

            half3 Windows(float2 uv, half3 wall, half mask)
            {
                float2 cell = floor(uv);
                float2 inside = frac(uv);
                float2 blur = fwidth(uv);
                half detail = saturate(1.5 - max(blur.x, blur.y) * 2.5);
                half pane = step(0.22, inside.x) * step(inside.x, 0.78) * step(0.28, inside.y) * step(inside.y, 0.78);
                half lit = step(Hash(cell), _WindowShare);
                half3 glass = lerp(_GlassColor.rgb, _WindowColor.rgb * _WindowGlow, lit);
                half3 sharp = lerp(wall, glass, pane);
                half3 average = lerp(wall, lerp(_GlassColor.rgb, _WindowColor.rgb * _WindowGlow, _WindowShare), 0.28);
                return lerp(wall, lerp(average, sharp, detail), mask);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 normal = normalize(input.normalWS);
                Light light = GetMainLight();
                half diffuse = saturate(dot(normal, light.direction));
                half3 ambient = SampleSH(normal) * _Ambient;
                half3 view = normalize(GetWorldSpaceViewDir(input.positionWS));
                half rim = pow(1 - saturate(dot(normal, view)), 3) * _Rim;
                half3 albedo = input.color.rgb * _BaseColor.rgb;
                half3 lit = albedo * (light.color * diffuse + ambient) + rim;
                half mask = step(0.5, input.color.a);
                half3 shaded = Windows(input.uv, lit, mask);
                return half4(shaded, 1);
            }
            ENDHLSL
        }
    }
}
