// A small villager walking (Assets/Scripts/Sat/TrecatoriSat.cs): the picture is drawn mid-stride, seen from the side,
// and under the hips its two halves slide towards each other and back, the front leg back and the back leg forward,
// more towards the feet, so the stride closes and opens again at each step, without the figure hopping. Unlit: the
// sprite's colour brings the light of the moment and the fading in and out at the ends of a path.
// _Pas (per figure, through a MaterialPropertyBlock): x how far the stride is closed now (0 open, as drawn; 1 the feet
// together), y how far each foot moves to close it (in parts of the picture's width), z the hips' height (from the
// bottom, in parts of the height), w where between the feet the two legs part (in parts of the width). _Banda: how far
// from there the legs reach (in parts of the width); what is held further out (a spear, two buckets) stays still.
// In Unity 6 the sprite's colour reaches the shader as unity_SpriteColor (Core2D).
Shader "FangsHonor/Mers"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Pas ("Inchis, cat, sold, mijloc", Vector) = (0, 0.12, 0.45, 0.5)
        _Banda ("Banda picioarelor", Float) = 0.35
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
                float2 uv = i.uv;
                float sold = max(_Pas.z, 0.01);
                // 0 at the hips, 1 at the feet; eased, so the thighs bend little and the shins more
                float jos = saturate((sold - uv.y) / sold);
                jos = jos * jos * (3.0 - 2.0 * jos);
                float departe = smoothstep(_Banda - 0.08, _Banda, abs(uv.x - _Pas.w));
                float cat = _Pas.x * _Pas.y * jos * (1.0 - departe);
                // the front half (towards the walking direction) draws from further out, so its leg comes back; the back
                // half the same the other way: the feet meet between them, and neither leg crosses the parting line
                float fata = step(_Pas.w, uv.x);
                uv.x += lerp(-cat, cat, fata);
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                return half4(c.rgb * i.color.rgb, c.a * i.color.a);
            }
            ENDHLSL
        }
    }
}
