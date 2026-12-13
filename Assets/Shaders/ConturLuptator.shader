// The glow round a fighter under the mouse (asked by the author: gold for ours, red for theirs). _MainTex is the fighter
// alone, drawn by a second camera into a texture the size of the screen; this quad lies behind the fighter and draws
// only what is around his shape: a sharp line close to it and a softer glow further out. Its UVs say where on that
// texture each corner falls, so the whole body gets one outline, not one per piece.
Shader "FangsHonor/ConturLuptator"
{
    Properties
    {
        _MainTex ("Silueta (din camera conturului)", 2D) = "black" {}
        _Color ("Culoarea", Color) = (1, 0.82, 0.35, 1)
        _Grosime ("Linia, în pixeli de ecran", Float) = 3
        _Moale ("Strălucirea, în pixeli de ecran", Float) = 9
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

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;
            half4 _Color;
            float _Grosime, _Moale;

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS);
                o.uv = i.uv;
                return o;
            }

            // the most of the shape within r pixels, in 16 directions
            half Inel(float2 uv, float r)
            {
                half m = 0;
                [unroll] for (int k = 0; k < 16; k++)
                {
                    float a = k * 0.39269908;   // 2 pi / 16
                    float2 d = float2(cos(a), sin(a)) * r * _MainTex_TexelSize.xy;
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d).a);
                }
                return m;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half acolo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a;
                half linie = max(Inel(i.uv, _Grosime), Inel(i.uv, _Grosime * 0.5));
                half moale = (Inel(i.uv, _Moale) + Inel(i.uv, _Moale * 0.66)) * 0.5;
                half a = saturate(max(linie, moale * 0.45) - acolo);   // only around the shape, never over it
                return half4(_Color.rgb, a * _Color.a);
            }
            ENDHLSL
        }
    }
}
