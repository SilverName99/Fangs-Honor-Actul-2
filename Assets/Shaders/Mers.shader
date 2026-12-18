// A small villager walking (Assets/Scripts/Sat/TrecatoriSat.cs): the picture is drawn mid-stride, seen from the side.
// Under the hips, more towards the feet, the legs move, without the figure hopping:
// - with two legs (mode 1), they pass each other at each step (asked by the author: the legs overlap in the middle):
//   each leg is taken from its own half of the picture and moved, the forward one back and the other forward, till
//   they have changed places; the one from the forward half is drawn over the other;
// - with a long skirt (mode 0), its two halves slide towards each other and back: the stride closes and opens.
// What is held further out than the legs (a spear, two buckets) stays still. Unlit: the sprite's colour brings the
// light of the moment and the fading in and out at the ends of a path.
// _Pas (per figure, through a MaterialPropertyBlock): x how far each leg is moved now (in parts of the picture's
// width), y the mode, z the hips' height (from the bottom, in parts of the height), w where the legs part (in parts of
// the width). _Banda: how far from there the legs reach (in parts of the width).
// _Estompare (per figure): how blurred it is, as the map near the bottom of the screen (asked by the author), x
// across and y up and down, in parts of the picture; 0 = sharp.
// In Unity 6 the sprite's colour reaches the shader as unity_SpriteColor (Core2D).
Shader "FangsHonor/Mers"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Pas ("Cat, fel, sold, mijloc", Vector) = (0, 1, 0.45, 0.5)
        _Banda ("Banda picioarelor", Float) = 0.35
        _Estompare ("Estompare (x, y)", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "CanUseSpriteAtlas" = "False" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Pas;
                float _Banda;
                float4 _Estompare;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings vert(Attributes i)
            {
                UNITY_SETUP_INSTANCE_ID(i);
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = i.uv;
                o.color = i.color * unity_SpriteColor;
                return o;
            }

            // 1 within the legs' band, 0 out of it (soft at its edge)
            float InBanda(float u)
            {
                return 1.0 - smoothstep(_Banda - 0.08, _Banda, abs(u - _Pas.w));
            }

            half4 Ia(float u, float v)
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, float2(u, v));
                return c * step(0.0, u) * step(u, 1.0) * step(0.0, v) * step(v, 1.0);
            }

            // the figure at a point of the picture, mid-stride (straight alpha)
            half4 Mers(float2 uv)
            {
                float sold = max(_Pas.z, 0.01);
                // 0 at the hips, 1 at the feet; eased, so the thighs move little and the shins more
                float jos = saturate((sold - uv.y) / sold);
                jos = jos * jos * (3.0 - 2.0 * jos);
                float d = _Pas.x * jos;
                half4 c;
                if (_Pas.y > 0.5)
                {
                    // two legs passing each other: the forward one, from the forward half, moved back; the other moved
                    // forward; the forward one over the other; what is not a leg, where it was
                    float uf = uv.x + d, ub = uv.x - d;
                    half4 cf = Ia(uf, uv.y) * step(_Pas.w, uf) * InBanda(uf);
                    half4 cb = Ia(ub, uv.y) * step(ub, _Pas.w) * InBanda(ub);
                    half4 c0 = Ia(uv.x, uv.y) * (1.0 - step(0.0001, jos) * InBanda(uv.x));
                    half3 rgb = cf.rgb * cf.a + cb.rgb * cb.a * (1.0 - cf.a);
                    half a = cf.a + cb.a * (1.0 - cf.a);
                    rgb += c0.rgb * c0.a * (1.0 - a);
                    a += c0.a * (1.0 - a);
                    c = half4(rgb / max(a, 0.0001), a);
                }
                else
                {
                    // a skirt: its two halves slide towards each other and back
                    float fata = step(_Pas.w, uv.x);
                    uv.x += lerp(-d, d, fata) * InBanda(uv.x);
                    c = Ia(uv.x, uv.y);
                }
                return c;
            }

            // a soft blur: the middle and two rings round it, weighed
            static const float3 k_Puncte[13] =
            {
                float3(0, 0, 0.16),
                float3(0.5, 0, 0.1), float3(-0.5, 0, 0.1), float3(0, 0.5, 0.1), float3(0, -0.5, 0.1),
                float3(0.71, 0.71, 0.04), float3(-0.71, 0.71, 0.04), float3(0.71, -0.71, 0.04), float3(-0.71, -0.71, 0.04),
                float3(1, 0, 0.05), float3(-1, 0, 0.05), float3(0, 1, 0.05), float3(0, -1, 0.05),
            };

            half4 frag(Varyings i) : SV_Target
            {
                half4 c;
                if (_Estompare.y <= 0.0001)
                    c = Mers(i.uv);
                else
                {
                    half4 s = 0;
                    [unroll] for (int k = 0; k < 13; k++)
                    {
                        half4 t = Mers(i.uv + k_Puncte[k].xy * _Estompare.xy);
                        s += half4(t.rgb * t.a, t.a) * k_Puncte[k].z;
                    }
                    s /= 0.92;
                    c = half4(s.rgb / max(s.a, 0.0001), s.a);
                }
                return half4(c.rgb * i.color.rgb, c.a * i.color.a);
            }
            ENDHLSL
        }
    }
}
