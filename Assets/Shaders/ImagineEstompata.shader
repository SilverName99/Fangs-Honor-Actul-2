// A strike image shown at its fighter's place: unlit, tinted by _Culoare, and fading out towards the edges at which the
// image is cut off (the knees, the body behind), so no hard cut shows over the blurred fight. _Margini: how much of the
// image fades at the bottom, top, left and right (0 = no fade).
Shader "FangsHonor/ImagineEstompata"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Culoare ("Culoare", Color) = (1, 1, 1, 1)
        _Margini ("Estompare: jos, sus, stanga, dreapta", Vector) = (0, 0, 0, 0)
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

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Culoare;
                float4 _Margini;
            CBUFFER_END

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

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = i.uv;
                return o;
            }

            half Fade(float d, float m) { return m > 0.0001 ? smoothstep(0.0, m, d) : 1.0h; }

            half4 frag(Varyings i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * _Culoare;
                c.a *= Fade(i.uv.y, _Margini.x) * Fade(1.0 - i.uv.y, _Margini.y) * Fade(i.uv.x, _Margini.z) * Fade(1.0 - i.uv.x, _Margini.w);
                return c;
            }
            ENDHLSL
        }
    }
}
