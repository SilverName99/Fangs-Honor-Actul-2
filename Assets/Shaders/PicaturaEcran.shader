// A drop (or the trail of one) on the screen, as water on a wet lens: it bends what is behind it. Needs the 2D
// renderer's Camera Sorting Layer Texture (what was drawn up to a sorting layer), and sits on a sorting layer after it.
// _BaseMap: the drop's normal in R and G (0.5 = flat), its shape in A. The particle colour's alpha fades it.
Shader "FangsHonor/PicaturaEcran"
{
    Properties
    {
        _BaseMap ("Picatura: normala in R si G, forma in A", 2D) = "white" {}
        _BaseColor ("Culoare si opacitate", Color) = (1, 1, 1, 1)
        _Refractie ("Cat de tare deformeaza ce e in spate", Range(0, 0.1)) = 0.032
        _Luciu ("Cat de luminoasa e apa", Range(0, 1)) = 0.45
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_CameraSortingLayerTexture);
            SAMPLER(sampler_CameraSortingLayerTexture);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Refractie;
                half _Luciu;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                float4 screenPos : TEXCOORD1;
            };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.color = i.color;
                o.screenPos = ComputeScreenPos(o.positionCS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                half2 n = t.rg * 2.0h - 1.0h;
                half a = saturate(t.a * i.color.a * _BaseColor.a);
                float2 uv = i.screenPos.xy / i.screenPos.w + n * _Refractie;
                half3 behind = SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_CameraSortingLayerTexture, uv).rgb;
                // water catches the light: a little brighter, most where it curves least
                half3 c = behind * (1.0h + _Luciu * 0.5h) + _Luciu * 0.2h * _BaseColor.rgb * (1.0h - saturate(length(n)));
                return half4(c, a);
            }
            ENDHLSL
        }
    }
}
