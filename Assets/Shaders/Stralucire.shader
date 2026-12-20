// The glow of what can be clicked (the outlines of doors, beds, paths; the glow round a building under the mouse), unlit.
// Act 1 draws it in the browser, which blends in sRGB; Unity here blends in linear space, where the same transparency
// comes out much brighter, so the glow looked strong and thick (the author, 20 December 2026: "mai slab si mai finut").
// The alpha (the image's, times the sprite colour's) is raised to _Gama, which brings the result near Act 1's over the
// usual dark and middle backgrounds. In Unity 6 the sprite's colour reaches the shader as unity_SpriteColor (Core2D).
Shader "FangsHonor/Stralucire"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Gama ("Gama (alpha)", Float) = 1.4
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "CanUseSpriteAtlas" = "True" }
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
                float _Gama;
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

            half4 frag(Varyings i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half a = pow(saturate(t.a * i.color.a), _Gama);
                return half4(t.rgb * i.color.rgb, a);
            }
            ENDHLSL
        }
    }
}
