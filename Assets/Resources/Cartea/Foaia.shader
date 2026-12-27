// A leaf of the book (Assets/Scripts/Interfata/Cronica/FoaieCarte.cs), drawn as interface: a bent sheet with a picture on
// each side. uv0 = (across the leaf from the spine, up the leaf, which side is seen: + the front, - the back, the front's
// light), uv1.x = the back's light. The side is chosen in each pixel, so the crest of the bend is a clean line, faded over
// its last pixel; the ragged edge of the paper comes from the masks (the alpha of the page cut out of the book's picture).
// The leaves' shadow on the pages (UmbraFoilor.cs) is drawn by the same shader, in black.
Shader "FangsHonor/Foaia"
{
    Properties
    {
        _MainTex ("Fata", 2D) = "white" {}
        _Spate ("Spatele", 2D) = "white" {}
        _MascaFata ("Marginea fetei", 2D) = "white" {}
        _MascaSpate ("Marginea spatelui", 2D) = "white" {}
        _FataST ("Locul fetei", Vector) = (1, 1, 0, 0)
        _SpateST ("Locul spatelui", Vector) = (1, 1, 0, 0)
        _MascaFataST ("Locul marginii fetei", Vector) = (1, 1, 0, 0)
        _MascaSpateST ("Locul marginii spatelui", Vector) = (1, 1, 0, 0)
        _Strabate ("Cat se vede cerneala de pe partea cealalta", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex, _Spate, _MascaFata, _MascaSpate;
            float4 _FataST, _SpateST, _MascaFataST, _MascaSpateST;
            float _Strabate;

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; float4 uv1 : TEXCOORD1; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; float spate : TEXCOORD1; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                o.spate = v.uv1.x;
                return o;
            }

            float2 la(float2 p, float4 st) { return p * st.xy + st.zw; }

            half4 frag(v2f i) : SV_Target
            {
                float2 p = i.uv.xy;
                half3 f = tex2D(_MainTex, la(p, _FataST)).rgb, s = tex2D(_Spate, la(p, _SpateST)).rgb;
                half mf = tex2D(_MascaFata, la(p, _MascaFataST)).a, ms = tex2D(_MascaSpate, la(p, _MascaSpateST)).a;
                bool fata = i.uv.z >= 0;
                half3 c = fata ? f : s, dincolo = fata ? s : f;
                // the ink of the other side, through the thin paper while it stands in the light
                c *= 1 - _Strabate * saturate(1 - dot(dincolo, half3(0.4, 0.4, 0.2)) * 2.2);
                // the light: in the eye's measure, turned into this space; the shade is warm, as paper by a candle
                half l = fata ? i.uv.w : i.spate;
                c *= pow(max(l, 0.02), half3(1.85, 2.2, 2.65));
                half a = (fata ? mf : ms) * saturate(abs(i.uv.z) / max(fwidth(i.uv.z), 1e-5));
                return half4(c * i.color.rgb, a * i.color.a);
            }
            ENDCG
        }
    }
}
