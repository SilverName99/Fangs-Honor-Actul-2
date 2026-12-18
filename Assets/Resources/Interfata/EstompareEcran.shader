// The screen behind an open window (the book, the inventory, the gear), blurred (asked by the author: the background
// more blurred): a Gaussian blur along one direction, run across and then up and down on a small copy of the screen
// (Assets/Scripts/Interfata/FundalEstompat.cs). Loaded from Resources, so it goes into the game.
Shader "Hidden/FangsHonor/EstompareEcran"
{
    Properties
    {
        _MainTex ("", 2D) = "white" {}
    }
    SubShader
    {
        ZTest Always Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float2 _Directie;

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 d = _Directie * _MainTex_TexelSize.xy;
                fixed4 c = tex2D(_MainTex, i.uv) * 0.227027;
                c += (tex2D(_MainTex, i.uv + d * 1.3846154) + tex2D(_MainTex, i.uv - d * 1.3846154)) * 0.3162162;
                c += (tex2D(_MainTex, i.uv + d * 3.2307692) + tex2D(_MainTex, i.uv - d * 3.2307692)) * 0.0702703;
                return c;
            }
            ENDCG
        }
    }
}
