// The spot of the land behind the faces (Camere.ZonaPortret), copied lighter when it is dark (asked by the author: at
// night it was almost black). _Castig multiplies the light in linear space, so the colours keep their hue: the night
// stays blue, only less black. 1 = as drawn.
Shader "FangsHonor/LuminarePortret"
{
    Properties
    {
        _MainTex ("Zona, cum a desenat-o camera ei", 2D) = "black" {}
        _Castig ("De câte ori mai luminoasă", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZTest Always
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _Castig;

            struct Intrare { float4 pozitie : POSITION; float2 uv : TEXCOORD0; };
            struct Iesire { float4 pozitie : SV_POSITION; float2 uv : TEXCOORD0; };

            Iesire vert(Intrare i)
            {
                Iesire o;
                o.pozitie = TransformObjectToHClip(i.pozitie.xyz);
                o.uv = i.uv;
                return o;
            }

            half4 frag(Iesire i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                return half4(c.rgb * _Castig, 1);
            }
            ENDHLSL
        }
    }
}
