// The fight behind a strike, as in DD: what was drawn up to the Default sorting layer (the 2D renderer's Camera Sorting
// Layer Texture), blurred, a little greyer and bluer, and darkened. Drawn on a full-screen sprite on the "Ecran" layer,
// under the strike's images. _Intensitate (0..1) fades it in and out, the blur growing with it.
Shader "FangsHonor/EstompareFundal"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Raza ("Cat de tare estompeaza (din inaltimea ecranului)", Range(0, 0.03)) = 0.008
        _Intunecare ("Cat de intunecat", Range(0, 1)) = 0.55
        _Gri ("Cat de cenusiu", Range(0, 1)) = 0.35
        _Nuanta ("Nuanta", Color) = (0.62, 0.68, 0.8, 1)
        _Intensitate ("Intensitate", Range(0, 1)) = 1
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

            TEXTURE2D(_CameraSortingLayerTexture);
            SAMPLER(sampler_CameraSortingLayerTexture);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half _Raza;
                half _Intunecare;
                half _Gri;
                half4 _Nuanta;
                half _Intensitate;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.screenPos = ComputeScreenPos(o.positionCS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 uv = i.screenPos.xy / i.screenPos.w;
                float2 r = float2(_Raza * _ScreenParams.y / _ScreenParams.x, _Raza) * _Intensitate;
                // 25 taps on a golden-angle spiral, heavier in the middle
                half3 sum = 0;
                half total = 0;
                [unroll] for (int k = 0; k < 25; k++)
                {
                    float f = (k + 0.5) / 25.0;
                    float a = k * 2.39996323;
                    float2 o = float2(cos(a), sin(a)) * sqrt(f);
                    half w = 1.0h - 0.6h * f;
                    sum += SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_CameraSortingLayerTexture, uv + o * r).rgb * w;
                    total += w;
                }
                half3 c = sum / total;
                half g = dot(c, half3(0.3h, 0.59h, 0.11h));
                c = lerp(c, g * _Nuanta.rgb * 1.4h, _Gri * _Intensitate);
                c *= 1.0h - _Intunecare * _Intensitate;
                return half4(c, saturate(_Intensitate * 4.0h));
            }
            ENDHLSL
        }
    }
}
