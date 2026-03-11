Shader "Custom/CRT_Builtin_RenderTexture"
{
    Properties
    {
        _MainTex ("Render Texture", 2D) = "white" {}
        _ScanlineIntensity ("Scanline Intensity", Range(0,1)) = 0.25
        _ScanlineDensity ("Scanline Density", Range(200,1200)) = 700
        _Flicker ("Flicker Strength", Range(0,0.1)) = 0.015
        _Curvature ("Curvature", Range(0,0.2)) = 0.06
        _Vignette ("Vignette Strength", Range(0,1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;

            float _ScanlineIntensity;
            float _ScanlineDensity;
            float _Flicker;
            float _Curvature;
            float _Vignette;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            float2 CurveUV(float2 uv)
            {
                uv = uv * 2.0 - 1.0;
                uv *= 1.0 + dot(uv, uv) * _Curvature;
                return uv * 0.5 + 0.5;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = CurveUV(i.uv);

                // Outside screen area
                if (uv.x < 0 || uv.x > 1 || uv.y < 0 || uv.y > 1)
                    return fixed4(0,0,0,1);

                fixed4 col = tex2D(_MainTex, uv);

                // Scanlines
                float scan = sin(uv.y * _ScanlineDensity) * 0.5 + 0.5;
                col.rgb *= lerp(1.0, scan, _ScanlineIntensity);

                // Flicker
                col.rgb *= 1.0 + sin(_Time.y * 120.0) * _Flicker;

                // Vignette
                float2 d = uv - 0.5;
                float vig = smoothstep(0.8, _Vignette, dot(d,d));
                col.rgb *= vig;

                return col;
            }
            ENDCG
        }
    }
}