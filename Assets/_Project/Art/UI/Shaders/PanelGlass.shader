Shader "PresidentSimulator/UI/PanelGlass"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Grain ("Grain", Range(0, 0.2)) = 0.045
        _Lines ("Scan lines", Range(0, 0.2)) = 0.035
        _LinePitch ("Scan line pitch", Float) = 3
        _Light ("Screen light", Range(0, 1)) = 0.3
        _Sweep ("Sweep strength", Range(0, 0.3)) = 0.05
        _SweepPeriod ("Sweep period", Float) = 9
        _SweepColor ("Sweep colour", Color) = (0.55, 0.85, 1, 1)
        _Reference ("Reference size", Vector) = (1920, 1080, 0, 0)
        _Density ("Tint density over backdrop", Range(0, 1)) = 0.8
        _Blur ("Backdrop blur", Range(0, 6)) = 3
        _Spread ("Backdrop spread", Range(0, 0.05)) = 0.018
        _Saturation ("Backdrop saturation", Range(0, 1)) = 0.45
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" "CanUseSpriteAtlas" = "True" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "PanelGlass"

            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct Attributes
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct Varyings
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                float4 screenPosition : TEXCOORD2;
            };

            sampler2D _MainTex;
            sampler2D _PanelBackdrop;
            float _PanelBackdropOn;
            float _Density;
            float _Blur;
            float _Spread;
            float _Saturation;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;
            float4 _Reference;
            fixed4 _SweepColor;
            float _Grain;
            float _Lines;
            float _LinePitch;
            float _Light;
            float _Sweep;
            float _SweepPeriod;
            int _UIVertexColorAlwaysGammaSpace;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.worldPosition = input.vertex;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.screenPosition = ComputeScreenPos(output.vertex);
                output.texcoord = TRANSFORM_TEX(input.texcoord, _MainTex);
                if (_UIVertexColorAlwaysGammaSpace && !IsGammaSpace())
                    input.color.rgb = UIGammaToLinear(input.color.rgb);
                output.color = input.color * _Color;
                return output;
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                fixed4 color = (tex2D(_MainTex, input.texcoord) + _TextureSampleAdd) * input.color;
                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(input.worldPosition.xy, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                float2 place = input.worldPosition.xy / _Reference.xy;
                float light = 1 + _Light * (place.y * 1.3 - place.x * 0.45);
                float grain = frac(sin(dot(floor(input.vertex.xy), float2(12.9898, 78.233))) * 43758.5453) - 0.5;
                float lines = step(0.5, frac(input.worldPosition.y / _LinePitch));
                float travel = frac(_Time.y / _SweepPeriod) * 2.4 - 0.7;
                float band = place.x + place.y * 0.35 + 0.5 - travel;
                float sweep = exp(-band * band * 70);

                float2 screen = input.screenPosition.xy / input.screenPosition.w;
                float2 spread = float2(_Spread * _ScreenParams.y / _ScreenParams.x, _Spread);
                fixed3 backdrop = tex2Dlod(_PanelBackdrop, float4(screen, 0, _Blur)).rgb * 2;
                backdrop += tex2Dlod(_PanelBackdrop, float4(screen + spread, 0, _Blur)).rgb;
                backdrop += tex2Dlod(_PanelBackdrop, float4(screen - spread, 0, _Blur)).rgb;
                backdrop += tex2Dlod(_PanelBackdrop, float4(screen + float2(spread.x, -spread.y), 0, _Blur)).rgb;
                backdrop += tex2Dlod(_PanelBackdrop, float4(screen + float2(-spread.x, spread.y), 0, _Blur)).rgb;
                backdrop += tex2Dlod(_PanelBackdrop, float4(screen + float2(spread.x * 1.7, 0), 0, _Blur)).rgb;
                backdrop += tex2Dlod(_PanelBackdrop, float4(screen - float2(spread.x * 1.7, 0), 0, _Blur)).rgb;
                backdrop += tex2Dlod(_PanelBackdrop, float4(screen + float2(0, spread.y * 1.7), 0, _Blur)).rgb;
                backdrop += tex2Dlod(_PanelBackdrop, float4(screen - float2(0, spread.y * 1.7), 0, _Blur)).rgb;
                backdrop /= 10;
                backdrop = lerp(dot(backdrop, fixed3(0.299, 0.587, 0.114)).xxx, backdrop, _Saturation);
                color.rgb = lerp(backdrop, color.rgb, lerp(1, _Density, _PanelBackdropOn));

                color.rgb *= light * (1 + grain * _Grain * 2 - lines * _Lines);
                color.rgb += _SweepColor.rgb * sweep * _Sweep;
                return color;
            }
            ENDCG
        }
    }
}
