Shader "Custom/CRT_Terminal"
{
    Properties
    {
        _Color ("Color (RGBA)", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}

        _GlowBoost ("Glow Boost", Range(1,5)) = 3
        _ScanlineStrength ("Scanline Strength", Range(0,1)) = 0.25
        _ScanlineDensity ("Scanline Density", Range(100,600)) = 300
        _FlickerStrength ("Flicker Strength", Range(0,0.2)) = 0.05

        _ObjectDithering ("Per-Object Dithering Enable", Range(0,1)) = 1
        _CustomDepthOffset ("Custom Depth Offset", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        ZWrite On
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma geometry geom
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile PSX_TRIANGLE_SORT_OFF PSX_TRIANGLE_SORT_CENTER_Z PSX_TRIANGLE_SORT_CLOSEST_Z PSX_TRIANGLE_SORT_CENTER_VIEWDIST PSX_TRIANGLE_SORT_CLOSEST_VIEWDIST PSX_TRIANGLE_SORT_CUSTOM

            #include "UnityCG.cginc"
            #include "Assets/Imports/PSXShaderKit/Shaders/PSX-Utils.cginc"

            float _GlowBoost;
            float _ScanlineStrength;
            float _ScanlineDensity;
            float _FlickerStrength;

            #include "Assets/Imports/PSXShaderKit/Shaders/PSX-ShaderSrc.cginc"

            fixed4 ApplyCRT(fixed4 col, float2 uv)
            {
                // ---- Scanlines ----
                float scan = sin(uv.y * _ScanlineDensity) * 0.5 + 0.5;
                col.rgb *= lerp(1.0, scan, _ScanlineStrength);

                // ---- Flicker ----
                float flicker = 1.0 + (sin(_Time.y * 60.0) * _FlickerStrength);
                col.rgb *= flicker;

                // ---- HDR Glow Boost ----
                col.rgb *= _GlowBoost;

                return col;
            }

            fixed4 frag_final(fixed4 col, float2 uv)
            {
                return ApplyCRT(col, uv);
            }

            ENDCG
        }
    }

    Fallback "PSX/Lite/Unlit"
}
            

            