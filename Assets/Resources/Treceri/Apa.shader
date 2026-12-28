// Running water on the road seen up close (TrecereaApei.cs): the painted river itself is carried along its own course, so it
// stays the painter's. _Curs says where each spot flows (R, G: the direction and the speed, 0.5 = still) and where the water
// is (B); the picture is taken twice, half a turn apart, each time a little farther upstream, and the two fade into each
// other, so it never jumps and never runs like a belt. Over it, glints and darker troughs carried faster, and rings in the
// rain. Lit like every sprite of the road (the hour's light, the torches): the same light as Sprite-Lit-Default.
// _Fel: 0 = a layer of the crossing; 1 = the water over somebody's legs (the same picture, at the same place of the world,
// so it has no seam); 2 = the rings around a leg. Tried out first, line by line, in Surse/Drum/apa/macheta.py.
Shader "FangsHonor/Apa"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _MaskTex ("Mask", 2D) = "white" {}
        _NormalMap ("Normal Map", 2D) = "bump" {}
        _Apa ("Pictura", 2D) = "black" {}
        _Curs ("Cursul", 2D) = "black" {}
        _Zgomot ("Luciri", 2D) = "black" {}
        _Fel ("Fel", Float) = 0
        _Loc ("Coltul din stanga jos (lume), marimea", Vector) = (0, 0, 1, 1)
        _Oglinda ("In oglinda", Float) = 0
        _Forfecare ("Cat ramane in urma pe unitate, de la ce inaltime", Vector) = (0, 0, 0, 0)
        _Taie ("Plin sub, nimic peste (0, 0 = tot)", Vector) = (0, 0, 0, 0)
        _Picior ("x, linia apei, adancimea, jumatatea latimii (petic); x, y, latimea piciorului, faza (inel)", Vector) = (0, 0, 1, 1)
        _Inel ("1 = jumatatea din spate; taria", Vector) = (0, 1, 0, 0)
        _Luciu ("Luciri", Float) = 0.16
        _Ploaie ("Ploaie", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex vert
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #pragma multi_compile_instancing

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                COMMON_2D_LIT_OUTPUTS
                half4 color : COLOR;
                float2 lume : TEXCOORD4;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"

            TEXTURE2D(_Apa); SAMPLER(sampler_Apa);
            TEXTURE2D(_Curs); SAMPLER(sampler_Curs);
            TEXTURE2D(_Zgomot); SAMPLER(sampler_Zgomot);

            CBUFFER_START(UnityPerMaterial)
                float4 _Loc, _Forfecare, _Taie, _Picior, _Inel;
                float _Fel, _Oglinda, _Luciu, _Ploaie;
            CBUFFER_END

            #define TURA 1.2        // seconds of a turn: how long the picture is carried before it fades
            #define VITEZA 4.0      // units a second at the end of _Curs's scale (straturi.py)

            Varyings vert(Attributes i)
            {
                Varyings o = CommonLitVertex(i);
                float3 ws = TransformObjectToWorld(i.positionOS);
                ws.x += (ws.y - _Forfecare.y) * _Forfecare.x;   // the far bank stays behind with the camera, the near one with the road
                o.positionCS = TransformWorldToHClip(ws);
                float4 ndc = o.positionCS * 0.5;
                o.lightingUV = half2((float2(ndc.x, ndc.y * _ProjectionParams.x) + ndc.w) / o.positionCS.w);
                o.color = i.color * unity_SpriteColor;
                o.lume = ws.xy;
                return o;
            }

            float Intre(float a, float b, float x) { return smoothstep(0.0, 1.0, saturate((x - a) / (b - a))); }

            // the painted water at a spot of its picture, flowing; m: how much of it is water
            half3 Curge(float2 uv, half3 pictura, out half m)
            {
                half3 curs = SAMPLE_TEXTURE2D_LOD(_Curs, sampler_Curs, uv, 0).rgb;
                m = curs.b;
                if (m < 0.004) return pictura;
                float2 p = uv * _Loc.zw, v = (curs.rg - 128.0 / 255.0) * 2.0 * VITEZA;
                float t = _Time.y, dep = 0.5 + 0.25 * sin(p.x * 0.7 + sin(p.y * 0.5)) + 0.25 * sin(p.y * 0.9 - p.x * 0.3 + 2.0);   // not the whole river at once
                half3 o = 0;
                half lum = 0;
                for (int j = 0; j < 2; j++)
                {
                    float f = frac(t / TURA + dep * 0.3 + 0.5 * j), w = 1.0 - abs(2.0 * f - 1.0);
                    float2 d = v * TURA * (f - 0.5), uvd = uv - d / _Loc.zw;
                    half e = SAMPLE_TEXTURE2D_LOD(_Curs, sampler_Curs, uvd, 0).b;
                    o += w * lerp(pictura, SAMPLE_TEXTURE2D_LOD(_Apa, sampler_Apa, uvd, 0).rgb, e > 0.5 ? e : 0.0);   // (never a stone or the bank)
                    lum += w * SAMPLE_TEXTURE2D_LOD(_Zgomot, sampler_Zgomot, (p - d * 1.6) * float2(0.0586, 0.2266) + j * float2(0.37, 0.35), 0).r;
                }
                half val = Intre(0.62, 0.95, lum) - 0.55 * (1.0 - Intre(0.1, 0.4, lum));
                o = o * (1.0 + 0.22 * val) + _Luciu * Intre(0.74, 1.0, lum);
                if (_Ploaie > 0.01)
                {
                    float2 c = p / float2(0.8, 0.36), i = floor(c);
                    float h = frac(sin(dot(i, float2(127.1, 311.7))) * 43758.5453), q = t * 1.3 + h, f = frac(q), fel = floor(q);
                    float2 mij = 0.3 + 0.4 * frac(h * float2(57.0, 91.0) + fel * float2(0.37, 0.71));
                    float r = (length(c - i - mij) - f * 0.34) / 0.045;
                    o += 0.2 * exp(-r * r) * (1.0 - f) * step(frac(h * 13.0 + fel * 0.53), _Ploaie);
                }
                return lerp(pictura, o, m);
            }

            // the rings a leg makes, and the trail the water leaves below it: the half behind the leg, or the one before it
            half Inelul(float2 p, float lat, float faza, bool spate)
            {
                float t = _Time.y, y = -p.y, o = 0;   // y: down the stream, towards us
                for (int k = 0; k < 2; k++)
                {
                    float f = frac(t * 0.8 + faza + 0.5 * k);
                    float2 ab = float2(lat + 0.12 + 0.55 * f, 0.10 + 0.2 * f), q = float2(p.x, y) / ab;
                    float r = (length(q) - 1.0) * ab.y / 0.035;
                    o += exp(-r * r) * pow(1.0 - f, 1.3) * min(1.0, f * 5.0) * (0.45 + 0.55 * sin(atan2(q.y, q.x + 1e-4) * 3.0 + faza * 20.0 + k * 4.5 + t));
                }
                o *= spate ? step(y, 0.02) : step(-0.02, y);
                if (!spate)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float j = max(y, 0.0), r = (p.x * s - lat - 0.05 - 0.3 * j - 0.03 * sin(y * 9.0 - t * 8.0 + s)) / (0.035 + 0.05 * j);
                        o += 0.55 * exp(-r * r) * Intre(-0.02, 0.12, y) * (1.0 - Intre(0.1, 0.95, y)) * (0.55 + 0.45 * sin(y * 11.0 - t * 9.0 + faza * 6.0 + s));
                    }
                return saturate(o);
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 c;
                if (_Fel > 1.5)
                {
                    c = half4(0.8, 0.8, 0.8, Inelul(i.lume - _Picior.xy, _Picior.z, _Picior.w, _Inel.x > 0.5) * _Inel.y);
                }
                else
                {
                    float2 uv = i.uv;
                    if (_Fel > 0.5)
                    {
                        uv = (i.lume - _Loc.xy) / _Loc.zw;
                        if (_Oglinda > 0.5) uv.x = 1.0 - uv.x;
                    }
                    c = SAMPLE_TEXTURE2D_LOD(_Apa, sampler_Apa, uv, 0);
                    half m;
                    c.rgb = Curge(uv, c.rgb, m);
                    if (_Fel > 0.5)
                    {
                        float y = _Picior.y - i.lume.y, x = _Picior.w - abs(i.lume.x - _Picior.x), t = _Time.y;
                        float val = 0.035 * sin(i.lume.x * 5.0 - t * 5.0) + 0.02 * sin(i.lume.x * 11.0 + t * 7.0);
                        c.a = m * Intre(-0.02, 0.03, y - val) * (0.44 + 0.42 * Intre(0.0, 1.5, y)) * Intre(0.0, 0.5, x) * (1.0 - Intre(_Picior.z + 0.3, _Picior.z + 0.68, y));
                    }
                    if (_Taie.y > _Taie.x) c.a *= 1.0 - Intre(_Taie.x, _Taie.y, i.lume.y);
                }
                c *= i.color;
                SurfaceData2D s;
                InputData2D d;
                InitializeSurfaceData(c.rgb, c.a, half4(1, 1, 1, 1), half3(0, 0, 1), s);
                InitializeInputData(i.uv, i.lightingUV, d);
                return CombinedShapeLightShared(s, d);
            }
            ENDHLSL
        }
    }
}
