// Cloth moving in the wind (the washing on the line at Vale's house): the picture is pushed sideways a little, more
// towards its bottom (the top hangs on the line and stays), in slow waves that run along it. Unlit: the sprite's colour
// brings the light of the moment (Assets/Scripts/Sat/CuLuminaSat.cs) and its alpha the change between day and night.
// _Unde: how far it moves (in parts of the picture's width), how many waves along it, how fast, and how much it also
// rises and falls. In Unity 6 the sprite's colour reaches the shader as unity_SpriteColor (Core2D).
Shader "FangsHonor/Vant"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Unde ("Departe, unde, viteza, sus-jos", Vector) = (0.006, 3, 1.4, 0.3)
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
                float4 _Unde;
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
                float jos = saturate(1.0 - i.uv.y);                 // 0 on the line, 1 at the bottom
                float t = _Time.y * _Unde.z;
                float val = sin(t + i.uv.x * _Unde.y * 6.2832) * 0.7 + sin(t * 1.7 + i.uv.x * _Unde.y * 3.1 + 1.3) * 0.3;
                float2 uv = i.uv;
                uv.x -= val * _Unde.x * jos * jos;
                uv.y -= abs(val) * _Unde.x * _Unde.w * jos;
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                return half4(c.rgb * i.color.rgb, c.a * i.color.a);
            }
            ENDHLSL
        }
    }
}
