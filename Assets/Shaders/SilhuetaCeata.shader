// Fog over one sprite only (e.g. the foreground layer): the sprite's shape filled with a plain colour, the colour and
// how thick from the SpriteRenderer's colour. Laid right over the sprite, it veils it as if fog were in front of it,
// without covering anything else. The colour comes as URP's sprites get it (vertex colour × unity_SpriteColor).
Shader "FangsHonor/SilhuetaCeata"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite (doar forma, din alfa)", 2D) = "white" {}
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
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float3 positionOS : POSITION;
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
                o.positionCS = TransformObjectToHClip(UnityFlipSprite(i.positionOS, unity_SpriteProps.xy));
                o.uv = i.uv;
                o.color = i.color * unity_SpriteColor;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a;
                return half4(i.color.rgb, a * i.color.a);
            }
            ENDHLSL
        }
    }
}
