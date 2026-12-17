Shader "Unlit/UI_DitherBW"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}

        _Brightness ("Brightness", Range(0.0, 2.0)) = 1.03
        _Contrast ("Contrast", Range(0.5, 2.0)) = 0.88
        _Gamma ("Gamma", Range(0.5, 2.0)) = 1.00

        _BlackPoint ("Black Point", Range(0.0, 1.0)) = 0.00
        _WhitePoint ("White Point", Range(0.0, 1.0)) = 0.98

        _PixelSize ("Pixel Size", Range(1, 16)) = 1
        _DitherStrength ("Dither Strength", Range(0.0, 1.5)) = 0.45

        _ShadowLift ("Shadow Lift", Range(0.0, 0.35)) = 0.12
        _MidLift ("Mid Lift", Range(0.0, 0.35)) = 0.08

        _ColorPreserve ("Color Preserve", Range(0.0, 1.0)) = 0.55

        _RedBoost ("Red Boost", Range(0.0, 1.0)) = 0.95
        _RedMinGray ("Red Minimum Gray", Range(0.0, 1.0)) = 0.46

        _Shade0 ("Shade 0", Color) = (0.14, 0.14, 0.14, 1)
        _Shade1 ("Shade 1", Color) = (0.26, 0.26, 0.26, 1)
        _Shade2 ("Shade 2", Color) = (0.40, 0.40, 0.40, 1)
        _Shade3 ("Shade 3", Color) = (0.58, 0.57, 0.54, 1)
        _Shade4 ("Shade 4", Color) = (0.78, 0.77, 0.74, 1)
        _Shade5 ("Shade 5", Color) = (0.95, 0.95, 0.93, 1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                fixed4 color  : COLOR;
            };

            struct v2f
            {
                float4 vertex    : SV_POSITION;
                float2 uv        : TEXCOORD0;
                fixed4 color     : COLOR;
                float4 screenPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            float _Brightness;
            float _Contrast;
            float _Gamma;
            float _BlackPoint;
            float _WhitePoint;
            float _PixelSize;
            float _DitherStrength;
            float _ShadowLift;
            float _MidLift;
            float _ColorPreserve;
            float _RedBoost;
            float _RedMinGray;

            fixed4 _Shade0;
            fixed4 _Shade1;
            fixed4 _Shade2;
            fixed4 _Shade3;
            fixed4 _Shade4;
            fixed4 _Shade5;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                o.screenPos = ComputeScreenPos(o.vertex);
                return o;
            }

            float Bayer4x4(int x, int y)
            {
                const float bayer[16] =
                {
                    0.0 / 16.0,  8.0 / 16.0,  2.0 / 16.0, 10.0 / 16.0,
                    12.0 / 16.0, 4.0 / 16.0, 14.0 / 16.0,  6.0 / 16.0,
                    3.0 / 16.0, 11.0 / 16.0,  1.0 / 16.0,  9.0 / 16.0,
                    15.0 / 16.0, 7.0 / 16.0, 13.0 / 16.0,  5.0 / 16.0
                };

                return bayer[y * 4 + x];
            }

            fixed3 GetShade(float level)
            {
                if (level < 0.5) return _Shade0.rgb;
                if (level < 1.5) return _Shade1.rgb;
                if (level < 2.5) return _Shade2.rgb;
                if (level < 3.5) return _Shade3.rgb;
                if (level < 4.5) return _Shade4.rgb;
                return _Shade5.rgb;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 screenUV = i.screenPos.xy / i.screenPos.w;

                float pixelSize = max(_PixelSize, 1.0);
                float2 blockCoord = floor(screenUV * _ScreenParams.xy / pixelSize);
                float2 snappedScreenUV = (blockCoord * pixelSize) / _ScreenParams.xy;
                float2 snappedUV = i.uv + (snappedScreenUV - screenUV);

                fixed4 src = tex2D(_MainTex, snappedUV) * i.color;
                float3 rgb = src.rgb;

                float luma = dot(rgb, float3(0.299, 0.587, 0.114));

                float cMax = max(rgb.r, max(rgb.g, rgb.b));
                float cMin = min(rgb.r, min(rgb.g, rgb.b));
                float saturation = cMax - cMin;

                float gray = luma;

                // Preserve saturated colored objects a bit more before grayscale conversion
                float colorMask = smoothstep(0.08, 0.45, saturation) * smoothstep(0.08, 0.35, cMax);
                float colorLiftTarget = max(gray, cMax * 0.78);
                gray = lerp(gray, colorLiftTarget, saturate(_ColorPreserve * colorMask));

                // Extra protection for red-dominant pixels
                float maxOther = max(rgb.g, rgb.b);
                float redDominance = rgb.r - maxOther;
                float redMask = smoothstep(0.04, 0.18, redDominance) * smoothstep(0.04, 0.22, saturation);

                gray = lerp(gray, max(gray, rgb.r * 0.82), saturate(_RedBoost * redMask));
                gray = max(gray, _RedMinGray * redMask);

                gray *= _Brightness;
                gray = saturate(gray);

                gray = saturate((gray - 0.5) * _Contrast + 0.5);
                gray = saturate((gray - _BlackPoint) / max(0.0001, (_WhitePoint - _BlackPoint)));
                gray = pow(gray, _Gamma);

                // Lift shadows and mids so dark areas don't collapse so hard
                gray = saturate(gray + (1.0 - gray) * (1.0 - gray) * _ShadowLift);
                gray = saturate(gray + (4.0 * gray * (1.0 - gray)) * _MidLift);

                const float levels = 6.0;
                float scaled = gray * (levels - 1.0);
                float baseLevel = floor(scaled);
                float fracPart = scaled - baseLevel;

                int bx = (int)fmod(blockCoord.x, 4.0);
                int by = (int)fmod(blockCoord.y, 4.0);
                float threshold = Bayer4x4(bx, by);

                // Keep dithering mostly in transition zones, not extremes
                float toneFade =
                    smoothstep(0.12, 0.28, gray) *
                    (1.0 - smoothstep(0.82, 0.97, gray));

                float adjustedThreshold = lerp(0.5, threshold, saturate(_DitherStrength * toneFade));

                float level = baseLevel + step(adjustedThreshold, fracPart);
                level = clamp(level, 0.0, levels - 1.0);

                fixed3 finalRgb = GetShade(level);
                return fixed4(finalRgb, src.a);
            }
            ENDCG
        }
    }
}